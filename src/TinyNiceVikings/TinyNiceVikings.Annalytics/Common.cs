using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Annalytics.MetricsPairsPC;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Annalytics;

internal class Common
{
	internal static void SetCommon(Player playerinstance, out List<MetricsPair> metricspairs)
	{
		metricspairs = new List<MetricsPair>();
		string thisUID = playerinstance.socialData.GetThisUID(SocialType.Vikings_UID, out var HasThisID);
		MetricsPair item = new MetricsPair("pid", thisUID);
		metricspairs.Add(item);
		thisUID = playerinstance.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
		if (HasThisID)
		{
			item = new MetricsPair("pixid", thisUID);
			metricspairs.Add(item);
		}
		item = new MetricsPair("pc", playerinstance.inventory.Gipc());
		metricspairs.Add(item);
		item = new MetricsPair("pcs", playerinstance.stats.HackSilverSpent);
		metricspairs.Add(item);
		item = new MetricsPair("pcp", playerinstance.stats.HackSilverPurchased);
		metricspairs.Add(item);
		item = new MetricsPair("gch", playerinstance.inventory.GetItemCount(LootType.Gold));
		metricspairs.Add(item);
		item = new MetricsPair("gcs", playerinstance.stats.GoldSpent);
		metricspairs.Add(item);
		item = new MetricsPair("rh", playerinstance.inventory.GetItemCount(LootType.Rope));
		metricspairs.Add(item);
		item = new MetricsPair("rs", playerinstance.stats.RopeSpent);
		metricspairs.Add(item);
		item = new MetricsPair("nh", playerinstance.inventory.GetItemCount(LootType.Nails));
		metricspairs.Add(item);
		item = new MetricsPair("ns", playerinstance.stats.NailsSpent);
		metricspairs.Add(item);
		item = new MetricsPair("ch", playerinstance.inventory.GetItemCount(LootType.Cloth));
		metricspairs.Add(item);
		item = new MetricsPair("cs", playerinstance.stats.ClothSpent);
		metricspairs.Add(item);
		item = new MetricsPair("wh", playerinstance.inventory.GetItemCount(LootType.Wood));
		metricspairs.Add(item);
		item = new MetricsPair("ws", playerinstance.stats.WoodSpent);
		metricspairs.Add(item);
		if (playerinstance.stats.CheatIndex > CheatType.None)
		{
			item = new MetricsPair("cheat", (int)playerinstance.stats.CheatIndex);
			metricspairs.Add(item);
		}
		item = new MetricsPair("iap_t", playerinstance.stats.CashSpendUSD);
		metricspairs.Add(item);
		PlayerBoatData mostRecentlySelectedBoatData = playerinstance.boatdatamanager.GetMostRecentlySelectedBoatData();
		item = new MetricsPair("boat", (int)mostRecentlySelectedBoatData.ThisBoatType);
		metricspairs.Add(item);
		item = new MetricsPair("seats", mostRecentlySelectedBoatData.SeatsBuilt);
		metricspairs.Add(item);
		item = new MetricsPair("mseats", playerinstance.stats.MostBoatSeatsEverHeld);
		metricspairs.Add(item);
		item = new MetricsPair("hero_cnt", playerinstance.stats.TotalHeroesUnlocked);
		metricspairs.Add(item);
		item = new MetricsPair("hero_lvl", playerinstance.herostatusinfo.herostatuses[playerinstance.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel());
		metricspairs.Add(item);
		item = new MetricsPair("hero_lucnt", playerinstance.stats.TotalTimesHeroLevelledUp);
		metricspairs.Add(item);
		item = new MetricsPair("hero_cur", playerinstance.herostatusinfo.PrimarySelectedHeroID);
		metricspairs.Add(item);
		item = new MetricsPair("relich", playerinstance.livestats.TotalRelicsHeld);
		metricspairs.Add(item);
		item = new MetricsPair("relictop", playerinstance.livestats.HighestLevelRelicHeld);
		metricspairs.Add(item);
		item = new MetricsPair("rlo", playerinstance.stats.RelicsLostToOdin);
		metricspairs.Add(item);
		item = new MetricsPair("rll", playerinstance.stats.RelicsLostToLeaderboards);
		metricspairs.Add(item);
		item = new MetricsPair("rlpv", playerinstance.stats.RelicsLostToPVP);
		metricspairs.Add(item);
		item = new MetricsPair("spg", playerinstance.stats.SinglePlayerGamesPlayed_IncludingLost);
		metricspairs.Add(item);
		item = new MetricsPair("spgl", playerinstance.stats.SinglePlayerGamesLost);
		metricspairs.Add(item);
		item = new MetricsPair("weap_c", playerinstance.livestats.TotalWeaponsHeld);
		metricspairs.Add(item);
		item = new MetricsPair("weap1", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X);
		metricspairs.Add(item);
		item = new MetricsPair("weap2", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X);
		metricspairs.Add(item);
		item = new MetricsPair("weap3", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X);
		metricspairs.Add(item);
		item = new MetricsPair("weap4", playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X);
		metricspairs.Add(item);
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X > -1)
		{
			item = new MetricsPair("weap1lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[0].X].CurrentUpgradeLevel);
			metricspairs.Add(item);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X > -1)
		{
			item = new MetricsPair("weap2lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[1].X].CurrentUpgradeLevel);
			metricspairs.Add(item);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X > -1)
		{
			item = new MetricsPair("weap3lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[2].X].CurrentUpgradeLevel);
			metricspairs.Add(item);
		}
		if (playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X > -1)
		{
			item = new MetricsPair("weap4lvl", playerinstance.inventory.weaponsInventory.WeaponInventoryStatus[playerinstance.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[3].X].CurrentUpgradeLevel);
			metricspairs.Add(item);
		}
		item = new MetricsPair("weap_ms", playerinstance.stats.TotalWeaponsMergedSuccessfully);
		metricspairs.Add(item);
		item = new MetricsPair("weap_mf", playerinstance.stats.TotalWeaponMergesFailed);
		metricspairs.Add(item);
		item = new MetricsPair("bht", playerinstance.stats.BlackHandUses);
		metricspairs.Add(item);
		item = new MetricsPair("tv", playerinstance.stats.TotalVideoViews);
		metricspairs.Add(item);
		item = new MetricsPair("tvr", playerinstance.stats.VideoViewsInVallhalla);
		metricspairs.Add(item);
		item = new MetricsPair("psp", playerinstance.trophy_andworldprogress.GetMostPopularStartingCheckPoint());
		metricspairs.Add(item);
		item = new MetricsPair("kil", playerinstance.trophy_andworldprogress.GetMostPopularPortToRaid());
		metricspairs.Add(item);
		item = new MetricsPair("lvld", playerinstance.trophy_andworldprogress.GetMostPopularPortToDieAt());
		metricspairs.Add(item);
		item = new MetricsPair("tss", playerinstance.stats.GetMinutesSinceLastSinglePlayerGame());
		item = new MetricsPair("tslpvp", playerinstance.stats.GetMinutesSinceLastPVPGame());
		metricspairs.Add(item);
		item = new MetricsPair("tse", playerinstance.stats.GetMinutesSinceLastEventBattle());
		metricspairs.Add(item);
		item = new MetricsPair("mercy", playerinstance.stats.MercyShownToOtherPlayers_AllPlayers);
		metricspairs.Add(item);
		item = new MetricsPair("mercyf", playerinstance.stats.MercyShownToFriends);
		metricspairs.Add(item);
		item = new MetricsPair("smash", playerinstance.stats.SmashesToToOtherPlayers_AllPlayers);
		metricspairs.Add(item);
		item = new MetricsPair("smashf", playerinstance.stats.SmashesToFriends);
		metricspairs.Add(item);
		item = new MetricsPair("fbpvp", playerinstance.stats.PVPNattlesAgainstFreinds);
		metricspairs.Add(item);
		item = new MetricsPair("pvpn_s", playerinstance.stats.TotalNemeseisSwitched);
		metricspairs.Add(item);
		item = new MetricsPair("pvpb", playerinstance.stats.PVPBattlesTotal);
		metricspairs.Add(item);
		item = new MetricsPair("fc", playerinstance.stats.MaxFBFriends);
		metricspairs.Add(item);
		item = new MetricsPair("tf", playerinstance.stats.TotalFriends);
		metricspairs.Add(item);
		item = new MetricsPair("pr", playerinstance.stats.PixonaRewardsEarned);
		metricspairs.Add(item);
	}
}
