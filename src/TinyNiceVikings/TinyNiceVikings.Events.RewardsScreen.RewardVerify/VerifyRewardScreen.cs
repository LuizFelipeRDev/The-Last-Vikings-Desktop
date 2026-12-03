using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.RewardsScreen.RewardVerify;

internal class VerifyRewardScreen
{
	public Vector2 PublicOffset;

	private LerpHandler_Float lerper;

	private WaitingForServerDisplay waitingforserver;

	private UITextButton uitextbutton;

	private TimeOutManager timeoutmanager;

	private bool Exiting;

	private bool localwait;

	internal static bool WaitingForLeaderboard;

	internal static int Rankz;

	internal static bool LeaderboardEntries_WereZero_PlayerIsNotRankedOnThisBoard = false;

	internal static ServerRequestErrorType errorresponse = ServerRequestErrorType.Unnasigned_None;

	private EventReward reward;

	private WaitingText waitingtext;

	private bool HasPressedTimeOutBack;

	private int ExpectedRank;

	private bool Claimed = false;

	private bool EnableCB;

	private int EvID;

	private int RewardsGiven;

	public bool ShowingGacha;

	private GachaRevealManager gachareveal;

	private List<GachaPair> gses;

	private ScreenFade screenfade;

	private float HackTimer;

	private bool SpecialCLaimForDebug;

	public VerifyRewardScreen(Player player, int EventID)
	{
		SpecialCLaimForDebug = false;
		HackTimer = 0f;
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		EvID = EventID;
		EventLeaderboardManager.RequestLeaderBoardNow = true;
		localwait = true;
		EventLeaderboardManager.IDToGet = EventID.ToString() ?? "";
		DateTime value = default(DateTime);
		WaitingForLeaderboard = true;
		value.AddMinutes(15.0);
		player.livestats.NextAllowedEventLEaderBoardRequest.Subtract(value);
		timeoutmanager = new TimeOutManager();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		waitingforserver = new WaitingForServerDisplay();
		Exiting = false;
		WaitingForLeaderboard = true;
		reward = new EventReward(CurrentEventStaticHolder.gr(EventID), player);
		waitingtext = new WaitingText();
		HasPressedTimeOutBack = false;
		Claimed = player.worldbossstatus.GetCC(EventID);
		ExpectedRank = player.worldbossstatus.GetFinalRank(EventID, out var _);
		RewardsGiven = 0;
	}

	public bool UpdateVerifyRewardScreen(float DeltaTime, Player player)
	{
		bool result = false;
		if (!ShowingGacha)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			PublicOffset = new Vector2(lerper.Value - 1024f, 0f);
			if (PublicOffset.X > 0f)
			{
				PublicOffset.X = 0f;
			}
			if (localwait && !WaitingForLeaderboard && !Claimed)
			{
				Claimed = true;
				player.worldbossstatus.Cl(EvID);
				int tokens = player.worldbossstatus.GetTokens(EvID);
				ShowingGacha = true;
				gses = new List<GachaPair>();
				if (reward.TokenRewards.Count > 0 && tokens >= reward.TokenRewards[0].Rank_Or_TokenCount)
				{
					gses.Add(reward.TokenRewards[0].gachapair);
				}
				bool flag = false;
				int num = -10000;
				if (Rankz > -1)
				{
					for (int num2 = reward.Rankrewards.Count - 1; num2 > -1; num2--)
					{
						if (Rankz <= reward.Rankrewards[num2].Rank_Or_TokenCount)
						{
							if (flag)
							{
								if (num == reward.Rankrewards[num2].Rank_Or_TokenCount)
								{
									gses.Add(reward.Rankrewards[num2].gachapair);
								}
							}
							else
							{
								num = reward.Rankrewards[num2].Rank_Or_TokenCount;
								flag = true;
								gses.Add(reward.Rankrewards[num2].gachapair);
							}
						}
					}
					if (!flag)
					{
						for (int num3 = reward.Rankrewards.Count - 1; num3 > -1; num3--)
						{
							if (reward.Rankrewards[num3].Rank_Or_TokenCount == -1)
							{
								flag = true;
								gses.Add(reward.Rankrewards[num3].gachapair);
							}
						}
					}
					if (gses.Count > 0)
					{
						screenfade.BeginFade(FadeToBlack: true);
					}
				}
			}
		}
		screenfade.UpdateScreenFade(DeltaTime);
		if (ShowingGacha)
		{
			if (screenfade.FadeToBlackComplete)
			{
				screenfade.InstantFade(FadeToBlack: false);
				gachareveal = new GachaRevealManager(gses[0], player, _WillUseLerper: false, 0f, GachaLocation.EventReward);
				gses.RemoveAt(0);
			}
			if (gachareveal != null && gachareveal.UpdateGachaRevealManager(DeltaTime, player))
			{
				if (gses.Count > 0)
				{
					gachareveal = new GachaRevealManager(gses[0], player, _WillUseLerper: false, 0f, GachaLocation.EventReward);
					gses.RemoveAt(0);
				}
				else
				{
					ShowingGacha = false;
					waitingforserver.ClaimComplete();
					timeoutmanager.SetCompletedRewards();
				}
			}
		}
		if (!ShowingGacha)
		{
			bool TimeOut = false;
			bool flag2 = timeoutmanager.UpdateTimeOutManager(DeltaTime, out TimeOut, player);
			if (player.inputmap.BackTapped)
			{
				flag2 = true;
				player.inputmap.BackTapped = false;
			}
			if (flag2 && !HasPressedTimeOutBack)
			{
				HasPressedTimeOutBack = true;
				waitingforserver.FlyOff();
			}
			if (TimeOut)
			{
				waitingforserver.TimeOut();
			}
			bool flag3 = waitingforserver.UpdateWaitingForServerDisplay(DeltaTime);
			if (!Exiting && flag3)
			{
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 1124f, 3f);
			}
			if (Exiting && PublicOffset.X == 0f)
			{
				result = true;
			}
			waitingtext.UpdateWaitingText(DeltaTime);
		}
		return result;
	}

	public void DrawVerifyRewardScreen(SpriteBatch pointspritebatch, Vector2 VerifyOffset)
	{
		Vector2 vector = new Vector2(lerper.Value, 0f);
		waitingforserver.DrawWaitingForServerDisplay(pointspritebatch);
		timeoutmanager.DrawTimeOutManager(pointspritebatch, vector);
		waitingtext.DrawWaitingText(pointspritebatch, vector + VerifyOffset);
		if (ShowingGacha && gachareveal != null)
		{
			gachareveal.DrawGachaRevealManager(pointspritebatch);
		}
		screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
	}
}
