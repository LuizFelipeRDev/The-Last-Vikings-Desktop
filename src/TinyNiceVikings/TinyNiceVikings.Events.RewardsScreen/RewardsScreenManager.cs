using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.RewardsScreen.Panel;
using TinyNiceVikings.Events.RewardsScreen.RewardVerify;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class RewardsScreenManager
{
	public float XOffset;

	private LerpHandler_Float lerper;

	private bool ScreenIsActive;

	private TokenReward tokenrewards;

	private EntryHolder entryholder;

	private UITextButton backbutton;

	private int EventID;

	private bool UsingError;

	private RewardErrorDisplay rewarderror;

	private bool Exiting;

	private bool ErrorExiting;

	private EventReward reward;

	private bool IsRanked;

	private bool DoingRewardVerify;

	private Vector2 VerifyOffset;

	private LerpHandler_Float verifylerper;

	private InfoPanel infopannel;

	public VerifyRewardScreen verifyrewardscreen;

	private Vector2 SlideInOffset;

	public bool Verifying;

	public RewardsScreenManager(Player player, EventHolder eventholder, int CurrentPage)
	{
		Exiting = false;
		EventID = -1;
		DoingRewardVerify = false;
		verifylerper = new LerpHandler_Float();
		EventInfo eventInfo = null;
		Verifying = false;
		switch (CurrentPage)
		{
		case -1:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				eventInfo = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true);
				EventID = eventInfo.Event_ID;
			}
			break;
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				eventInfo = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true);
				EventID = eventInfo.Event_ID;
			}
			break;
		case 1:
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				eventInfo = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true);
				EventID = eventInfo.Event_ID;
			}
			break;
		}
		if (EventID > -1)
		{
			eventInfo = CurrentEventStaticHolder.GetEventInfo(EventID);
			IsRanked = player.worldbossstatus.getScore(EventID) > 0;
		}
		if (EventID == -1 || eventInfo == null)
		{
			UsingError = true;
			rewarderror = new RewardErrorDisplay();
		}
		else
		{
			reward = new EventReward(eventInfo.EventRewardData, player);
			entryholder = new EntryHolder(player, reward);
			tokenrewards = new TokenReward(EventID, player, CurrentPage, reward);
			int tkn = -1;
			if (reward.TokenRewards.Count > 0)
			{
				tkn = reward.TokenRewards[0].Rank_Or_TokenCount;
			}
			infopannel = new InfoPanel(CurrentPage, player, tokenrewards.Middle, tokenrewards.FullHeight, EventID, tkn);
		}
		XOffset = 0f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, -1024f, 3f);
		LerpOnThisScreen(LerpOn: true);
		ErrorExiting = false;
		backbutton = ButtonGetter.GetBackButton();
	}

	public void LerpOnThisScreen(bool LerpOn)
	{
		if (LerpOn)
		{
			lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 1124f, 3f);
		}
	}

	public bool UpdateRewardsScreenManager(float DeltaTime, Player player)
	{
		bool result = false;
		bool flag = false;
		if (!Verifying)
		{
			SlideInOffset = new Vector2(lerper.Value, 0f);
			lerper.UpdateLerpHandler(DeltaTime);
			XOffset = lerper.Value - 1024f;
			if (XOffset > 0f)
			{
				XOffset = 0f;
			}
			if (UsingError)
			{
				if (rewarderror.UpdateRewardErrorDisplay(DeltaTime) && !ErrorExiting)
				{
					ErrorExiting = true;
					LerpOnThisScreen(LerpOn: false);
				}
			}
			else if (!DoingRewardVerify)
			{
				entryholder.UpdateEntryHolder(DeltaTime, player);
				tokenrewards.UpdateTokenReward(DeltaTime);
				if (infopannel.UpdateInfoPanel(DeltaTime, VerifyOffset + SlideInOffset, player, ref Verifying) && !Verifying)
				{
					Verifying = true;
					if (CurrentEventStaticHolder.HasEventInThePast)
					{
						verifyrewardscreen = new VerifyRewardScreen(player, CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID);
					}
					else
					{
						flag = true;
					}
				}
			}
		}
		if (Verifying)
		{
			if (verifyrewardscreen.UpdateVerifyRewardScreen(DeltaTime, player))
			{
				Verifying = false;
				infopannel.CheckHasClaimed(player);
			}
		}
		else
		{
			if (lerper.Value == 0f)
			{
				if (!flag)
				{
					flag = backbutton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
					if (player.inputmap.BackTapped)
					{
						player.inputmap.BackTapped = false;
						flag = true;
					}
				}
				if (flag && !DoingRewardVerify && flag && !Exiting)
				{
					Exiting = true;
					if (UsingError)
					{
						rewarderror.FlyOff();
					}
					else
					{
						LerpOnThisScreen(LerpOn: false);
					}
				}
			}
			verifylerper.UpdateLerpHandler(DeltaTime);
			VerifyOffset = new Vector2(verifylerper.Value, 0f);
			if (DoingRewardVerify)
			{
			}
			if (Exiting && lerper.Value >= 1024f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawRewardsScreenManager(SpriteBatch pointspritebatch)
	{
		Vector2 vector = Vector2.Zero;
		if (verifyrewardscreen != null)
		{
			vector = verifyrewardscreen.PublicOffset;
		}
		if (UsingError)
		{
			rewarderror.DrawRewardErrorDisplay(pointspritebatch);
		}
		else
		{
			entryholder.DrawEntryHolder(pointspritebatch, SlideInOffset + VerifyOffset + vector);
			infopannel.DrawInfoPanel(pointspritebatch, SlideInOffset + VerifyOffset + vector);
			tokenrewards.DrawTokenReward(pointspritebatch, SlideInOffset + VerifyOffset + vector);
		}
		if (Verifying)
		{
			verifyrewardscreen.DrawVerifyRewardScreen(pointspritebatch, VerifyOffset + vector);
		}
		backbutton.DrawButton(pointspritebatch, SlideInOffset + VerifyOffset + vector);
	}
}
