using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.PreBattleDisplay.MainPageButtons;
using TinyNiceVikings.Events.PreBattleDisplay.Status;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPage;

internal class HeadingCollection
{
	private EventHeading eventheading;

	public Vector2 CurrentOffset;

	private LerpHandler_Float lerper;

	private MainPageHeadingButtons MainPageButtons;

	public bool IsChangingPage;

	private int CurrentPageIndex;

	public int NextPageIndex;

	private EventTitle eventtitle;

	private EvStatusManager evstatus;

	private MainPageButtonManager pagebuttonmanager;

	public int SelectedPage_EventID;

	public HeadingCollection(int PageIndex, Player player, EventHolder eventholder, bool WillLerp = false, bool LerpFromLeft = true, bool FirstLoadOfPage = false)
	{
		CurrentOffset = new Vector2(0f, 0f);
		lerper = new LerpHandler_Float();
		eventheading = new EventHeading(PageIndex);
		MainPageButtons = new MainPageHeadingButtons(PageIndex);
		eventtitle = new EventTitle(GetEventName(PageIndex), LerpDownFromTop: true);
		switch (PageIndex)
		{
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				SelectedPage_EventID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		case 1:
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				SelectedPage_EventID = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		case -1:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				SelectedPage_EventID = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		}
		CurrentPageIndex = PageIndex;
		NextPageIndex = PageIndex;
		if (WillLerp)
		{
			if (!LerpFromLeft)
			{
				lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
			}
			else
			{
				lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
			}
		}
		CurrentOffset = new Vector2(lerper.Value, 0f);
		evstatus = new EvStatusManager(SelectedPage_EventID, player, PageIndex, FirstLoadOfPage);
		pagebuttonmanager = new MainPageButtonManager(PageIndex, player, eventholder);
	}

	public bool UpdateHeadingCollection(float DeltaTime, Player player, out bool PressedPlay, out bool GoToRewardsPage, EventHolder eventholder, Vector2 RewardsOffset, PageStatusManager pagestatusmanager, out bool GoToPartyPage)
	{
		bool result = false;
		eventtitle.UpdateEventTitle(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		CurrentOffset = new Vector2(lerper.Value, 0f);
		pagebuttonmanager.UpdateMainPageButtonManager(player, DeltaTime, CurrentOffset, out GoToRewardsPage, out PressedPlay, eventholder, RewardsOffset, out GoToPartyPage);
		MainPageButtons.UpdateMainPageHeadingButtons(CurrentOffset, player, out var GoToNextPage, out var GoToPreviousPage, DeltaTime);
		if (!IsChangingPage && RewardsOffset.X == 0f && ((GoToPreviousPage || GoToNextPage) | GoToRewardsPage))
		{
			eventtitle.Exit();
			IsChangingPage = true;
			evstatus.StartExit();
			if (GoToPreviousPage)
			{
				if (NextPageIndex == 1 && !CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					NextPageIndex = -1;
				}
				else
				{
					NextPageIndex--;
				}
				if (MainPageButtons.BlockZeroPage && NextPageIndex == 0)
				{
					NextPageIndex = -1;
				}
				lerper.SetLerp(SetStartingSize: false, 0f, 1034f, 3f, ForceResetSpeed: true);
			}
			else if (GoToNextPage)
			{
				if (NextPageIndex == -1 && !CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					NextPageIndex = 1;
				}
				else
				{
					NextPageIndex++;
				}
				if (MainPageButtons.BlockZeroPage && NextPageIndex == 0)
				{
					NextPageIndex = 1;
				}
				lerper.SetLerp(SetStartingSize: false, 0f, -1034f, 3f, ForceResetSpeed: true);
			}
		}
		if (IsChangingPage && Math.Abs(lerper.Value) > 1024f)
		{
			result = true;
		}
		evstatus.UpdateEvStatusManager(DeltaTime, CurrentPageIndex, player, pagestatusmanager);
		return result;
	}

	public void ComebackAfterRewardsScreen(Player player, int Page)
	{
		IsChangingPage = false;
		eventtitle.Exit(LerpOn: true);
		evstatus = new EvStatusManager(SelectedPage_EventID, player, Page, FirstLoadOfPage: false);
	}

	public string GetEventName(int PageIndexToGet)
	{
		string result = "EVENT";
		switch (PageIndexToGet)
		{
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				result = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventDisplayName;
			}
			break;
		case -1:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				result = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).EventDisplayName;
			}
			break;
		case 1:
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				result = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).EventDisplayName;
			}
			break;
		}
		return result;
	}

	public void DrawHeadingCollection(SpriteBatch pointspritebatch, Vector2 RewardsOffset)
	{
		eventheading.DrawEventHeading(pointspritebatch, CurrentOffset + RewardsOffset);
		MainPageButtons.DrawPageHeadingButtons(pointspritebatch, CurrentOffset + RewardsOffset);
		eventtitle.DrawEventTitle(pointspritebatch);
		evstatus.DrawEvStatusManager(pointspritebatch);
		pagebuttonmanager.DrawMainPageButtonManager(pointspritebatch, CurrentOffset + RewardsOffset);
	}
}
