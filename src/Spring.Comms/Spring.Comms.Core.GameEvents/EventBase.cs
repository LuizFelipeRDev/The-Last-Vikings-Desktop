using System;

namespace Spring.Comms.Core.GameEvents;

public class EventBase
{
	public DateTime revealeventtime;

	public DateTime starteventtime;

	public DateTime endeventtime;

	public DateTime eventexpiretime;

	public int EntryTickets;

	public Ev_TimePeriodForTickets ticketperiod;

	public int TicketRefreshAmount;

	public byte TimeSecondary;

	public EventPlatforms PlatformsAvailable;

	public Ev_Group entrygroup = Ev_Group.Individual;

	public Ev_ScoreType scoretype = Ev_ScoreType.Additive;

	public Ev_ScoreType clanScoreType = Ev_ScoreType.Additive;

	public Ev_GoalType goaltype = Ev_GoalType.Best;

	public PartyType eventclan = PartyType.None;

	public int TGTScore;

	public string EventUID;

	public string EventName;

	public string ObjectiveString;

	public bool IsAPersistentEvent;

	public string RewardString;

	public string ParticipationRewardString;

	public string EventData;

	public bool Beta;

	public EventBase()
	{
		eventclan = PartyType.None;
	}

	public static EventBase GetEventBaseFromStringArr(string[] allStrings)
	{
		EventBase eventBase = new EventBase();
		for (int i = 0; i < allStrings.Length; i += 2)
		{
			if (allStrings[i] == "EventName")
			{
				eventBase.EventName = allStrings[i + 1];
			}
			else if (allStrings[i] == "EventData")
			{
				eventBase.EventData = allStrings[i + 1];
			}
			else if (allStrings[i] == "EventUID")
			{
				eventBase.EventUID = allStrings[i + 1];
			}
			else if (allStrings[i] == "ParticipationRewardString")
			{
				eventBase.ParticipationRewardString = allStrings[i + 1];
			}
			else if (allStrings[i] == "RewardString")
			{
				eventBase.RewardString = allStrings[i + 1];
			}
			else if (allStrings[i] == "ObjectiveString")
			{
				eventBase.ObjectiveString = allStrings[i + 1];
			}
			else if (allStrings[i] == "goaltype")
			{
				eventBase.goaltype = (Ev_GoalType)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "scoretype")
			{
				eventBase.scoretype = (Ev_ScoreType)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "entrygroup")
			{
				eventBase.entrygroup = (Ev_Group)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "EntryTickets")
			{
				eventBase.EntryTickets = int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "PlatformsAvailable")
			{
				eventBase.PlatformsAvailable = (EventPlatforms)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "ticketperiod")
			{
				eventBase.ticketperiod = (Ev_TimePeriodForTickets)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "TGTScore")
			{
				eventBase.TGTScore = int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "TimeSecondary")
			{
				eventBase.TimeSecondary = byte.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "starteventtime")
			{
				eventBase.starteventtime = new DateTime(long.Parse(allStrings[i + 1]));
			}
			else if (allStrings[i] == "endeventtime")
			{
				eventBase.endeventtime = new DateTime(long.Parse(allStrings[i + 1]));
			}
			else if (allStrings[i] == "revealeventtime")
			{
				eventBase.revealeventtime = new DateTime(long.Parse(allStrings[i + 1]));
			}
			else if (allStrings[i] == "eventexpiretime")
			{
				eventBase.eventexpiretime = new DateTime(long.Parse(allStrings[i + 1]));
			}
			else if (allStrings[i] == "eventclan")
			{
				eventBase.eventclan = (PartyType)int.Parse(allStrings[i + 1]);
			}
			else if (allStrings[i] == "clanscoretype")
			{
				eventBase.clanScoreType = (Ev_ScoreType)int.Parse(allStrings[i + 1]);
			}
		}
		return eventBase;
	}

	public static bool CheckPlatform(EventPlatforms inPlatformFlags, EventPlatforms inFlagToCheckFor)
	{
		if ((inPlatformFlags & inFlagToCheckFor) == inFlagToCheckFor)
		{
			return true;
		}
		return false;
	}

	public static string GetPlatformString(EventPlatforms inPlatformFlags)
	{
		return inPlatformFlags.ToString();
	}

	public void ExampleUseCaseForCheckPlatform()
	{
		CheckPlatform(PlatformsAvailable, EventPlatforms.PS4);
	}
}
