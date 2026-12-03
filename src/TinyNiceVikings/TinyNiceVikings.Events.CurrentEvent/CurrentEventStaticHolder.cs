using System;
using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Events;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class CurrentEventStaticHolder
{
	private static List<EventInfo> AllRetrievedEventInfo = new List<EventInfo>();

	private static int LastFoundEvent = -1;

	private static int LastCompletedEvent_FromThePast = -1;

	private static int FutureEventIndex = -1;

	internal static bool HasCurrentlyActiveEvent = false;

	internal static bool HasEventInThePast = false;

	internal static bool HasEventInTheFuture = false;

	private static DateTime LastDateTimeRefreshed;

	internal static bool IsServerTime;

	internal static void ResetResetOnRestartGameFromCloudSave()
	{
		HasCurrentlyActiveEvent = false;
		HasEventInThePast = false;
		HasEventInTheFuture = false;
	}

	internal static void AddreshlyRetrievedEventInfo(EventInfo eventinfo)
	{
		if (AllRetrievedEventInfo == null)
		{
			AllRetrievedEventInfo = new List<EventInfo>();
		}
		bool flag = false;
		for (int i = 0; i < AllRetrievedEventInfo.Count; i++)
		{
			if (AllRetrievedEventInfo[i].Event_ID == eventinfo.Event_ID && eventinfo.EventEndTime == AllRetrievedEventInfo[i].EventEndTime)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			AllRetrievedEventInfo.Add(eventinfo);
		}
		RefreshActiveTimings();
		if (!HasCurrentlyActiveEvent && !HasEventInTheFuture)
		{
			PersistentNetworkManager.GetEvent = true;
		}
		if (eventinfo.VersionNumberForEvent > Game1.VersionNumber)
		{
			Message_Serverstatus message_Serverstatus = new Message_Serverstatus();
			message_Serverstatus.VersionNumberForThisUsersRegionAndPlatform = 1000;
			PendingMessages.AddNewmessage(message_Serverstatus, null);
		}
	}

	internal static void ClearAllEvents()
	{
	}

	internal static EventInfo GetEventInfo(int EventID)
	{
		for (int i = 0; i < AllRetrievedEventInfo.Count; i++)
		{
			if (AllRetrievedEventInfo[i].Event_ID == EventID)
			{
				return AllRetrievedEventInfo[i];
			}
		}
		return null;
	}

	internal static string gr(int UID)
	{
		string result = "";
		for (int i = 0; i < AllRetrievedEventInfo.Count; i++)
		{
			if (AllRetrievedEventInfo[i].Event_ID == UID)
			{
				result = AllRetrievedEventInfo[i].EventRewardData;
			}
		}
		return result;
	}

	internal static void SetUpEvent(ref EventHolder eventholder)
	{
		eventholder.SetUpOnlineEvent(QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true));
	}

	internal static EventInfo QuickGetEventFrom_FUTURE_CheckFirst(bool QuickGet)
	{
		if (HasEventInTheFuture && FutureEventIndex > -1 && FutureEventIndex < AllRetrievedEventInfo.Count)
		{
			return AllRetrievedEventInfo[FutureEventIndex];
		}
		return null;
	}

	internal static EventInfo QuickGetEventFrom_PAST_CheckFirst(bool QuickGet)
	{
		if (!QuickGet)
		{
			RefreshActiveTimings();
		}
		if (HasEventInThePast && LastCompletedEvent_FromThePast > -1 && LastCompletedEvent_FromThePast < AllRetrievedEventInfo.Count)
		{
			return AllRetrievedEventInfo[LastCompletedEvent_FromThePast];
		}
		return null;
	}

	internal static EventInfo QuickGet_CURRENTLYACTIVE_CheckFirst(bool QuickGet)
	{
		if (!QuickGet)
		{
			RefreshActiveTimings();
		}
		if (HasCurrentlyActiveEvent && LastFoundEvent > -1 && LastFoundEvent < AllRetrievedEventInfo.Count)
		{
			return AllRetrievedEventInfo[LastFoundEvent];
		}
		return null;
	}

	internal static void RefreshPastEvents(Player player)
	{
	}

	internal static void RefreshActiveTimings()
	{
		bool flag = false;
		DateTime dateTime = default(DateTime);
		DateTime dateTime2 = new DateTime(4000, 1, 1);
		LastCompletedEvent_FromThePast = -1;
		LastFoundEvent = -1;
		FutureEventIndex = -1;
		HasEventInTheFuture = false;
		HasCurrentlyActiveEvent = false;
		HasEventInThePast = false;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out IsServerTime);
		if (IsServerTime)
		{
			LastDateTimeRefreshed = dateTimeNow;
		}
		if (AllRetrievedEventInfo == null)
		{
			return;
		}
		for (int i = 0; i < AllRetrievedEventInfo.Count; i++)
		{
			if (AllRetrievedEventInfo[i].EventStartTime < dateTimeNow && AllRetrievedEventInfo[i].EventEndTime > dateTimeNow)
			{
				if (flag)
				{
				}
				flag = true;
				HasCurrentlyActiveEvent = true;
				LastFoundEvent = i;
			}
			if (AllRetrievedEventInfo[i].EventEndTime < dateTimeNow && AllRetrievedEventInfo[i].EventEndTime > dateTime)
			{
				dateTime = AllRetrievedEventInfo[i].EventEndTime;
				LastCompletedEvent_FromThePast = i;
				HasEventInThePast = true;
			}
			if (AllRetrievedEventInfo[i].EventStartTime > dateTimeNow && AllRetrievedEventInfo[i].EventStartTime < dateTime2)
			{
				dateTime2 = AllRetrievedEventInfo[i].EventStartTime;
				HasEventInTheFuture = true;
				FutureEventIndex = i;
			}
		}
	}

	internal static void SavestatEvents(Writer writer)
	{
		if (AllRetrievedEventInfo.Count > 50)
		{
			List<EventInfo> list = new List<EventInfo>();
			int num = 0;
			for (int i = AllRetrievedEventInfo.Count - 50; i < AllRetrievedEventInfo.Count; i++)
			{
				if (i > -1)
				{
					list.Add(AllRetrievedEventInfo[i]);
				}
			}
			AllRetrievedEventInfo = null;
			AllRetrievedEventInfo = list;
		}
		writer.WriteInt("e", AllRetrievedEventInfo.Count);
		for (int j = 0; j < AllRetrievedEventInfo.Count; j++)
		{
			AllRetrievedEventInfo[j].SaveEventInfo(writer);
		}
	}

	internal static void LoadstatEvents(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("e", ref _out);
		AllRetrievedEventInfo = new List<EventInfo>();
		for (int i = 0; i < _out; i++)
		{
			EventInfo item = new EventInfo(reader);
			AllRetrievedEventInfo.Add(item);
		}
	}
}
