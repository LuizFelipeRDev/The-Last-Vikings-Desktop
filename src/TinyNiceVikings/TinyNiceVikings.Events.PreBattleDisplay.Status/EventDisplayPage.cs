using System;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.PreBattleDisplay.Status;

internal class EventDisplayPage
{
	private int Page;

	public int CurrentyPageEventID;

	private float PollTimer;

	public bool WaitingForServer_UseThisFlagToSetWaitingText;

	private DateTime timeLastPolled;

	private int CurrentPartyScore;

	private int CurrentRank;

	public EventDisplayPage(int _Page)
	{
		CurrentPartyScore = -1;
		CurrentRank = -1;
		WaitingForServer_UseThisFlagToSetWaitingText = true;
		Page = _Page;
		CurrentyPageEventID = GetCurrentIDForThisPage(Page);
	}

	public void ResetUponEnteringScreen()
	{
		CurrentPartyScore = -1;
		CurrentRank = -1;
		WaitingForServer_UseThisFlagToSetWaitingText = true;
		CurrentyPageEventID = GetCurrentIDForThisPage(Page);
	}

	public bool UpdateEventDisplayPage(float DeltaTime, int PageCurrentlyOnScreen, Player player)
	{
		bool result = false;
		int currentIDForThisPage = GetCurrentIDForThisPage(Page);
		if (currentIDForThisPage != CurrentyPageEventID)
		{
			result = true;
			CurrentyPageEventID = currentIDForThisPage;
			ResetPageStuff();
		}
		if (CurrentyPageEventID != -1 && Page < 1)
		{
			PollTimer -= DeltaTime;
			if (PageCurrentlyOnScreen == Page && PollTimer < 0f)
			{
				EventLeaderboardManager.GetEventLeaderboardPosition(CurrentyPageEventID, player);
				WaitingForServer_UseThisFlagToSetWaitingText = true;
				PollTimer = 300f;
			}
		}
		if (WaitingForServer_UseThisFlagToSetWaitingText && !EventLeaderboardManager.RequestLeaderBoardNow && !EventLeaderboardManager.GettingEventLeaderBoard && EventLeaderboardManager.IDToGet == (CurrentyPageEventID.ToString() ?? "") && EventLeaderboardManager.CurrentEventLeaderboardPosition != -2)
		{
			WaitingForServer_UseThisFlagToSetWaitingText = false;
			CurrentRank = EventLeaderboardManager.CurrentEventLeaderboardPosition;
			CurrentPartyScore = EventLeaderboardManager.CurrentEventScore;
		}
		return result;
	}

	private void ResetPageStuff()
	{
		PollTimer = 0f;
	}

	private int GetCurrentIDForThisPage(int Page)
	{
		int result = -1;
		switch (Page)
		{
		case -1:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				result = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				result = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		case 1:
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				result = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		}
		return result;
	}

	public string GetRank(string ApendThis)
	{
		if (CurrentRank > -1)
		{
			return ApendThis + CurrentRank;
		}
		return Localization.GetText(256);
	}

	public string GetPartyScore(string AppendThis)
	{
		if (CurrentPartyScore > -1)
		{
			return AppendThis + CurrentPartyScore;
		}
		return "ERROR";
	}
}
