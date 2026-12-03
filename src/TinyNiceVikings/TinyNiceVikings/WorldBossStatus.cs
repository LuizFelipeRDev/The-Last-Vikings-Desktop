using System;
using System.Collections.Generic;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Events.CurrentEvent;

namespace TinyNiceVikings;

internal class WorldBossStatus
{
	private DateTime TimeBattleWillEnd;

	public string TimerRemainingForEvent;

	private bool TimeHasBeenSet;

	public List<WorldBossEventPack> worldeventhistory;

	private int TkCS;

	private DateTime lasttimecycled;

	public int CurrentEventUID;

	public WorldBossStatus()
	{
		CurrentEventUID = -1;
		TimeHasBeenSet = false;
		TimerRemainingForEvent = " ";
		worldeventhistory = new List<WorldBossEventPack>();
		lasttimecycled = default(DateTime);
	}

	public int GetCoOpScore(int EventID, bool QuickGet)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetCoopScore(QuickGet);
			}
		}
		return result;
	}

	public void SetCoOpScore(int EventID, int TeamScore)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				worldeventhistory[i].SetCo_OpScore(TeamScore);
			}
		}
	}

	public int GetPartySize_ExcludingSelf(int EventID)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetPartySize_ExcludingSelf();
			}
		}
		return result;
	}

	public void AddNewScore(int EventID, int NewScore, Player player, int Lvl, int Tk)
	{
		bool flag = false;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				flag = true;
				worldeventhistory[i].SetScore(NewScore);
				worldeventhistory[i].AddTokens(Tk);
				if (Lvl > worldeventhistory[i].HighestWaveBeaten)
				{
					worldeventhistory[i].HighestWaveBeaten = Lvl;
				}
			}
		}
		if (!flag)
		{
			AddNewEvent(EventID, player, NewScore, Lvl, Tk);
		}
	}

	public bool HasPlayerPlayedThisEvent(int EventID)
	{
		bool result = false;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = true;
			}
		}
		return result;
	}

	public int GetTokens(int EventID)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetTokens();
			}
		}
		return result;
	}

	public void Cl(int EventID)
	{
		int num = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				worldeventhistory[i].GetCliam(SetClaim: true);
			}
		}
	}

	public void CheckForDelete()
	{
		if (!SpringCommManager.Singleton.ConnectedToServer)
		{
			return;
		}
		bool WasServerTime;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		int num = -1;
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			num = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
		}
		int num2 = -1;
		if (CurrentEventStaticHolder.HasEventInTheFuture)
		{
			num2 = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).Event_ID;
		}
		if (!WasServerTime || worldeventhistory == null)
		{
			return;
		}
		for (int num3 = worldeventhistory.Count - 1; num3 > -1; num3--)
		{
			if (worldeventhistory[num3].GetCliam())
			{
				worldeventhistory.RemoveAt(num3);
			}
			else if (worldeventhistory[num3].GetPlayerAtomicScore() == 0 && worldeventhistory[num3].GetPlayerCollectiveScore() == 0 && worldeventhistory[num3].GetCoopScore(QuickGet: true) == 0 && worldeventhistory[num3].EventID != num2 && worldeventhistory[num3].EventID != num)
			{
				worldeventhistory.RemoveAt(num3);
			}
		}
	}

	public void SetRank(int EventID, int NewRank, bool ForceFinal)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				worldeventhistory[i].LastRank = NewRank;
				worldeventhistory[i].RankIsLocked = ForceFinal;
			}
		}
	}

	public void DeleteAllEventData()
	{
		worldeventhistory = new List<WorldBossEventPack>();
	}

	public int GetFinalRank(int EventID, out bool IsFinal)
	{
		int result = -1;
		IsFinal = false;
		if (worldeventhistory != null)
		{
			for (int i = 0; i < worldeventhistory.Count; i++)
			{
				if (EventID == worldeventhistory[i].EventID)
				{
					result = worldeventhistory[i].LastRank;
					IsFinal = worldeventhistory[i].RankIsLocked;
				}
			}
		}
		return result;
	}

	public int getAtomicScore(int EventID)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetPlayerAtomicScore();
			}
		}
		return result;
	}

	public int getScore(int EventID)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetPlayerCollectiveScore();
			}
		}
		return result;
	}

	public bool GetCC(int EventID)
	{
		bool result = true;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].GetCliam();
			}
		}
		return result;
	}

	public void UpdateBossTimer(EventHolder eventholder)
	{
		if (!TimeHasBeenSet)
		{
			TimeBattleWillEnd = eventholder.EndTime;
			TimeHasBeenSet = true;
		}
		if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			return;
		}
		if (TimeBattleWillEnd.Year < 2000)
		{
			TimeBattleWillEnd = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventEndTime;
		}
		bool WasServerTime;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		if (dateTimeNow > TimeBattleWillEnd)
		{
			TimerRemainingForEvent = Localization.GetText(1315);
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				TimeBattleWillEnd = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventEndTime;
			}
			if (DateTime.Now > lasttimecycled.AddSeconds(30.0))
			{
				lasttimecycled = DateTime.Now;
				CurrentEventStaticHolder.RefreshActiveTimings();
			}
		}
		else
		{
			TimerRemainingForEvent = TextFunctions.GetTimeRemainingStatusString(new TimeSpan(Game1.timemanager.GetDateTimeNow(out WasServerTime).Ticks), new TimeSpan(TimeBattleWillEnd.Ticks));
		}
	}

	public int GetMaxWaveReached(int EventID)
	{
		int result = 0;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventID == worldeventhistory[i].EventID)
			{
				result = worldeventhistory[i].HighestWaveBeaten;
			}
		}
		return result;
	}

	public void AddNewEvent(int EventUID, Player player, int Score, int Lvl, int Tk)
	{
		bool flag = false;
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			if (EventUID == worldeventhistory[i].EventID)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			WorldBossEventPack worldBossEventPack = new WorldBossEventPack(EventUID, player.party);
			worldBossEventPack.SetScore(Score);
			worldBossEventPack.HighestWaveBeaten = Lvl;
			worldBossEventPack.AddTokens(Tk);
			worldeventhistory.Add(worldBossEventPack);
		}
	}

	public void SaveWorldBossInfo(Writer writer)
	{
		writer.WriteInt("w", worldeventhistory.Count);
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveWorldBossEventPack(writer);
		}
	}

	public void LoadWorldBoasInfo(Reader reader, int VersionNumber)
	{
		if (VersionNumber > 3)
		{
			worldeventhistory = new List<WorldBossEventPack>();
			int _out = 0;
			reader.ReadInt("w", ref _out);
			for (int i = 0; i < _out; i++)
			{
				WorldBossEventPack worldBossEventPack = new WorldBossEventPack();
				worldBossEventPack.LoadWorldBossEventPack(reader);
				worldeventhistory.Add(worldBossEventPack);
			}
		}
	}

	public void SaveV6(Writer writer)
	{
		writer.WriteString("w", CurrentEventUID.ToString());
	}

	public void LoadV6(Reader reader)
	{
		string _out = "";
		reader.ReadString("w", ref _out);
		if (!string.IsNullOrEmpty(_out) && !(_out == "null"))
		{
			CurrentEventUID = Convert.ToInt32(_out);
		}
	}

	public void SaveV36(Writer writer)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveV36(writer);
		}
	}

	public void LoadV36(Reader reader)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].LoadV36(reader);
		}
	}

	public void SaveV38(Writer writer)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveV38(writer);
		}
		writer.WriteInt("w", TkCS);
	}

	public void LoadV38(Reader reader, int versionnumberforload)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].LoadV38(reader, versionnumberforload);
		}
		reader.ReadInt("w", ref TkCS);
	}

	public void SaveV41(Writer writer)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveV41(writer);
		}
	}

	public void LoadV41(Reader reader)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].LoadV41(reader);
		}
	}

	public void SaveV42(Writer writer)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveV42(writer);
		}
	}

	public void LoadV42(Reader reader)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].LoadV42(reader);
		}
	}

	public void LoadV44(Reader reader)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].LoadV44(reader);
		}
	}

	public void SaveV44(Writer writer)
	{
		for (int i = 0; i < worldeventhistory.Count; i++)
		{
			worldeventhistory[i].SaveV44(writer);
		}
	}
}
