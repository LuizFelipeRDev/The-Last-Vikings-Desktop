using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network;

namespace TinyNiceVikings.Events.PreBattleDisplay.Status;

internal class PageStatusManager
{
	private float ShuffleTimer;

	private static EventDisplayPage[] eventpagemanager;

	private static float TimeWithNoEventEitherPrssentOfFuture;

	private static float RepollTimeForEvent;

	public PageStatusManager()
	{
		if (eventpagemanager == null)
		{
			eventpagemanager = new EventDisplayPage[3];
			for (int i = 0; i < 3; i++)
			{
				eventpagemanager[i] = new EventDisplayPage(i - 1);
			}
		}
		else
		{
			ResetAllPages();
		}
	}

	public bool IsPageWaiting(int PageNumber)
	{
		return eventpagemanager[PageNumber + 1].WaitingForServer_UseThisFlagToSetWaitingText;
	}

	public string GetPartyScore(int Page, string AppendThis)
	{
		return eventpagemanager[Page + 1].GetPartyScore(AppendThis);
	}

	public string GetRank(int Page, string AppendThis)
	{
		return eventpagemanager[Page + 1].GetRank(AppendThis);
	}

	public int GetStartPage()
	{
		int result = -2;
		if (eventpagemanager[1].CurrentyPageEventID > -1)
		{
			result = 0;
		}
		else if (eventpagemanager[2].CurrentyPageEventID > -1)
		{
			result = 1;
		}
		else if (eventpagemanager[0].CurrentyPageEventID > -1)
		{
			result = -1;
		}
		return result;
	}

	public void UpdatePageStatusManager(ref int Page, float DeltaTime, Player player, ref bool ForceReset)
	{
		ShuffleTimer -= DeltaTime;
		int num = Page;
		UpdateP1_THEFUTURE();
		UpdateP0_THEPRESENT();
		if (Page > -2)
		{
			for (int i = 0; i < eventpagemanager.Length; i++)
			{
				if (eventpagemanager[i].UpdateEventDisplayPage(DeltaTime, Page, player))
				{
					ForceReset = true;
					if (eventpagemanager[i].CurrentyPageEventID <= -1)
					{
						num = GetNextPage(Page);
					}
				}
			}
		}
		else
		{
			num = GetStartPage();
		}
		UpdateAutoRePoll(DeltaTime);
		if (ForceReset)
		{
			ResetAllPages();
		}
		Page = num;
	}

	private void UpdateP1_THEFUTURE()
	{
		if (CurrentEventStaticHolder.HasEventInTheFuture && CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).EventStartTime < Game1.timemanager.GetDateTimeNow(out var _) && ShuffleTimer < 0f)
		{
			CurrentEventStaticHolder.RefreshActiveTimings();
			ShuffleTimer = 10f;
		}
	}

	private void ResetAllPages()
	{
		for (int i = 0; i < 3; i++)
		{
			eventpagemanager[i].ResetUponEnteringScreen();
		}
	}

	private void UpdateAutoRePoll(float DeltaTime)
	{
		if (!CurrentEventStaticHolder.HasEventInTheFuture && !CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			TimeWithNoEventEitherPrssentOfFuture -= DeltaTime;
			if (TimeWithNoEventEitherPrssentOfFuture < 0f)
			{
				PersistentNetworkManager.GetEvent = true;
				TimeWithNoEventEitherPrssentOfFuture = RepollTimeForEvent;
				RepollTimeForEvent *= 2f;
			}
		}
		else
		{
			RepollTimeForEvent = 5f;
			TimeWithNoEventEitherPrssentOfFuture = 0f;
		}
	}

	private void UpdateP0_THEPRESENT()
	{
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent && CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventEndTime < Game1.timemanager.GetDateTimeNow(out var _) && ShuffleTimer < 0f)
		{
			CurrentEventStaticHolder.RefreshActiveTimings();
			ShuffleTimer = 10f;
		}
	}

	public int GetNextPage(int CurrentPage)
	{
		int result = -2;
		int num = 1;
		switch (CurrentPage)
		{
		case -1:
			if (eventpagemanager[num].CurrentyPageEventID > -1)
			{
				result = 0;
			}
			else if (eventpagemanager[1 + num].CurrentyPageEventID > -1)
			{
				result = 1;
			}
			break;
		case 0:
			if (eventpagemanager[1 + num].CurrentyPageEventID > -1)
			{
				result = 1;
			}
			else if (eventpagemanager[-1 + num].CurrentyPageEventID > -1)
			{
				result = -1;
			}
			break;
		case 1:
			if (eventpagemanager[num].CurrentyPageEventID > -1)
			{
				result = 0;
			}
			else if (eventpagemanager[-1 + num].CurrentyPageEventID > -1)
			{
				result = -1;
			}
			break;
		}
		return result;
	}
}
