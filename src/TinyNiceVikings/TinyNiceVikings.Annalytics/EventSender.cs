using System.Collections.Generic;
using System.Linq;
using Spring.Comms;
using TinyNiceVikings.Annalytics.MetricsPairsPC;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Annalytics;

internal class EventSender
{
	private Player player;

	private int Day = 0;

	private string ID;

	private bool m_UseDay = false;

	private bool HasThisID;

	public EventSender(Player _player)
	{
		player = _player;
		ID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
	}

	public void SendGoogleEvent(string category, string action, MetricsPair pair)
	{
	}

	public void SendGooglePurchase(string ID, string ItemName, string LocationOfPurchase, int Revenue, string PromotionID = "", string PromotionName = "", string Brand = "", string Variant = "", int price = 0, string Coupon = "", int Quantity = 0, int Tax = 0, int Shipping = 0)
	{
	}

	public void SendFlurryEvent(string EventName, IDictionary<string, string> EventParams = null, bool TimedEvent = false)
	{
	}

	public void ToggleUseDay(bool UseDay)
	{
		m_UseDay = UseDay;
	}

	public void SendSeaBattleDataFlurry(Player playerinstance)
	{
	}

	public void SendLandBattleDataFlurry(Player playerinstance)
	{
	}

	public void BoatDataFlurry(Player playerinstance)
	{
	}

	public void SiegeTowerDataFlurry(Player playerinstance)
	{
	}

	public void PlayerDataFlurry(Player playerinstance)
	{
	}

	public void WeaponDataFlurry(Player playerinstance)
	{
	}

	public void ResourceDataFlurry(Player playerinstance)
	{
	}

	public void PremiumDataFlurry(Player playerinstance)
	{
	}

	public void RelicDataFlurry(Player playerinstance)
	{
	}

	public void PVPDataFlurry(Player playerinstance)
	{
	}

	public void PremiumGainedEventFlurry(Player playerinstance, string Location, int amount)
	{
	}

	public void PremiumSpendEventFlurry(Player playerinstance, string LocOfPurchaseID, float amount, int PackageID, int ItemID)
	{
	}

	public void PotionData(Player playerinstance)
	{
	}

	public void SendMajorBattleCompletedGoogle(Player playerinstance, int levelid)
	{
		MetricsPair pair = new MetricsPair("lvl_ep", levelid);
		SendGoogleEvent("Balance Data - Battles", "Major Level Complete", pair);
		pair = new MetricsPair("wave", player.stats.HighestWaveEverReached);
		SendGoogleEvent("Balance Data - Battles", "Major Level Complete", pair);
		pair = new MetricsPair("psp", playerinstance.trophy_andworldprogress.GetMostPopularStartingCheckPoint());
		SendGoogleEvent("Balance Data - Battles", "Major Level Complete", pair);
	}

	public void SendLandBattleLostGoogle(Player playerinstance)
	{
		PlayerBoatData mostRecentlySelectedBoatData = playerinstance.boatdatamanager.GetMostRecentlySelectedBoatData();
		MetricsPair pair = new MetricsPair("wave", player.stats.HighestWaveEverReached);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		for (int i = 0; i < playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
		{
			for (int j = 0; j < playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Count(); j++)
			{
				pair = new MetricsPair("tlotlb", playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].TimesThisLandBattleLost);
				SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land: " + i + ":" + j, pair);
				pair = new MetricsPair("twotlb", playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].TimesThisLandBattleBeaten);
				SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land: " + i + ":" + j, pair);
			}
		}
		pair = new MetricsPair("tlsh", LiveStats.TotalLandShieldsHeld);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hlber", LiveStats.HighestLandBattleEverReached);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("lbw", playerinstance.stats.LandBattlesWon);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("lbl", playerinstance.stats.LandBattlesLost);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("asubpur", playerinstance.siegetowerstatus.AttackStratgists_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hqsubpur", playerinstance.siegetowerstatus.HeroQuarters_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("trsubpur", playerinstance.siegetowerstatus.TrainingRoom_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("tcsubpur", playerinstance.siegetowerstatus.TroopCapacity_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hero_cur", playerinstance.herostatusinfo.PrimarySelectedHeroID);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hero_lvl", playerinstance.herostatusinfo.herostatuses[playerinstance.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel());
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hero_lucnt", playerinstance.stats.TotalTimesHeroLevelledUp);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		pair = new MetricsPair("hero_cnt", playerinstance.stats.TotalHeroesUnlocked);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap1", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
			pair = new MetricsPair("weap1lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X != -1)
		{
			pair = new MetricsPair("weap2", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
			pair = new MetricsPair("weap2lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X != -1)
		{
			pair = new MetricsPair("weap3", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
			pair = new MetricsPair("weap3lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X != -1)
		{
			pair = new MetricsPair("weap4", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
			pair = new MetricsPair("weap4lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Land", pair);
		}
	}

	public void SendSeaBattleLostGoogle(Player playerinstance)
	{
		PlayerBoatData mostRecentlySelectedBoatData = playerinstance.boatdatamanager.GetMostRecentlySelectedBoatData();
		MetricsPair pair = new MetricsPair("wave", player.stats.HighestWaveEverReached);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		for (int i = 0; i < playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
		{
			for (int j = 0; j < playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Count(); j++)
			{
				pair = new MetricsPair("tlotsb", playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].TimesPlayerDiedWhileAproachingThisPort);
				SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water: " + i + ":" + j, pair);
				pair = new MetricsPair("tttsw", playerinstance.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].NumberOfTimesThisPortRaided);
				SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water: " + i + ":" + j, pair);
			}
		}
		pair = new MetricsPair("sbw", playerinstance.stats.TotalRaidsAttempted - playerinstance.stats.SinglePlayerGamesLost);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("sbl", playerinstance.stats.SinglePlayerGamesLost);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("boat", (int)mostRecentlySelectedBoatData.ThisBoatType);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("seats", mostRecentlySelectedBoatData.SeatsBuilt);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("hero_cur", playerinstance.herostatusinfo.PrimarySelectedHeroID);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("hero_lvl", playerinstance.herostatusinfo.herostatuses[playerinstance.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel());
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("hero_lucnt", playerinstance.stats.TotalTimesHeroLevelledUp);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		pair = new MetricsPair("hero_cnt", playerinstance.stats.TotalHeroesUnlocked);
		SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap1", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
			pair = new MetricsPair("weap1lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X != -1)
		{
			pair = new MetricsPair("weap2", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
			pair = new MetricsPair("weap2lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X != -1)
		{
			pair = new MetricsPair("weap3", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
			pair = new MetricsPair("weap3lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X != -1)
		{
			pair = new MetricsPair("weap4", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
			pair = new MetricsPair("weap4lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Battles", "Level Lost On - Water", pair);
		}
	}

	public void SendEconomyStatsGoogle(Player playerinstance)
	{
		PlayerBoatData mostRecentlySelectedBoatData = playerinstance.boatdatamanager.GetMostRecentlySelectedBoatData();
		MetricsPair pair = new MetricsPair("gch", playerinstance.inventory.GetItemCount(LootType.Gold));
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("gcs", playerinstance.stats.GoldSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("wh", playerinstance.inventory.GetItemCount(LootType.Wood));
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("ws", playerinstance.stats.WoodSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("ch", playerinstance.inventory.GetItemCount(LootType.Cloth));
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("cs", playerinstance.stats.ClothSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("nh", playerinstance.inventory.GetItemCount(LootType.Nails));
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("ns", playerinstance.stats.NailsSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("rh", playerinstance.inventory.GetItemCount(LootType.Rope));
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("rs", playerinstance.stats.RopeSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("pch", playerinstance.inventory.Gipc());
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("pcs", playerinstance.stats.HackSilverSpent);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("pcp", playerinstance.stats.HackSilverPurchased);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("iap_t", playerinstance.stats.CashSpendUSD);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("boat", (int)mostRecentlySelectedBoatData.ThisBoatType);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("hero_lvl", playerinstance.herostatusinfo.herostatuses[playerinstance.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel());
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("asubpur", playerinstance.siegetowerstatus.AttackStratgists_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("hqsubpur", playerinstance.siegetowerstatus.HeroQuarters_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("trsubpur", playerinstance.siegetowerstatus.TrainingRoom_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("tcsubpur", playerinstance.siegetowerstatus.TroopCapacity_SubUpgradesPurchased);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap1lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap2lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap3lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X != -1)
		{
			pair = new MetricsPair("weap4lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X].CurrentUpgradeLevel);
			SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		}
		pair = new MetricsPair("gAro", 1);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("gBgpo", 1);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
		pair = new MetricsPair("gCgwho", 1);
		SendGoogleEvent("Balance Data - Economy", "Object Leveled Up", pair);
	}

	public void SendPremiumCurrencySpentGoogle(Player playerinstance, string LocOfPurchaseID, float amount, int PackageID, int ItemID)
	{
		MetricsPair pair = new MetricsPair("locs", LocOfPurchaseID);
		SendGoogleEvent("Premium Currency", "Spent", pair);
		pair = new MetricsPair("samount", amount);
		SendGoogleEvent("Premium Currency", "Spent", pair);
		pair = new MetricsPair("package", PackageID);
		SendGoogleEvent("Premium Currency", "Spent", pair);
		pair = new MetricsPair("itemr", ItemID);
		SendGoogleEvent("Premium Currency", "Spent", pair);
	}

	public void SendPremiumCurrencyGainedGoogle(Player playerinstance, string Location, int amount)
	{
		MetricsPair pair = new MetricsPair("locg", Location);
		SendGoogleEvent("Premium Currency", "Gained", pair);
		pair = new MetricsPair("gamount", amount);
		SendGoogleEvent("Premium Currency", "Gained", pair);
	}

	public void SendRelicsStatsGoogle(Player playerinstance)
	{
		MetricsPair pair = new MetricsPair("relich", playerinstance.livestats.TotalRelicsHeld);
		SendGoogleEvent("Relic Data", "Relic Data", pair);
		pair = new MetricsPair("relictop", playerinstance.livestats.HighestLevelRelicHeld);
		SendGoogleEvent("Relic Data", "Relic Data", pair);
		pair = new MetricsPair("rlo", playerinstance.stats.RelicsLostToOdin);
		SendGoogleEvent("Relic Data", "Relic Data", pair);
		pair = new MetricsPair("rll", playerinstance.stats.RelicsLostToLeaderboards);
		SendGoogleEvent("Relic Data", "Relic Data", pair);
		pair = new MetricsPair("rlpv", playerinstance.stats.RelicsLostToPVP);
		SendGoogleEvent("Relic Data", "Relic Data", pair);
	}

	public void SendPVPCombatDataGoogle(Player playerinstance)
	{
		MetricsPair pair = new MetricsPair("mercy", playerinstance.stats.MercyShownToOtherPlayers_AllPlayers);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("mercyf", playerinstance.stats.MercyShownToFriends);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("smash", playerinstance.stats.SmashesToToOtherPlayers_AllPlayers);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("smashf", playerinstance.stats.SmashesToFriends);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("pvpn_s", playerinstance.stats.TotalNemeseisSwitched);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("pvpb", playerinstance.stats.PVPBattlesTotal);
		SendGoogleEvent("PvP Data", "Combat Data", pair);
		pair = new MetricsPair("tslpvp", playerinstance.stats.GetMinutesSinceLastPVPGame());
		SendGoogleEvent("PvP Data", "Combat Data", pair);
	}

	public void SendPotionDataGoogle(Player playerinstance)
	{
		MetricsPair pair = new MetricsPair("pot_0", playerinstance.inventory.potions.PotionCount[0]);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_c_0", playerinstance.stats.PotionsConsumedLvl0);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_1", playerinstance.inventory.potions.PotionCount[1]);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_c_1", playerinstance.stats.PotionsConsumedLvl1);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_2", playerinstance.inventory.potions.PotionCount[2]);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_c_2", playerinstance.stats.PotionsConsumedLvl2);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_3", playerinstance.inventory.potions.PotionCount[3]);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
		pair = new MetricsPair("pot_c_3", playerinstance.stats.PotionsConsumedLvl3);
		SendGoogleEvent("Potion Stats", "Potion Data Package", pair);
	}

	public void TransactionMade(string ID, string ItemName, string LocationOfPurchase, int Revenue, string PromotionID = "", string PromotionName = "", string Brand = "", string Variant = "", int price = 0, string Coupon = "", int Quantity = 0, int Tax = 0, int Shipping = 0)
	{
		SendGooglePurchase(ID, ItemName, LocationOfPurchase, Revenue, PromotionID, PromotionName, Brand, Variant, price, Coupon, Quantity, Tax, Shipping);
	}
}
