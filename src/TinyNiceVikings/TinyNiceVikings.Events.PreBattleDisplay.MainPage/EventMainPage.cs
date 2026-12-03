using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.PreBattleDisplay.NoEventPage;
using TinyNiceVikings.Events.PreBattleDisplay.Status;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPage;

internal class EventMainPage
{
	private HeadingCollection mainpagecollection;

	public Vector2 SidewaysOffset;

	private UITextButton backbutton;

	public int CurrentPage;

	private int CurrentEventID;

	private int PreviousEventID;

	private int FutureEventID;

	private float DelayTimer = 0f;

	private PageStatusManager pagestatusmanager;

	private bool ShoingNoEvent;

	private NoEventPageManager noeventpagemanager;

	public EventMainPage(Player player, EventHolder eventholder)
	{
		pagestatusmanager = new PageStatusManager();
		CurrentPage = 0;
		if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				CurrentPage = 1;
				FutureEventID = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).Event_ID;
			}
			else if (CurrentEventStaticHolder.HasEventInThePast)
			{
				CurrentPage = -1;
				PreviousEventID = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID;
			}
		}
		else
		{
			CurrentEventID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
		}
		DelayTimer = 0f;
		mainpagecollection = new HeadingCollection(CurrentPage, player, eventholder, WillLerp: false, LerpFromLeft: true, FirstLoadOfPage: true);
		SidewaysOffset = Vector2.Zero;
		backbutton = ButtonGetter.GetBackButton();
	}

	private void CreateNewPageWithLerp(int Page, Player player, EventHolder eventholder)
	{
		DelayTimer = 0f;
		mainpagecollection = new HeadingCollection(Page, player, eventholder, WillLerp: true, Page > CurrentPage);
		CurrentPage = Page;
	}

	public void ComebackAfterRewardsScreen(Player player)
	{
		mainpagecollection.ComebackAfterRewardsScreen(player, CurrentPage);
	}

	public void UpdateEventMainPage(float DeltaTime, Player player, out bool PressedBack, out bool PressedPlay, EventHolder eventholder, out bool GoToRewardsPage, bool ShowingRewards, Vector2 RewardsOffset, out bool ForceReset, out bool GoToPartyPage)
	{
		PressedBack = false;
		GoToRewardsPage = false;
		ForceReset = false;
		PressedPlay = false;
		GoToPartyPage = false;
		pagestatusmanager.UpdatePageStatusManager(ref CurrentPage, DeltaTime, player, ref ForceReset);
		if ((CurrentPage == -2) & ForceReset)
		{
			noeventpagemanager = new NoEventPageManager();
		}
		if (ForceReset)
		{
			player.livestats.LastTriedEID = -1;
			DelayTimer = 0f;
			if (CurrentPage > -2)
			{
				mainpagecollection = new HeadingCollection(CurrentPage, player, eventholder);
			}
			PersistentNetworkManager.GetEvent = true;
		}
		if (ShoingNoEvent)
		{
			noeventpagemanager.UpdateBoEventPage(DeltaTime);
			return;
		}
		if (mainpagecollection.UpdateHeadingCollection(DeltaTime, player, out PressedPlay, out GoToRewardsPage, eventholder, RewardsOffset, pagestatusmanager, out GoToPartyPage))
		{
			CreateNewPageWithLerp(mainpagecollection.NextPageIndex, player, eventholder);
		}
		if (!ShowingRewards && SidewaysOffset.X == 0f && (RewardsOffset.X == 0f || player.inputmap.BackTapped))
		{
			PressedBack = backbutton.IsClicked(player.player.touchinput, SidewaysOffset);
			if (player.inputmap.BackTapped)
			{
				PressedBack = true;
			}
		}
	}

	public void DrawEventMainPage(SpriteBatch pointspritebatch, Vector2 RewardsOffset, bool ShowingRewardsOrParty)
	{
		if (ShoingNoEvent)
		{
			noeventpagemanager.DrawBoEventPage(pointspritebatch);
		}
		else
		{
			mainpagecollection.DrawHeadingCollection(pointspritebatch, RewardsOffset);
		}
		if (!ShowingRewardsOrParty)
		{
			backbutton.DrawButton(pointspritebatch, SidewaysOffset + RewardsOffset);
		}
	}
}
