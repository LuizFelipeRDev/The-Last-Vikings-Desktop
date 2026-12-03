using System;
using SEngine;

namespace TinyNiceVikings.Network.Events;

internal class EventInfo
{
	public DateTime EventStartTime;

	public DateTime EventEndTime;

	public int Event_ID;

	public int VersionNumberForEvent;

	public string EventDisplayName;

	public string EventRewardData;

	public string EventInfoPayloadString;

	private byte Platforms;

	public string webLinkForCrosPromo;

	public string TextForCrossPromo;

	private EventReward eventreeward;

	public EventInfo(LatestEventResponse response)
	{
		EventStartTime = response.st;
		EventEndTime = response.et;
		Event_ID = response.ID;
		VersionNumberForEvent = response.V;
		EventDisplayName = response.EvNme;
		EventRewardData = response.Rwad;
		EventInfoPayloadString = response.PLoad;
		Platforms = response.Pf;
		webLinkForCrosPromo = response.ww;
		TextForCrossPromo = response.t;
	}

	public EventReward GetEventReward(Player player)
	{
		if (eventreeward == null)
		{
			eventreeward = new EventReward(EventRewardData, player);
		}
		return eventreeward;
	}

	public EventInfo(Reader reader)
	{
		long _out = 0L;
		reader.ReadLong("e", ref _out);
		EventStartTime = new DateTime(_out);
		reader.ReadLong("e", ref _out);
		EventEndTime = new DateTime(_out);
		reader.ReadInt("e", ref Event_ID);
		reader.ReadInt("e", ref VersionNumberForEvent);
		reader.ReadString("e", ref EventDisplayName);
		reader.ReadString("e", ref EventRewardData);
		reader.ReadString("e", ref EventInfoPayloadString);
		reader.ReadString("e", ref webLinkForCrosPromo);
		reader.ReadString("e", ref TextForCrossPromo);
		Platforms = 0;
		reader.ReadByte("e", ref Platforms);
	}

	public void SaveEventInfo(Writer writer)
	{
		writer.WriteLong("e", EventStartTime.Ticks);
		writer.WriteLong("e", EventEndTime.Ticks);
		writer.WriteInt("e", Event_ID);
		writer.WriteInt("e", VersionNumberForEvent);
		writer.WriteString("e", EventDisplayName);
		writer.WriteString("e", EventRewardData);
		writer.WriteString("e", EventInfoPayloadString);
		writer.WriteString("e", webLinkForCrosPromo);
		writer.WriteString("e", TextForCrossPromo);
		Platforms = 0;
		writer.WriteByte("e", Platforms);
	}
}
