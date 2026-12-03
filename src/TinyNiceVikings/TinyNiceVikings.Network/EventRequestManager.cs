using System;
using Spring.Comms;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network.Events;
using TinyNiceVikings.Server;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Network;

internal class EventRequestManager
{
	public delegate void DEL_EventDataResponseRetrieved(LatestEventResponse response);

	internal static bool IsPollingForEventData = false;

	internal static bool NewEventWasFound;

	private bool HasPolled;

	private DateTime LastTimePolled;

	internal static int EventTries;

	private static bool RetryEvent;

	public void UpdateEventRequestManager(Player player, ref EventHolder eventholder)
	{
		if (FlagSettings.BlockEvents || IsPollingForEventData || !player.socialData.HasPixonaID || !SpringCommManager.Singleton.ConnectedToServer)
		{
			return;
		}
		bool flag = false;
		bool WasServerTime;
		if (RetryEvent)
		{
			if (EventTries > 1)
			{
				int num = 1;
				num = ((EventTries >= 5) ? 60 : EventTries);
				if (Game1.timemanager.GetDateTimeNow(out WasServerTime) > LastTimePolled.AddMinutes(num))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (eventholder.EndTime > Game1.timemanager.GetDateTimeNow(out WasServerTime) && !CurrentEventStaticHolder.HasCurrentlyActiveEvent && !CurrentEventStaticHolder.HasEventInTheFuture)
		{
			PersistentNetworkManager.GetEvent = true;
		}
		if (!HasPolled || PersistentNetworkManager.GetEvent || flag)
		{
			if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				if (FlagSettings.UnlockEventsAtGameStart || RouteSelectionManager.EventIconIsAvailable)
				{
					PersistentNetworkManager.GetEvent = false;
					DoEventDatRequest(player);
					HasPolled = true;
					LastTimePolled = Game1.timemanager.GetDateTimeNow(out WasServerTime);
				}
			}
			else
			{
				PersistentNetworkManager.GetEvent = false;
			}
		}
		NewEventWasFound = false;
	}

	public void DoEventDatRequest(Player player)
	{
		if (!IsPollingForEventData)
		{
			IsPollingForEventData = true;
			DoGetCurrentEventFromServer doGetCurrentEventFromServer = new DoGetCurrentEventFromServer(new GetCurrentEventFromServer(), EventDataResponseRetrieved);
		}
	}

	public void EggoneMoveThis_RequestEventInfoFromServer(DEL_EventDataResponseRetrieved outdelegate)
	{
		LatestEventResponse latestEventResponse = new LatestEventResponse();
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			latestEventResponse.error = ServerRequestErrorType.NoEventWasFound;
		}
		else
		{
			latestEventResponse.st = Game1.timemanager.GetDateTimeNow(out var _);
			latestEventResponse.et = latestEventResponse.st.AddDays(3.0);
			latestEventResponse.ID = 1;
		}
		outdelegate(latestEventResponse);
	}

	public void EventDataResponseRetrieved(LatestEventResponse response)
	{
		IsPollingForEventData = false;
		IsPollingForEventData = false;
		if (response.error != ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			EventTries++;
			RetryEvent = true;
			return;
		}
		RetryEvent = false;
		EventTries = 0;
		PersistentNetworkManager.GetEvent = false;
		CurrentEventStaticHolder.AddreshlyRetrievedEventInfo(new EventInfo(response));
	}
}
