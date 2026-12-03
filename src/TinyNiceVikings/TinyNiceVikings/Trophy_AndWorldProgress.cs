using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings;

internal class Trophy_AndWorldProgress
{
	public List<TrophyCollection> trophiesandprogress_FullWave;

	public List<Vector2Int> GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage;

	public Trophy_AndWorldProgress()
	{
		trophiesandprogress_FullWave = new List<TrophyCollection>();
		TrophyCollection item = new TrophyCollection(0);
		trophiesandprogress_FullWave.Add(item);
		GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage = new List<Vector2Int>();
	}

	public void SetGuardianCompleteAfterCutSCene(TownName Townname, int Wave, PlayerStats stats)
	{
		Vector2Int vector2Int = new Vector2Int(Wave, (int)Townname);
		bool flag = false;
		for (int i = 0; i < GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count; i++)
		{
			if (GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage[i].X == vector2Int.X && GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage[i].Y == vector2Int.Y)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Add(vector2Int);
		}
		CheckGuardianForUnlockingEvents(stats);
	}

	public void CheckGuardianForUnlockingEvents(PlayerStats stats)
	{
		if (GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count > 1)
		{
			stats.EventsAreUnlocked = true;
		}
	}

	public int GetMostPopularStartingCheckPoint()
	{
		return 0;
	}

	public int GetMostPopularPortToRaid()
	{
		return 0;
	}

	public int GetMostPopularPortToDieAt()
	{
		return 0;
	}

	public bool IsLandBattleAvailableInFirstFiveStates()
	{
		bool flag = false;
		for (int i = 0; i < 5; i++)
		{
			if (!flag && trophiesandprogress_FullWave[0].relicstatuses[i].BarricadeHealthRemaining <= 0 && trophiesandprogress_FullWave[0].relicstatuses[i].IsLandBattleAvailable())
			{
				flag = true;
			}
		}
		return flag;
	}

	public void SetTrophyDestroyedByOtherPlayer(int Wave, int RelicIndex, string OtherPlayerUID, string OtherPlayerDisplayName)
	{
		if (trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].ThisTownStatus == TOWNSTATUS.Held)
		{
			trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].ThisTownStatus = TOWNSTATUS.DestroyedInPVPRace;
		}
		else if (trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
		{
			trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].EnemyPlayerName = OtherPlayerDisplayName;
			trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].EnemyPlayerUID = OtherPlayerUID;
			trophiesandprogress_FullWave[Wave].relicstatuses[RelicIndex].Thisrelicstatus = RELICSTATUS.DESTROYEDBYOTHERPLAYERBYROWINGFURTHER;
		}
	}

	public void GetIndexOfRandomTrophyToDestroy(out int TrophyIndex, out int Wave, Player player, bool SetForSinkingShip = true)
	{
		TrophyIndex = -1;
		Wave = -1;
		int num = 0;
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			for (int j = 0; j < trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
			{
				if (trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
				{
					num++;
				}
			}
		}
		num = Game1.Rnd.Next(0, num);
		for (int k = 0; k < trophiesandprogress_FullWave.Count; k++)
		{
			for (int l = 0; l < trophiesandprogress_FullWave[k].relicstatuses.Length; l++)
			{
				if (TrophyIndex < 0 && trophiesandprogress_FullWave[k].relicstatuses[l].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER && TrophyIndex < 0)
				{
					num--;
					if (num < 0)
					{
						TrophyIndex = l;
						Wave = k;
					}
				}
			}
		}
		if (SetForSinkingShip)
		{
			if (player.stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies > 2 && (Game1.Rnd.Next(0, 2) == 0 || player.stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies >= 4))
			{
				TrophyIndex = -1;
				Wave = -1;
			}
			if (player.stats.ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy > 1)
			{
				if (Game1.Rnd.Next(0, 2) == 0 && player.stats.ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy > 4)
				{
					TrophyIndex = -1;
					Wave = -1;
				}
				else if (Game1.Rnd.Next(0, 4) == 0)
				{
					TrophyIndex = -1;
					Wave = -1;
				}
			}
			if (player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: false, out var _) < 5)
			{
				TrophyIndex = -1;
				Wave = -1;
			}
		}
		if (!(TrophyIndex > -1 && SetForSinkingShip))
		{
		}
	}

	public void SwitchRelicStatusAfterSinkingShip(int RelicIndex, int WaveIndex)
	{
		if (trophiesandprogress_FullWave[WaveIndex].relicstatuses[RelicIndex].ThisTownStatus == TOWNSTATUS.Held)
		{
			trophiesandprogress_FullWave[WaveIndex].relicstatuses[RelicIndex].ThisTownStatus = TOWNSTATUS.DestroyedBySinkingShip;
		}
		else
		{
			trophiesandprogress_FullWave[WaveIndex].relicstatuses[RelicIndex].Thisrelicstatus = RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP;
		}
	}

	public void GetStageToPlayForMissions(out int Wave, out int Stage, bool ForceLandBattle)
	{
		int num = 0;
		Wave = 0;
		Stage = 0;
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			for (int j = 0; j < trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
			{
				if (!ForceLandBattle)
				{
					if (trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus != RELICSTATUS.NOTHELD)
					{
						num++;
					}
				}
				else if (trophiesandprogress_FullWave[i].relicstatuses[j].ThisTownStatus != TOWNSTATUS.NeverTaken)
				{
					num++;
				}
			}
		}
		int num2 = Game1.Rnd.Next(0, num);
		num = 0;
		for (int k = 0; k < trophiesandprogress_FullWave.Count; k++)
		{
			for (int l = 0; l < trophiesandprogress_FullWave[k].relicstatuses.Length; l++)
			{
				if (!ForceLandBattle)
				{
					if (trophiesandprogress_FullWave[k].relicstatuses[l].Thisrelicstatus != RELICSTATUS.NOTHELD)
					{
						if (num == num2)
						{
							Wave = k;
							Stage = l;
						}
						num++;
					}
				}
				else if (trophiesandprogress_FullWave[k].relicstatuses[l].ThisTownStatus != TOWNSTATUS.NeverTaken)
				{
					if (num == num2)
					{
						Wave = k;
						Stage = l;
					}
					num++;
				}
			}
		}
	}

	public int GetHighestTownIndexEvereReached(bool getHighestTownFromAnyWaveForRelicDisplay, out int HighestWave)
	{
		HighestWave = 0;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			for (int j = 0; j < trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
			{
				if (trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus == RELICSTATUS.NOTHELD)
				{
					continue;
				}
				if (getHighestTownFromAnyWaveForRelicDisplay)
				{
					if (num2 < j)
					{
						num2 = j;
					}
				}
				else
				{
					num2 = num + j;
					HighestWave = i;
				}
			}
			num += trophiesandprogress_FullWave[i].relicstatuses.Length;
		}
		return num2;
	}

	public int GetWhichWaveIsThisTownIndexFrom(int TwonIndex)
	{
		int num = 0;
		for (int i = 0; i < trophiesandprogress_FullWave[trophiesandprogress_FullWave.Count - 1].relicstatuses.Length; i++)
		{
			num += trophiesandprogress_FullWave[i].relicstatuses.Length;
			if (num > TwonIndex)
			{
				return i;
			}
		}
		return 0;
	}

	public bool HasThisThisCityComplete(Route route, TownName townname, int Wave)
	{
		bool result = false;
		if (Wave < trophiesandprogress_FullWave.Count && trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
		{
			result = true;
		}
		return result;
	}

	public void PlayerJustCompletedThisLandBattle(int Wave, int TownIndex, bool PlayerLostGame)
	{
		trophiesandprogress_FullWave[Wave].relicstatuses[TownIndex].LandBattleWasJustCompleted(PlayerLostGame);
	}

	public void GiveRelicNow(int Wave, PlayerStats stats)
	{
		AddWaves(Wave);
		stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies--;
		if (stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies < 0)
		{
			stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies = 0;
		}
		int num = -1;
		for (int i = 0; i < trophiesandprogress_FullWave[Wave].relicstatuses.Length; i++)
		{
			if (trophiesandprogress_FullWave[Wave].relicstatuses[i].Thisrelicstatus == RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN)
			{
				num = i;
				trophiesandprogress_FullWave[Wave].relicstatuses[i].Thisrelicstatus = RELICSTATUS.HELDBYPLAYER;
			}
		}
		if (num == trophiesandprogress_FullWave[Wave].relicstatuses.Length - 1 && Wave == trophiesandprogress_FullWave.Count - 1)
		{
			AddWaves(Wave, ForceAdd: true);
		}
	}

	public void AddWaves(int Wave, bool ForceAdd = false)
	{
		if (ForceAdd)
		{
			TrophyCollection item = new TrophyCollection(trophiesandprogress_FullWave.Count);
			trophiesandprogress_FullWave.Add(item);
			return;
		}
		while (Wave >= trophiesandprogress_FullWave.Count)
		{
			TrophyCollection item2 = new TrophyCollection(trophiesandprogress_FullWave.Count);
			trophiesandprogress_FullWave.Add(item2);
		}
	}

	public void PlayerCompletedASinglePlayerRaid(Route route, TownName townname, int Wave, ref int ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy)
	{
		AddWaves(Wave);
		if (townname >= TownName.England25 && Wave == trophiesandprogress_FullWave.Count - 1)
		{
			AddWaves(Wave, ForceAdd: true);
		}
		if (trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			trophiesandprogress_FullWave[Wave].PlayerTookRelicFromCompletingTown((int)townname, ref ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy);
		}
		trophiesandprogress_FullWave[Wave].NumberOfTimeseEachStageRaided[(int)townname]++;
		trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].ThisTownWasJustRaided(RaidCharacterManager.ArmyUnitsAlive - 1);
	}

	public int GetNumberOfMedalsProgress(Route route, int Wave = 0)
	{
		int num = 0;
		if (Wave < trophiesandprogress_FullWave.Count)
		{
			for (int i = 0; i < trophiesandprogress_FullWave[Wave].relicstatuses.Length; i++)
			{
				if (trophiesandprogress_FullWave[Wave].relicstatuses[i].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void SaveTrophyCollection(Writer writer)
	{
		writer.WriteInt("d", trophiesandprogress_FullWave.Count);
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			trophiesandprogress_FullWave[i].SaveTrophyCollection(writer);
		}
	}

	public void LoadTrophyCollection(Reader reader, int VersionNumber_ForLoad)
	{
		int _out = 0;
		reader.ReadInt("d", ref _out);
		trophiesandprogress_FullWave = new List<TrophyCollection>();
		for (int i = 0; i < _out; i++)
		{
			TrophyCollection trophyCollection = new TrophyCollection(i);
			trophyCollection.LoadTrophyCollection(reader, VersionNumber_ForLoad, i);
			trophiesandprogress_FullWave.Add(trophyCollection);
		}
	}

	public void LoadV18(Reader reader)
	{
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			trophiesandprogress_FullWave[i].LoadV18(reader, i);
		}
	}

	public void SaveV18(Writer writer)
	{
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			trophiesandprogress_FullWave[i].SaveV18(writer, i);
		}
	}

	public void LoadV21(Reader reader)
	{
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			trophiesandprogress_FullWave[i].LoadV21(reader);
		}
	}

	public void SaveV21(Writer writer)
	{
		for (int i = 0; i < trophiesandprogress_FullWave.Count; i++)
		{
			trophiesandprogress_FullWave[i].SaveV21(writer);
		}
	}

	public void loadV22(Reader reader)
	{
		GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage = new List<Vector2Int>();
		int _out = 0;
		reader.ReadInt("d", ref _out);
		for (int i = 0; i < _out; i++)
		{
			Vector2Int vector2Int = new Vector2Int();
			vector2Int.LoadVector2Int(reader);
			GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Add(vector2Int);
		}
	}

	public void SaveV22(Writer writer)
	{
		writer.WriteInt("d", GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count);
		for (int i = 0; i < GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count; i++)
		{
			GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage[i].SaveVector2Int(writer);
		}
	}
}
