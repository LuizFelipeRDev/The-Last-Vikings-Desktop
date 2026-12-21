using System.Collections.Generic;
using SEngine;
using SEngine.Objects;
using SpringAdvert;
using TinyNiceVikings.Annalytics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.PreBattleDisplay;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings;

internal class PlayerStats
{
	// Save v64 stored a single Loot Cave recharge flag.
	private const int LootCaveRechargeSaveVersion = 64;

	// Save v65 stores the Loot Cave spin bank instead.
	private const int LootCaveSpinBankSaveVersion = 65;

	public bool[] NEWTUTORIALS_Shown;

	public int TutorialProgress;

	public long TotalRaidsAttempted;

	public int TotalSeatsPurchased;

	public int TotalMissionsExitedWithoutFinishing;

	public int HighestWaveEverReached;

	public bool PlayerDidNotFinishLastMission;

	private int RawDistance_int_From_Float;

	private string CS;

	private int BestDistance_int_DisplayValue;

	public bool BestScoreHasBeenSubmittedToLEaderboard;

	public bool GetScoreFromServerAndOverwriteLocalOne;

	public int HackSilverSpent;

	public int HackSilverPurchased;

	public long GoldSpent;

	public int RopeSpent;

	public int NailsSpent;

	public int ClothSpent;

	public int WoodSpent;

	public CheatType CheatIndex;

	public float CashSpendUSD;

	public int MostBoatSeatsEverHeld;

	public int TotalHeroesUnlocked;

	public int TotalHerosKilledThroughCheating;

	public int TotalConsecutiveHeroesLost;

	public int PremiumGachas_SinceHeroes;

	public int RelicsLostToOdin;

	public int Consecutive_ProfitAndLoss_On_ODinTakingTrophies;

	public int ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy;

	public int RelicsLostToPVP;

	public int RelicsLostToLeaderboards;

	public int SinglePlayerGamesPlayed_IncludingLost;

	public int SinglePlayerGamesLost;

	public int TotalTimesHeroLevelledUp;

	public int TotalWeaponsMergedSuccessfully;

	public int TotalWeaponMergesFailed;

	public int TotalConsecutiveWeaponMergeFails;

	public int TotalUniqueWeaponsFound;

	public int BlackHandUses;

	public int TotalVideoViews;

	public int VideoViewsInVallhalla;

	public int MercyShownToOtherPlayers_AllPlayers;

	public int MercyShownToFriends;

	public int SmashesToToOtherPlayers_AllPlayers;

	public int SmashesToFriends;

	public int PVPNattlesAgainstFreinds;

	public int PVPBattlesTotal;

	public int TotalNemeseisSwitched;

	public int MaxFBFriends;

	public int TotalFriends;

	public int PixonaRewardsEarned;

	public int TDDCrossPromoViewed;

	public bool TDDCrossPromoClicked;

	public int PixCrossPromoWatched;

	public bool PixCrossPromoClicked;

	public int KongCrosPromoWatched;

	public int KongCrossPromosClicked;

	public bool RateOurGameClicked;

	public int PotionsConsumedLvl0;

	public int PotionsConsumedLvl1;

	public int PotionsConsumedLvl2;

	public int PotionsConsumedLvl3;

	public int VideoViewer_PremiumStacker;

	public int VideoViewer_HeroStacker;

	public int VideoViewer_WeaponStacker;

	// Spins the Loot Cave has banked. Raiding adds one charge per stamina point
	// spent and a cycle is six spins; the bank holds two cycles (12 spins).
	// Save v64 stored only a recharge flag; v65 replaced it with this bank.
	public int LootCaveChargedSpins = TunnelOfTimeDesktopRules.MaxChargedSpins;

	public int RaidsSinceWoodWasGiven;

	public int RaidsSinceClothWasGiven;

	public int RaidsSinceRopeWasGiven;

	public int RaidsSinceNailsWasGiven;

	public int GachaA_Resource_Opened;

	public int GachaB_GoldPotion_Opened;

	public int GachaC_GachaWeaponHero_Opened;

	public int MariaTreasureTaken;

	public int NumberOfTimesFishingVillageHarvested;

	public int ThingsGivenFromMerchent;

	public int pvp_remoteBattlesLost_localplayergotmessagesayingotherplayerwonagainstthem;

	public int pvp_remoteBattlesDefendedAgainst_thisplayerWon_remoteplayerLost;

	public int pvp_remotenemesisDefences;

	public bool PVPIsUnlocked;

	public bool EventsAreUnlocked;

	public int LandBattlesWon;

	public int LandBattlesLost;

	private int TotalNumberOfTimesAlchemistUsed;

	public bool IsUsingAutoFire;

	public NumberObfiscatorV1 speed;

	public int CheatCount;

	public int HeroSoulsSpent;

	public bool NewEventScoreHasBeenSubmitted;

	private List<EventScoreSet> eventscores;

	public bool PlayerHasUsedCloudSave;

	public bool PlayerHasUsedAutoFire;

	public PlayerStats()
	{
		PlayerHasUsedCloudSave = false;
		NewEventScoreHasBeenSubmitted = true;
		HighestWaveEverReached = 0;
		CheatIndex = CheatType.None;
		GetScoreFromServerAndOverwriteLocalOne = false;
		NEWTUTORIALS_Shown = new bool[24];
		speed = new NumberObfiscatorV1(Game1.Rnd);
		eventscores = new List<EventScoreSet>();
	}

	public void SetNewTutorialsShown(NEWTUTORIALS _type)
	{
		NEWTUTORIALS_Shown[(int)_type] = true;
	}

	public void JustFinishedLandBattle(bool PlayerLostGame, Player player, int Wave, int TownIndex)
	{
		if (PlayerLostGame)
		{
			LandBattlesLost++;
			Gpgs_Battle.LostALandBattle(player);
		}
		else
		{
			LandBattlesWon++;
			player.annalyicsSaveFlags.WonLandBattle(Wave, TownIndex, player);
		}
	}

	public int GetEventScoreFullScoreLocal(int EventID, Player player)
	{
		int result = -1;
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (eventscores[num].EventID == EventID)
			{
				result = eventscores[num].GetFullScore(player);
			}
		}
		return result;
	}

	public int GetEventScoreAtmicRemainingLocal(int EventID, Player player)
	{
		int result = -1;
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (eventscores[num].EventID == EventID)
			{
				result = eventscores[num].GetEvScoreToSendScore(player);
			}
		}
		return result;
	}

	public string GetEventCS_ForSubmittingToLeaderboard(ref int Score, ref int EventID, Player player)
	{
		string result = "";
		EventID = -1;
		bool flag = false;
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (!flag && !eventscores[num].HasCommited)
			{
				flag = true;
				Score = eventscores[num].GetEvScoreToSendScore(player);
				EventID = eventscores[num].EventID;
				result = eventscores[num].cs;
			}
		}
		return result;
	}

	public void RetireEventScoreSubmitted(int EventID, Player player)
	{
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (eventscores[num].EventID == EventID)
			{
				eventscores[num].RetireScore(player);
			}
		}
	}

	public void EventScoreSubmitted(int EventID, int Score, Player player)
	{
		bool flag = false;
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (!flag && !eventscores[num].HasCommited && eventscores[num].EventID == EventID)
			{
				flag = true;
				eventscores[num].CommitScoreAfterServerCallBack(Score, player);
			}
		}
		CheckEventScoreSubmission();
	}

	private void CheckEventScoreSubmission()
	{
		NewEventScoreHasBeenSubmitted = true;
		for (int num = eventscores.Count - 1; num > -1; num--)
		{
			if (!eventscores[num].HasCommited)
			{
				NewEventScoreHasBeenSubmitted = false;
			}
		}
	}

	public int GetEventScore_Sctret(int EventID, Player player)
	{
		int result = 0;
		for (int i = 0; i < eventscores.Count; i++)
		{
			if (eventscores[i].EventID == EventID)
			{
				result = eventscores[i].GetTotalScoreForEventSecretFunction(player);
			}
		}
		return result;
	}

	public void SetEventScore(int Score, bool ch, int EventID, Player player)
	{
		ScoreManager.NewScoreRecorded = true;
		bool flag = false;
		for (int i = 0; i < eventscores.Count; i++)
		{
			if (eventscores[i].EventID == EventID)
			{
				flag = true;
				string cS = player.leaderboardevents.GetCS(Score);
				eventscores[i].AddNewScore_CanBeFromZero(Score, cS, ch, player);
			}
		}
		if (!flag)
		{
			EventScoreSet eventScoreSet = new EventScoreSet(EventID);
			string cS2 = player.leaderboardevents.GetCS(Score);
			eventScoreSet.AddNewScore_CanBeFromZero(Score, cS2, ch, player);
			eventscores.Add(eventScoreSet);
		}
		NewEventScoreHasBeenSubmitted = false;
	}

	public bool IsNewTutorialShown(NEWTUTORIALS _type)
	{
		if (NEWTUTORIALS_Shown != null)
		{
			return NEWTUTORIALS_Shown[(int)_type];
		}
		return false;
	}

	public void VideoWasJustCompleted(ADVERTLOCATION location, AdvertResult result)
	{
		TotalVideoViews++;
		Gpgs_Adverts.FinishedWatchingAnAdvert(location);
		AnalyticsHelper.LogAdvertWatched(location, result);
	}

	public void BuyNewSeatIncreaseCount(int NumberToAdd)
	{
		TotalSeatsPurchased += NumberToAdd;
	}

	public void TryToUnlockPVP(int Stage, int Wave)
	{
		int num = 5;
		if (Stage >= num || Wave > 0)
		{
			PVPIsUnlocked = true;
		}
	}

	public void TryToUnlockPVP_ForOldPlayers(Trophy_AndWorldProgress trophy_andworldprogress)
	{
		int num = 4;
		if (trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: false, out var _) > num)
		{
			PVPIsUnlocked = true;
		}
		else if (HighestWaveEverReached > 0)
		{
			PVPIsUnlocked = true;
		}
	}

	public int GetMinutesSinceLastSinglePlayerGame()
	{
		return 0;
	}

	public int GetMinutesSinceLastPVPGame()
	{
		return 0;
	}

	public int GetMinutesSinceLastEventBattle()
	{
		return 0;
	}

	public int GetRawDistance_PreCalc_nondisplay()
	{
		return RawDistance_int_From_Float;
	}

	public int GetBestDistance_DisplayInt()
	{
		return BestDistance_int_DisplayValue;
	}

	public void SetRawDistanceDONOTCALL(int NewValue)
	{
	}

	public void SetScoreAfterEventRun(Player player)
	{
		bool ch = false;
		if (player.livestats.EvCht)
		{
			ch = true;
		}
		if (player.livestats.CurrentEventScore != (int)(player.livestats.UnmodifiedDistanceForRun * 0.01f))
		{
			ch = true;
		}
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			SetEventScore(player.livestats.CurrentEventScore, ch, CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID, player);
		}
	}

	public void SetBestRunFromDL(int NewScore, Player player)
	{
		RawDistance_int_From_Float = NewScore;
		BestDistance_int_DisplayValue = (int)((float)RawDistance_int_From_Float * 0.01f);
		CS = player.leaderboardevents.GetCS(RawDistance_int_From_Float);
	}

	public void SetBestDistance_flotPreClalc(bool SetRawAlso, int NewValue, bool DoCS, Player player)
	{
		RawDistance_int_From_Float = NewValue;
		BestDistance_int_DisplayValue = (int)((float)RawDistance_int_From_Float * 0.01f);
		CS = player.leaderboardevents.GetCS(BestDistance_int_DisplayValue);
	}

	public bool CheckDistanceStatParrity()
	{
		if (BestDistance_int_DisplayValue == (int)((float)RawDistance_int_From_Float * 0.01f))
		{
			return true;
		}
		return false;
	}

	public string GetCS()
	{
		return CS;
	}

	public LootType GetOverrideForNormalGachaDrop()
	{
		LootType lootType = LootType.None;
		int num = 0;
		int num2 = 5;
		if (RaidsSinceRopeWasGiven > num2)
		{
			num++;
		}
		if (RaidsSinceNailsWasGiven > num2)
		{
			num++;
		}
		if (RaidsSinceClothWasGiven > num2)
		{
			num++;
		}
		if (RaidsSinceWoodWasGiven > num2)
		{
			num++;
		}
		if (num > 0)
		{
			int num3 = Game1.Rnd.Next(0, num);
			if (RaidsSinceRopeWasGiven > num2)
			{
				num3--;
				if (num3 < 0 && lootType == LootType.None)
				{
					lootType = LootType.Rope;
				}
			}
			if (RaidsSinceNailsWasGiven > num2)
			{
				num3--;
				if (num3 < 0 && lootType == LootType.None)
				{
					lootType = LootType.Nails;
				}
			}
			if (RaidsSinceClothWasGiven > num2)
			{
				num3--;
				if (num3 < 0 && lootType == LootType.None)
				{
					lootType = LootType.Cloth;
				}
			}
			if (RaidsSinceWoodWasGiven > num2)
			{
				num3--;
				if (num3 < 0 && lootType == LootType.None)
				{
					lootType = LootType.Wood;
				}
			}
		}
		return lootType;
	}

	public void PlayerGotGachaFromRaid(LootType loottype)
	{
		if (loottype != LootType.Rope)
		{
			RaidsSinceRopeWasGiven++;
		}
		if (loottype != LootType.Nails)
		{
			RaidsSinceNailsWasGiven++;
		}
		if (loottype != LootType.Cloth)
		{
			RaidsSinceClothWasGiven++;
		}
		if (loottype != LootType.Wood)
		{
			RaidsSinceWoodWasGiven++;
		}
		switch (loottype)
		{
		case LootType.Rope:
			RaidsSinceRopeWasGiven = 0;
			break;
		case LootType.Nails:
			RaidsSinceNailsWasGiven = 0;
			break;
		case LootType.Cloth:
			RaidsSinceClothWasGiven = 0;
			break;
		case LootType.Wood:
			RaidsSinceWoodWasGiven = 0;
			break;
		}
	}

	public void OpenPremiumGacha(int Index)
	{
		switch (Index)
		{
		case 0:
			GachaA_Resource_Opened++;
			break;
		case 1:
			GachaB_GoldPotion_Opened++;
			break;
		case 2:
			GachaC_GachaWeaponHero_Opened++;
			break;
		}
	}

	public void SavePlayerStats(Writer writer)
	{
		writer.WriteLong("c", TotalRaidsAttempted);
		writer.WriteInt("c", TutorialProgress);
		writer.WriteInt("c", TotalSeatsPurchased);
		writer.WriteInt("c", TotalMissionsExitedWithoutFinishing);
		writer.WriteInt("c", TotalHerosKilledThroughCheating);
		writer.WriteBool("c", PlayerDidNotFinishLastMission);
		writer.WriteString("c", CS);
		writer.WriteInt("c", BestDistance_int_DisplayValue);
		writer.WriteInt("c", RawDistance_int_From_Float);
		writer.WriteBool("c", BestScoreHasBeenSubmittedToLEaderboard);
		writer.WriteInt("c", HackSilverSpent);
		writer.WriteInt("c", HackSilverPurchased);
		writer.WriteLong("c", GoldSpent);
		writer.WriteInt("c", RopeSpent);
		writer.WriteInt("c", WoodSpent);
		writer.WriteInt("c", NailsSpent);
		writer.WriteInt("c", ClothSpent);
		writer.WriteInt("c", (int)CheatIndex);
		writer.WriteFloat("c", CashSpendUSD);
		writer.WriteInt("c", MostBoatSeatsEverHeld);
		writer.WriteInt("c", TotalHeroesUnlocked);
		writer.WriteInt("c", TotalTimesHeroLevelledUp);
		writer.WriteInt("c", RelicsLostToOdin);
		writer.WriteInt("c", RelicsLostToLeaderboards);
		writer.WriteInt("c", RelicsLostToPVP);
		writer.WriteInt("c", SinglePlayerGamesPlayed_IncludingLost);
		writer.WriteInt("c", SinglePlayerGamesLost);
		writer.WriteInt("c", TotalWeaponsMergedSuccessfully);
		writer.WriteInt("c", TotalWeaponMergesFailed);
		writer.WriteInt("c", BlackHandUses);
		writer.WriteInt("c", TotalVideoViews);
		writer.WriteInt("c", VideoViewsInVallhalla);
		writer.WriteInt("c", MercyShownToOtherPlayers_AllPlayers);
		writer.WriteInt("c", MercyShownToFriends);
		writer.WriteInt("c", SmashesToToOtherPlayers_AllPlayers);
		writer.WriteInt("c", SmashesToFriends);
		writer.WriteInt("c", PVPNattlesAgainstFreinds);
		writer.WriteInt("c", PVPBattlesTotal);
		writer.WriteInt("c", TotalNemeseisSwitched);
		writer.WriteInt("c", MaxFBFriends);
		writer.WriteInt("c", TotalFriends);
		writer.WriteInt("c", PixonaRewardsEarned);
		writer.WriteInt("c", TDDCrossPromoViewed);
		writer.WriteBool("c", TDDCrossPromoClicked);
		writer.WriteInt("c", PixCrossPromoWatched);
		writer.WriteBool("c", PixCrossPromoClicked);
		writer.WriteInt("c", KongCrosPromoWatched);
		writer.WriteInt("c", KongCrossPromosClicked);
		writer.WriteBool("c", RateOurGameClicked);
		writer.WriteInt("c", PotionsConsumedLvl0);
		writer.WriteInt("c", PotionsConsumedLvl1);
		writer.WriteInt("c", PotionsConsumedLvl2);
		writer.WriteInt("c", PotionsConsumedLvl3);
		writer.WriteInt("c", VideoViewer_PremiumStacker);
		writer.WriteInt("c", VideoViewer_HeroStacker);
		writer.WriteInt("c", VideoViewer_WeaponStacker);
		writer.WriteInt("c", Consecutive_ProfitAndLoss_On_ODinTakingTrophies);
		writer.WriteInt("c", TotalConsecutiveWeaponMergeFails);
		writer.WriteInt("c", PremiumGachas_SinceHeroes);
		writer.WriteInt("c", RaidsSinceRopeWasGiven);
		writer.WriteInt("c", RaidsSinceNailsWasGiven);
		writer.WriteInt("c", RaidsSinceClothWasGiven);
		writer.WriteInt("c", RaidsSinceWoodWasGiven);
		writer.WriteInt("c", ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy);
		writer.WriteInt("c", GachaA_Resource_Opened);
		writer.WriteInt("c", GachaB_GoldPotion_Opened);
		writer.WriteInt("c", GachaC_GachaWeaponHero_Opened);
		writer.WriteInt("c", ThingsGivenFromMerchent);
		writer.WriteInt("c", MariaTreasureTaken);
		writer.WriteInt("c", NumberOfTimesFishingVillageHarvested);
		writer.WriteInt("c", HighestWaveEverReached);
		SaveV4(writer);
		// v65: Loot Cave spin bank. Appended after SaveV4 so older saves simply
		// leave the int queue untouched.
		writer.WriteInt("c", LootCaveChargedSpins);
	}

	public void SaveV4(Writer writer)
	{
		writer.WriteInt("c", TotalUniqueWeaponsFound);
	}

	public void SaveV11(Writer writer)
	{
		writer.WriteInt("c", pvp_remoteBattlesDefendedAgainst_thisplayerWon_remoteplayerLost);
		writer.WriteInt("c", pvp_remoteBattlesLost_localplayergotmessagesayingotherplayerwonagainstthem);
		writer.WriteInt("c", pvp_remotenemesisDefences);
	}

	public void LoadPlayerStats(Reader reader, int VersionNumber_ForLoad)
	{
		reader.ReadLong("c", ref TotalRaidsAttempted);
		reader.ReadInt("c", ref TutorialProgress);
		reader.ReadInt("c", ref TotalSeatsPurchased);
		reader.ReadInt("c", ref TotalMissionsExitedWithoutFinishing);
		reader.ReadInt("c", ref TotalHerosKilledThroughCheating);
		reader.ReadBool("c", ref PlayerDidNotFinishLastMission);
		reader.ReadString("c", ref CS);
		reader.ReadInt("c", ref BestDistance_int_DisplayValue);
		reader.ReadInt("c", ref RawDistance_int_From_Float);
		reader.ReadBool("c", ref BestScoreHasBeenSubmittedToLEaderboard);
		reader.ReadInt("c", ref HackSilverSpent);
		reader.ReadInt("c", ref HackSilverPurchased);
		reader.ReadLong("c", ref GoldSpent);
		reader.ReadInt("c", ref RopeSpent);
		reader.ReadInt("c", ref WoodSpent);
		reader.ReadInt("c", ref NailsSpent);
		reader.ReadInt("c", ref ClothSpent);
		int _out = 0;
		reader.ReadInt("c", ref _out);
		CheatIndex = (CheatType)_out;
		reader.ReadFloat("c", ref CashSpendUSD);
		reader.ReadInt("c", ref MostBoatSeatsEverHeld);
		reader.ReadInt("c", ref TotalHeroesUnlocked);
		reader.ReadInt("c", ref TotalTimesHeroLevelledUp);
		reader.ReadInt("c", ref RelicsLostToOdin);
		reader.ReadInt("c", ref RelicsLostToLeaderboards);
		reader.ReadInt("c", ref RelicsLostToPVP);
		reader.ReadInt("c", ref SinglePlayerGamesPlayed_IncludingLost);
		reader.ReadInt("c", ref SinglePlayerGamesLost);
		reader.ReadInt("c", ref TotalWeaponsMergedSuccessfully);
		reader.ReadInt("c", ref TotalWeaponMergesFailed);
		reader.ReadInt("c", ref BlackHandUses);
		reader.ReadInt("c", ref TotalVideoViews);
		reader.ReadInt("c", ref VideoViewsInVallhalla);
		reader.ReadInt("c", ref MercyShownToOtherPlayers_AllPlayers);
		reader.ReadInt("c", ref MercyShownToFriends);
		reader.ReadInt("c", ref SmashesToToOtherPlayers_AllPlayers);
		reader.ReadInt("c", ref SmashesToFriends);
		reader.ReadInt("c", ref PVPNattlesAgainstFreinds);
		reader.ReadInt("c", ref PVPBattlesTotal);
		reader.ReadInt("c", ref TotalNemeseisSwitched);
		reader.ReadInt("c", ref MaxFBFriends);
		reader.ReadInt("c", ref TotalFriends);
		reader.ReadInt("c", ref PixonaRewardsEarned);
		reader.ReadInt("c", ref TDDCrossPromoViewed);
		reader.ReadBool("c", ref TDDCrossPromoClicked);
		reader.ReadInt("c", ref PixCrossPromoWatched);
		reader.ReadBool("c", ref PixCrossPromoClicked);
		reader.ReadInt("c", ref KongCrosPromoWatched);
		reader.ReadInt("c", ref KongCrossPromosClicked);
		reader.ReadBool("c", ref RateOurGameClicked);
		// v64 added a single Loot Cave recharge flag; v65 replaced it with a spin
		// bank, so v64 saves read the flag only to keep the queues aligned.
		if (VersionNumber_ForLoad == LootCaveRechargeSaveVersion)
		{
			bool caveNeedsAdventure = false;
			reader.ReadBool("c", ref caveNeedsAdventure);
			LootCaveChargedSpins = (caveNeedsAdventure ? 0 : TunnelOfTimeDesktopRules.MaxChargedSpins);
		}
		reader.ReadInt("c", ref PotionsConsumedLvl0);
		reader.ReadInt("c", ref PotionsConsumedLvl1);
		reader.ReadInt("c", ref PotionsConsumedLvl2);
		reader.ReadInt("c", ref PotionsConsumedLvl3);
		reader.ReadInt("c", ref VideoViewer_PremiumStacker);
		reader.ReadInt("c", ref VideoViewer_HeroStacker);
		reader.ReadInt("c", ref VideoViewer_WeaponStacker);
		reader.ReadInt("c", ref Consecutive_ProfitAndLoss_On_ODinTakingTrophies);
		reader.ReadInt("c", ref TotalConsecutiveWeaponMergeFails);
		reader.ReadInt("c", ref PremiumGachas_SinceHeroes);
		reader.ReadInt("c", ref RaidsSinceRopeWasGiven);
		reader.ReadInt("c", ref RaidsSinceNailsWasGiven);
		reader.ReadInt("c", ref RaidsSinceClothWasGiven);
		reader.ReadInt("c", ref RaidsSinceWoodWasGiven);
		reader.ReadInt("c", ref ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy);
		reader.ReadInt("c", ref GachaA_Resource_Opened);
		reader.ReadInt("c", ref GachaB_GoldPotion_Opened);
		reader.ReadInt("c", ref GachaC_GachaWeaponHero_Opened);
		reader.ReadInt("c", ref ThingsGivenFromMerchent);
		reader.ReadInt("c", ref MariaTreasureTaken);
		reader.ReadInt("c", ref NumberOfTimesFishingVillageHarvested);
		reader.ReadInt("c", ref HighestWaveEverReached);
	}

	public void LoadV4(Reader reader)
	{
		reader.ReadInt("c", ref TotalUniqueWeaponsFound);
	}

	public void LoadV65LootCaveSpinBank(Reader reader, int VersionNumber_ForLoad)
	{
		if (VersionNumber_ForLoad >= LootCaveSpinBankSaveVersion)
		{
			reader.ReadInt("c", ref LootCaveChargedSpins);
		}
	}

	public void LoadV11(Reader reader)
	{
		reader.ReadInt("c", ref pvp_remoteBattlesDefendedAgainst_thisplayerWon_remoteplayerLost);
		reader.ReadInt("c", ref pvp_remoteBattlesLost_localplayergotmessagesayingotherplayerwonagainstthem);
		reader.ReadInt("c", ref pvp_remotenemesisDefences);
	}

	public void LoadV13(Reader reader)
	{
		reader.ReadBool("c", ref PVPIsUnlocked);
	}

	public void SaveV13(Writer writer)
	{
		writer.WriteBool("c", PVPIsUnlocked);
	}

	public void SaveV19(Writer writer)
	{
		writer.WriteInt("c", NEWTUTORIALS_Shown.Length);
		for (int i = 0; i < NEWTUTORIALS_Shown.Length; i++)
		{
			writer.WriteBool("c", NEWTUTORIALS_Shown[i]);
		}
	}

	public void LoadV19(Reader reader)
	{
		NEWTUTORIALS_Shown = new bool[24];
		int _out = 0;
		reader.ReadInt("c", ref _out);
		for (int i = 0; i < _out; i++)
		{
			reader.ReadBool("c", ref NEWTUTORIALS_Shown[i]);
		}
	}

	public void SaveV21(Writer writer)
	{
		writer.WriteInt("c", LandBattlesLost);
		writer.WriteInt("c", LandBattlesWon);
	}

	public void LoadV21(Reader reader)
	{
		reader.ReadInt("c", ref LandBattlesLost);
		reader.ReadInt("c", ref LandBattlesWon);
	}

	public void SaveV25(Writer writer)
	{
		writer.WriteInt("c", TotalNumberOfTimesAlchemistUsed);
		writer.WriteBool("c", IsUsingAutoFire);
	}

	public void LoadV25(Reader reader)
	{
		reader.ReadInt("c", ref TotalNumberOfTimesAlchemistUsed);
		reader.ReadBool("c", ref IsUsingAutoFire);
	}

	public void LoadV29(Reader reader)
	{
		speed.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		reader.ReadInt("c", ref CheatCount);
	}

	public void SaveV29(Writer writer)
	{
		speed.SaveObfiscator(writer);
		writer.WriteInt("c", CheatCount);
	}

	public void LoadV34(Reader reader)
	{
		reader.ReadInt("c", ref HeroSoulsSpent);
		int _out = 0;
		reader.ReadInt("c", ref _out);
		eventscores = new List<EventScoreSet>();
		for (int i = 0; i < _out; i++)
		{
			EventScoreSet eventScoreSet = new EventScoreSet();
			eventScoreSet.LoadThisEventScoreSet(reader);
			eventscores.Add(eventScoreSet);
		}
	}

	public void SaveV34(Writer writer)
	{
		writer.WriteInt("c", HeroSoulsSpent);
		writer.WriteInt("c", eventscores.Count);
		for (int i = 0; i < eventscores.Count; i++)
		{
			eventscores[i].SaveEventScoreSet(writer);
		}
	}

	public void LoadV35(Reader reader)
	{
		reader.ReadBool("c", ref PlayerHasUsedCloudSave);
	}

	public void SaveV35(Writer writer)
	{
		writer.WriteBool("c", PlayerHasUsedCloudSave);
	}

	public void LoadV43(Reader reader)
	{
		reader.ReadBool("c", ref PlayerHasUsedAutoFire);
	}

	public void SaveV43(Writer writer)
	{
		writer.WriteBool("c", PlayerHasUsedAutoFire);
	}
}
