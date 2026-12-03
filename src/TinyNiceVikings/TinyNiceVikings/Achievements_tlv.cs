using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class Achievements_tlv
{
	public static bool HasEverSignedInToGameCentre_IOS;

	public static bool HasEverSignedInToGPGS_Android;

	public string[] AchievementIDs;

	public AchievementPair[] achievemnts_Statuses;

	public bool HasNewAchievementsToUpload;

	public Achievements_tlv()
	{
		achievemnts_Statuses = new AchievementPair[29];
		for (int i = 0; i < achievemnts_Statuses.Length; i++)
		{
			achievemnts_Statuses[i] = new AchievementPair();
		}
	}

	public void StripAchievements()
	{
		for (int i = 0; i < achievemnts_Statuses.Length; i++)
		{
			achievemnts_Statuses[i].HasBeenEarned = false;
			achievemnts_Statuses[i].HasBeenSetToServer_Google = false;
		}
	}

	public void UpdateAchievements_tlv()
	{
		if (HasNewAchievementsToUpload)
		{
			ConstructAchievements();
		}
	}

	public void ConstructAchievements()
	{
		if (AchievementIDs == null)
		{
			AchievementIDs = new string[29];
			AchievementIDs[0] = "CgkI6q2495EREAIQAg";
			AchievementIDs[1] = "CgkI6q2495EREAIQAw";
			AchievementIDs[2] = "CgkI6q2495EREAIQBA";
			AchievementIDs[3] = "CgkI6q2495EREAIQBQ";
			AchievementIDs[4] = "CgkI6q2495EREAIQBg";
			AchievementIDs[5] = "CgkI6q2495EREAIQBw";
			AchievementIDs[6] = "CgkI6q2495EREAIQCA";
			AchievementIDs[7] = "CgkI6q2495EREAIQCQ";
			AchievementIDs[8] = "CgkI6q2495EREAIQCg";
			AchievementIDs[9] = "CgkI6q2495EREAIQCw";
			AchievementIDs[10] = "CgkI6q2495EREAIQDA";
			AchievementIDs[11] = "CgkI6q2495EREAIQDQ";
			AchievementIDs[12] = "CgkI6q2495EREAIQDg";
			AchievementIDs[13] = "CgkI6q2495EREAIQDw";
			AchievementIDs[14] = "CgkI6q2495EREAIQCw";
			AchievementIDs[15] = "CgkI6q2495EREAIQEQ";
			AchievementIDs[16] = "CgkI6q2495EREAIQEg";
			AchievementIDs[17] = "CgkI6q2495EREAIQEw";
			AchievementIDs[18] = "CgkI6q2495EREAIQFA";
			AchievementIDs[19] = "CgkI6q2495EREAIQFQ";
			AchievementIDs[20] = "CgkI6q2495EREAIQFg";
			AchievementIDs[21] = "CgkI6q2495EREAIQFw";
			AchievementIDs[22] = "CgkI6q2495EREAIQGA";
			AchievementIDs[23] = "CgkI6q2495EREAIQGQ";
			AchievementIDs[24] = "CgkI6q2495EREAIQGg";
			AchievementIDs[25] = "CgkI6q2495EREAIQGw";
			AchievementIDs[26] = "CgkI6q2495EREAIQHA";
			AchievementIDs[27] = "CgkI6q2495EREAIQHQ";
			AchievementIDs[28] = "CgkI6q2495EREAIQHg";
		}
	}

	public void ScrubAllAchievements(Player player)
	{
		int boatIndexJustBuilt = 1;
		for (int i = 0; i < player.boatdatamanager.playerboatdata.Length; i++)
		{
			if (player.boatdatamanager.playerboatdata[i].SeatsBuilt > 0)
			{
				boatIndexJustBuilt = i;
			}
		}
		PlayerBuiltBoat(boatIndexJustBuilt);
		HasMetTreasureTracker(player.stats.MariaTreasureTaken);
		CheckIn(player.checkInSystem.TotalUniqueDaysCheckedIn);
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses[4].Thisrelicstatus != RELICSTATUS.NOTHELD)
		{
			BeatenStage(4, 0);
		}
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses[14].Thisrelicstatus != RELICSTATUS.NOTHELD)
		{
			BeatenStage(14, 0);
		}
		BuildStatusPiece(player.stats.HighestWaveEverReached);
		UnlockedHero(player.stats.TotalHeroesUnlocked);
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < player.herostatusinfo.herostatuses.Length; j++)
		{
			if (player.herostatusinfo.herostatuses[j].GetAsscensionLevel() > 0)
			{
				num++;
				if (num2 < player.herostatusinfo.herostatuses[j].GetAsscensionLevel())
				{
					num2 = player.herostatusinfo.herostatuses[j].GetAsscensionLevel();
				}
			}
		}
		HasAsscendedUpAHero(num2);
		HasFoundAWeapon(player.stats.TotalUniqueWeaponsFound);
		int num3 = 0;
		for (int k = 0; k < player.inventory.weaponsInventory.WeaponInventoryStatus.Length; k++)
		{
			if (num3 < player.inventory.weaponsInventory.WeaponInventoryStatus[k].CurrentUpgradeLevel)
			{
				num3 = player.inventory.weaponsInventory.WeaponInventoryStatus[k].CurrentUpgradeLevel;
			}
		}
		hasForgedAweapon(player.stats.TotalWeaponsMergedSuccessfully, num3);
		HasDoneRelicResults(player.stats.SmashesToFriends, player.stats.MercyShownToFriends);
	}

	public void PlayerBuiltBoat(int BoatIndexJustBuilt)
	{
		if (BoatIndexJustBuilt >= 1)
		{
			achievemnts_Statuses[0].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (BoatIndexJustBuilt >= 2)
		{
			achievemnts_Statuses[1].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (BoatIndexJustBuilt >= 4)
		{
			achievemnts_Statuses[2].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (BoatIndexJustBuilt >= 9)
		{
			achievemnts_Statuses[3].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void HasMetTreasureTracker(int NumberOfTimesMet)
	{
		if (NumberOfTimesMet > 0)
		{
			achievemnts_Statuses[4].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (NumberOfTimesMet > 49)
		{
			achievemnts_Statuses[5].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void CheckIn(int DaysCheckedIn)
	{
		if (DaysCheckedIn >= 10)
		{
			achievemnts_Statuses[6].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (DaysCheckedIn >= 25)
		{
			achievemnts_Statuses[7].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (DaysCheckedIn >= 50)
		{
			achievemnts_Statuses[8].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (DaysCheckedIn >= 100)
		{
			achievemnts_Statuses[9].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void BeatenStage(int SategaNumber, int Wave)
	{
		if (SategaNumber == 4 && Wave == 0)
		{
			achievemnts_Statuses[10].SetComplete(ref HasNewAchievementsToUpload);
		}
		else if (SategaNumber == 14 && Wave == 0)
		{
			achievemnts_Statuses[11].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void BuildStatusPiece(int WavesComplete)
	{
		if (WavesComplete >= 1)
		{
			achievemnts_Statuses[12].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (WavesComplete >= 2)
		{
			achievemnts_Statuses[13].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (WavesComplete >= 14)
		{
			achievemnts_Statuses[14].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void UnlockedHero(int NumberOfHeros)
	{
		if (NumberOfHeros >= 9)
		{
			achievemnts_Statuses[15].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (NumberOfHeros >= 39)
		{
			achievemnts_Statuses[16].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void HasAsscendedUpAHero(int AscensionLevel)
	{
		if (AscensionLevel > 0)
		{
			achievemnts_Statuses[17].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (AscensionLevel >= HeroData.MaximumHeroLevel_StartsAtZero)
		{
			achievemnts_Statuses[18].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void HasFoundAWeapon(int TotalNumberOfUniqueWeaponsFound)
	{
		if (TotalNumberOfUniqueWeaponsFound >= 10)
		{
			achievemnts_Statuses[19].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (TotalNumberOfUniqueWeaponsFound >= 50)
		{
			achievemnts_Statuses[20].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void hasForgedAweapon(int TotalSuccesfulForges, int ThisForgeLevel)
	{
		if (TotalSuccesfulForges > 0)
		{
			achievemnts_Statuses[21].SetComplete(ref HasNewAchievementsToUpload);
		}
		if ((float)ThisForgeLevel == WeaponData.MaxNumberOfLevelsForWeaponUpgrades)
		{
			achievemnts_Statuses[22].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (TotalSuccesfulForges >= 10)
		{
			achievemnts_Statuses[23].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (TotalSuccesfulForges >= 100)
		{
			achievemnts_Statuses[24].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (TotalSuccesfulForges >= 1000)
		{
			achievemnts_Statuses[25].SetComplete(ref HasNewAchievementsToUpload);
		}
	}

	public void HasDoneRelicResults(int TotalSmashes, int TotalMercy)
	{
		if (TotalMercy > 0)
		{
			achievemnts_Statuses[28].SetComplete(ref HasNewAchievementsToUpload);
		}
		if (TotalSmashes > 0)
		{
			achievemnts_Statuses[26].SetComplete(ref HasNewAchievementsToUpload);
			if (TotalSmashes >= 10)
			{
				achievemnts_Statuses[27].SetComplete(ref HasNewAchievementsToUpload);
			}
		}
	}

	public void SaveAchievements(Writer writer)
	{
		HasNewAchievementsToUpload = false;
		writer.Write("a", achievemnts_Statuses.Length);
		for (int i = 0; i < achievemnts_Statuses.Length; i++)
		{
			achievemnts_Statuses[i].SaveThisStatus(writer);
			if (!achievemnts_Statuses[i].HasBeenEarned)
			{
				continue;
			}
			if (Flags.PlatformIsIOS)
			{
				if (!achievemnts_Statuses[i].HasBeenSetToServer_Apple)
				{
					HasNewAchievementsToUpload = true;
				}
			}
			else if (!achievemnts_Statuses[i].HasBeenSetToServer_Google)
			{
				HasNewAchievementsToUpload = true;
			}
		}
	}

	public void LoadAchievements(Reader reader)
	{
		HasNewAchievementsToUpload = false;
		int _out = 0;
		reader.ReadInt("a", ref _out);
		for (int i = 0; i < _out; i++)
		{
			achievemnts_Statuses[i].LoadSaveThisStatus(reader, ref HasNewAchievementsToUpload);
		}
	}

	public void SaveV17(Writer writer)
	{
		writer.WriteBool("a", HasEverSignedInToGameCentre_IOS);
		writer.WriteBool("a", HasEverSignedInToGPGS_Android);
	}

	public void LoadV17(Reader reader)
	{
		reader.ReadBool("a", ref HasEverSignedInToGameCentre_IOS);
		reader.ReadBool("a", ref HasEverSignedInToGPGS_Android);
	}
}
