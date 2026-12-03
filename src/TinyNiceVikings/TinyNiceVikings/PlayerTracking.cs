using SEngine;

namespace TinyNiceVikings;

internal class PlayerTracking
{
	private int SeaBattlesStarted;

	private int SeaBattlesCompleted;

	private int SeaBattlesLost;

	private int LandBattlesStarted;

	private int LandBattlesCompleted;

	private int LandBattlesLost;

	private int PVPBattlesStarted;

	private int PVPFriendBattlesStarted;

	private int PVPBattlesWon;

	private int PVPBattlesDrawn;

	private int PVPBattlesLost;

	private int PVPBattlesFinished;

	private int TotalRaidsFromOtherPlayers;

	private int TotalWinsFromOtherPlayers;

	private int TotalDrawsFromOtherPlayers;

	private int TotalTimesAnyEventEntered;

	private EventTrackInfo eventtrackinfo;

	public PlayerTracking()
	{
		eventtrackinfo = new EventTrackInfo();
	}

	public string[] GetSeaBattlesStarted()
	{
		SeaBattlesStarted++;
		return new string[2]
		{
			"SeaBattlesStarted",
			SeaBattlesStarted.ToString() ?? ""
		};
	}

	public string[] GetSeaBattlesCompleted(bool Increment = true)
	{
		if (Increment)
		{
			SeaBattlesCompleted++;
		}
		return new string[2]
		{
			"SeaBattlesCompleted",
			SeaBattlesCompleted.ToString() ?? ""
		};
	}

	public string[] GetSeaBattlesLost(bool Increment = true)
	{
		if (Increment)
		{
			SeaBattlesLost++;
		}
		return new string[2]
		{
			"SeaBattlesLost",
			SeaBattlesLost.ToString() ?? ""
		};
	}

	public string[] GetSeaBattlesWon()
	{
		SeaBattlesLost++;
		return new string[2]
		{
			"SeaBattlesWon",
			(SeaBattlesCompleted - SeaBattlesLost).ToString() ?? ""
		};
	}

	public string[] GetLandBattlesStarted()
	{
		LandBattlesStarted++;
		return new string[2]
		{
			"LandBattlesStarted",
			LandBattlesStarted.ToString() ?? ""
		};
	}

	public string[] GetLandBattlesLost(bool Increment = true)
	{
		if (Increment)
		{
			LandBattlesLost++;
		}
		return new string[2]
		{
			"LandBattlesLost",
			LandBattlesLost.ToString() ?? ""
		};
	}

	public string[] GetLandBattlesCompleted(bool Increment = true)
	{
		if (Increment)
		{
			LandBattlesCompleted++;
		}
		return new string[2]
		{
			"LandBattlesCompleted",
			LandBattlesCompleted.ToString() ?? ""
		};
	}

	public string[] GetPVPBattlesStarted(bool Increment = true)
	{
		if (Increment)
		{
			PVPBattlesStarted++;
		}
		return new string[2]
		{
			"PVPBattlesStarted",
			PVPBattlesStarted.ToString() ?? ""
		};
	}

	public string[] GetPVPFriendBattlesStarted(bool Increment = true)
	{
		if (Increment)
		{
			PVPFriendBattlesStarted++;
		}
		return new string[2]
		{
			"PVPFriendBattlesStarted",
			PVPFriendBattlesStarted.ToString() ?? ""
		};
	}

	public string[] GetPVPBattlesWon(bool Increment = true)
	{
		if (Increment)
		{
			PVPBattlesWon++;
		}
		return new string[2]
		{
			"PVPBattlesWon",
			PVPBattlesWon.ToString() ?? ""
		};
	}

	public string[] GetPVPBattleDraws(bool Increment = true)
	{
		if (Increment)
		{
			PVPBattlesDrawn++;
		}
		return new string[2]
		{
			"PVPBattlesDrawn",
			PVPBattlesDrawn.ToString() ?? ""
		};
	}

	public string[] GetPVPBattlesFinished(bool Increment = true)
	{
		if (Increment)
		{
			PVPBattlesFinished++;
		}
		return new string[2]
		{
			"PVPBattlesFinished",
			PVPBattlesFinished.ToString() ?? ""
		};
	}

	public string[] GetPVPBattlesLost(bool Increment = true)
	{
		if (Increment)
		{
			PVPBattlesLost++;
		}
		return new string[2]
		{
			"PVPBattlesLost",
			PVPBattlesLost.ToString() ?? ""
		};
	}

	public string[] GetTotalRaidsFromOtherPlayers(bool Increment = true)
	{
		if (Increment)
		{
			TotalRaidsFromOtherPlayers++;
		}
		return new string[2]
		{
			"TotalRaidsFromOtherPlayers",
			TotalRaidsFromOtherPlayers.ToString() ?? ""
		};
	}

	public string[] GetTotalDrawsFromOtherPlayers(bool Increment = true)
	{
		if (Increment)
		{
			TotalDrawsFromOtherPlayers++;
		}
		return new string[2]
		{
			"TotalDrawsFromOtherPlayers",
			TotalDrawsFromOtherPlayers.ToString() ?? ""
		};
	}

	public string[] GetTotalWinsFromOtherPlayers(bool Increment = true)
	{
		if (Increment)
		{
			TotalWinsFromOtherPlayers++;
		}
		return new string[2]
		{
			"TotalWinsFromOtherPlayers",
			TotalWinsFromOtherPlayers.ToString() ?? ""
		};
	}

	public string[] GetTotalTimesAnyEventEntered(bool Increment = true)
	{
		if (Increment)
		{
			TotalTimesAnyEventEntered++;
		}
		return new string[2]
		{
			"TotalTimesAnyEventEntered",
			TotalTimesAnyEventEntered.ToString() ?? ""
		};
	}

	public string[] GetTotalTimesThisEventEntered(string EventUID, bool Increment = true)
	{
		if (eventtrackinfo.UID != EventUID)
		{
			eventtrackinfo.UID = EventUID;
			eventtrackinfo.TotalTimesEnetered = 0;
		}
		if (Increment)
		{
			eventtrackinfo.TotalTimesEnetered++;
		}
		return new string[2]
		{
			"TotalTimesThisEventEntered",
			eventtrackinfo.TotalTimesEnetered.ToString() ?? ""
		};
	}

	public void SavePlayerTracking(Writer writer)
	{
		writer.WriteInt("l", SeaBattlesStarted);
		writer.WriteInt("l", SeaBattlesCompleted);
		writer.WriteInt("l", SeaBattlesLost);
		writer.WriteInt("l", LandBattlesStarted);
		writer.WriteInt("l", LandBattlesCompleted);
		writer.WriteInt("l", LandBattlesLost);
		writer.WriteInt("l", PVPBattlesStarted);
		writer.WriteInt("l", PVPFriendBattlesStarted);
		writer.WriteInt("l", PVPBattlesWon);
		writer.WriteInt("l", PVPBattlesDrawn);
		writer.WriteInt("l", PVPBattlesLost);
		writer.WriteInt("l", PVPBattlesFinished);
		writer.WriteInt("l", TotalRaidsFromOtherPlayers);
		writer.WriteInt("l", TotalWinsFromOtherPlayers);
		writer.WriteInt("l", TotalDrawsFromOtherPlayers);
		writer.WriteInt("l", TotalTimesAnyEventEntered);
		writer.WriteInt("l", eventtrackinfo.TotalTimesEnetered);
		writer.WriteString("l", eventtrackinfo.UID);
	}

	public void LoadPlayerTracking(Reader reader)
	{
		reader.ReadInt("l", ref SeaBattlesStarted);
		reader.ReadInt("l", ref SeaBattlesCompleted);
		reader.ReadInt("l", ref SeaBattlesLost);
		reader.ReadInt("l", ref LandBattlesStarted);
		reader.ReadInt("l", ref LandBattlesCompleted);
		reader.ReadInt("l", ref LandBattlesLost);
		reader.ReadInt("l", ref PVPBattlesStarted);
		reader.ReadInt("l", ref PVPFriendBattlesStarted);
		reader.ReadInt("l", ref PVPBattlesWon);
		reader.ReadInt("l", ref PVPBattlesDrawn);
		reader.ReadInt("l", ref PVPBattlesLost);
		reader.ReadInt("l", ref PVPBattlesFinished);
		reader.ReadInt("l", ref TotalRaidsFromOtherPlayers);
		reader.ReadInt("l", ref TotalWinsFromOtherPlayers);
		reader.ReadInt("l", ref TotalDrawsFromOtherPlayers);
		reader.ReadInt("l", ref TotalTimesAnyEventEntered);
		reader.ReadInt("l", ref eventtrackinfo.TotalTimesEnetered);
		reader.ReadString("l", ref eventtrackinfo.UID);
	}
}
