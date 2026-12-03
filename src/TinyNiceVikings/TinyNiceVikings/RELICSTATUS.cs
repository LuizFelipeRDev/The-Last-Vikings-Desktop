using System;
using SEngine;
using TinyNiceVikings.BeachBattle.Barricade;
using TinyNiceVikings.Game;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings;

internal enum RELICSTATUS
{
	HELDBYPLAYER,
	NOTHELD,
	DESTROYEDBYPLAYERSINKINGSHIP,
	DESTROYEDBYOHERPLAYERINRAID,
	DESTROYEDBYOTHERPLAYERBYROWINGFURTHER,
	RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN,
	DESTROYEDBYPLAYERSINKINGSHIP_WAITINGTOSHOW
}
internal class RelicStatus
{
	public RELICSTATUS Thisrelicstatus;

	public string EnemyPlayerName;

	public string EnemyPlayerUID;

	public int NumberOfTimesThisRelicUsedAsAStartpoint;

	public int NumberOfTimesThisPortRaided;

	public int BarricadeHealthRemaining;

	public long TimeOceanLastRaided;

	public TOWNSTATUS ThisTownStatus;

	public long TimeThisTownLastBeaten;

	public int TimesThisLandBattleBeaten;

	public int TimesThisLandBattleLost;

	public int TimesPlayerDiedWhileAproachingThisPort;

	public RelicStatus(int TownID, int Wave)
	{
		Thisrelicstatus = RELICSTATUS.NOTHELD;
		EnemyPlayerName = "";
		EnemyPlayerUID = "";
		ThisTownStatus = TOWNSTATUS.NeverTaken;
		BarricadeHealthRemaining = BarricadeSmashData.GetDefaultBarricadeSmashCounter((TownName)TownID, Wave);
	}

	public void HitBarricade(int DamageDone)
	{
		BarricadeHealthRemaining -= DamageDone;
		if (BarricadeHealthRemaining <= 0)
		{
			BarricadeHealthRemaining = 0;
			LiveStats.BarricadeJustDestroyed = true;
		}
	}

	public void ThisTownWasJustRaided(int VikingsLeftbehind)
	{
		if (BarricadeHealthRemaining > 0 && !FlagSettings.UsenewTapBarricadeMode)
		{
			BarricadeHealthRemaining -= VikingsLeftbehind + 1;
			if (BarricadeHealthRemaining <= 0)
			{
				BarricadeHealthRemaining = 0;
				LiveStats.BarricadeJustDestroyed = true;
			}
		}
		bool WasServerTime;
		long ticks = Game1.timemanager.GetDateTimeNow(out WasServerTime).Ticks;
		if (ticks > TimeOceanLastRaided || WasServerTime)
		{
			TimeOceanLastRaided = ticks;
		}
		else
		{
			TimeOceanLastRaided = new DateTime(TimeOceanLastRaided).AddHours(1.0).Ticks;
		}
	}

	public void LandBattleWasJustCompleted(bool PlayerLostGame)
	{
		if (!PlayerLostGame)
		{
			GaneOverHandler.PlayerLostSinglePlayerGame = false;
			TimeThisTownLastBeaten = Game1.timemanager.GetDateTimeNow(out var _).Ticks;
			if (ThisTownStatus == TOWNSTATUS.NeverTaken || ThisTownStatus == TOWNSTATUS.DestroyedBySinkingShip || ThisTownStatus == TOWNSTATUS.DestroyedInPVPRace)
			{
				TrophyCollection.NewRelicWasTakenThisRound = true;
				ThisTownStatus = TOWNSTATUS.JustTaken_WaitingToShowInRewardsScreen;
				TrophyCollection.NewRelicWasTakenThisRound = true;
			}
			else
			{
				TrophyCollection.NewRelicWasTakenThisRound = false;
			}
			TimesThisLandBattleBeaten++;
		}
		else
		{
			TrophyCollection.NewRelicWasTakenThisRound = false;
			TimesThisLandBattleLost++;
			GaneOverHandler.PlayerLostSinglePlayerGame = true;
		}
	}

	public bool IsLandBattleAvailable()
	{
		bool result = false;
		if (Thisrelicstatus == RELICSTATUS.HELDBYPLAYER && BarricadeHealthRemaining <= 0)
		{
			bool WasServerTime = false;
			int num = 0;
			int dayOfYear = Game1.timemanager.GetDateTimeNow(out WasServerTime).DayOfYear;
			if (!WasServerTime)
			{
				dayOfYear = Game1.timemanager.GetLastServerTime(out var TimeHasBeenSet).DayOfYear;
				num = Game1.timemanager.GetLastServerTime(out TimeHasBeenSet).Year;
				if (!TimeHasBeenSet)
				{
					dayOfYear = Game1.timemanager.GetDateTimeNow(out WasServerTime).DayOfYear;
					num = Game1.timemanager.GetDateTimeNow(out WasServerTime).Year;
				}
			}
			else
			{
				num = Game1.timemanager.GetDateTimeNow(out WasServerTime).Year;
			}
			if (num > 1)
			{
				DateTime dateTime = new DateTime(TimeThisTownLastBeaten);
				int dayOfYear2 = dateTime.DayOfYear;
				int year = dateTime.Year;
				if (dayOfYear > dayOfYear2 || num > year)
				{
					result = true;
				}
			}
			if (ThisTownStatus == TOWNSTATUS.NeverTaken)
			{
				result = true;
			}
		}
		return result;
	}

	public void SaveThisRelic(Writer writer)
	{
		writer.WriteByte("d", (byte)Thisrelicstatus);
		if (Thisrelicstatus != RELICSTATUS.NOTHELD && Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			writer.WriteString("d", EnemyPlayerName);
			writer.WriteString("d", EnemyPlayerUID);
		}
		writer.WriteInt("d", NumberOfTimesThisRelicUsedAsAStartpoint);
		writer.WriteInt("d", NumberOfTimesThisPortRaided);
		writer.WriteLong("d", TimeOceanLastRaided);
		writer.WriteInt("d", BarricadeHealthRemaining);
	}

	public void LoadThisRelic(Reader reader, int VersionNumberForSave, int Wave, int ArrayIndex)
	{
		byte _out = 0;
		reader.ReadByte("d", ref _out);
		Thisrelicstatus = (RELICSTATUS)_out;
		if (Thisrelicstatus != RELICSTATUS.NOTHELD && Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			reader.ReadString("d", ref EnemyPlayerName);
			reader.ReadString("d", ref EnemyPlayerUID);
		}
		reader.ReadInt("d", ref NumberOfTimesThisRelicUsedAsAStartpoint);
		reader.ReadInt("d", ref NumberOfTimesThisPortRaided);
		reader.ReadLong("d", ref TimeOceanLastRaided);
		reader.ReadInt("d", ref BarricadeHealthRemaining);
		if (VersionNumberForSave < 25)
		{
			BarricadeHealthRemaining = BarricadeSmashData.GetDefaultBarricadeSmashCounter((TownName)ArrayIndex, Wave);
		}
	}

	public void SaveRelicV18(Writer writer, int townIndex, int Wave)
	{
		writer.WriteInt("d", (int)ThisTownStatus);
		if (ThisTownStatus == TOWNSTATUS.Held)
		{
			LiveStats.TotalLandShieldsHeld++;
		}
		if (ThisTownStatus != TOWNSTATUS.NeverTaken && townIndex + Wave * 25 < LiveStats.HighestLandBattleEverReached)
		{
			LiveStats.HighestLandBattleEverReached = townIndex + Wave * 25;
		}
		writer.WriteLong("d", TimeThisTownLastBeaten);
	}

	public void LoadRelicV18(Reader reader, int townIndex, int Wave)
	{
		int _out = 0;
		reader.ReadInt("d", ref _out);
		ThisTownStatus = (TOWNSTATUS)_out;
		if (ThisTownStatus == TOWNSTATUS.Held)
		{
			LiveStats.TotalLandShieldsHeld++;
		}
		if (ThisTownStatus == TOWNSTATUS.JustTaken_WaitingToShowInRewardsScreen)
		{
			ThisTownStatus = TOWNSTATUS.Held;
		}
		if (ThisTownStatus != TOWNSTATUS.NeverTaken && townIndex + Wave * 25 < LiveStats.HighestLandBattleEverReached)
		{
			LiveStats.HighestLandBattleEverReached = townIndex + Wave * 25;
		}
		reader.ReadLong("d", ref TimeThisTownLastBeaten);
	}

	public void SaveRelicV21(Writer writer)
	{
		writer.WriteInt("d", TimesThisLandBattleBeaten);
		writer.WriteInt("d", TimesThisLandBattleLost);
		writer.WriteInt("d", TimesPlayerDiedWhileAproachingThisPort);
	}

	public void LoadRelicV21(Reader reader)
	{
		reader.ReadInt("d", ref TimesThisLandBattleBeaten);
		reader.ReadInt("d", ref TimesThisLandBattleLost);
		reader.ReadInt("d", ref TimesPlayerDiedWhileAproachingThisPort);
	}
}
