using System;
using System.Collections.Generic;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.AdviceTip;

internal class AdviceTipManager
{
	internal static void CheckMessages(Player player)
	{
		bool flag = false;
		int val = 0;
		bool flag2 = false;
		if (player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed() > player.playerarmy.getCurrentTotalUnitsInBaseCamp() && player.stats.LandBattlesWon > 0)
		{
			flag = true;
			val = player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed() - player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		}
		if (player.boatdatamanager.GetMostRecentlySelectedBoatData().SeatsBuilt - 1 > player.playerarmy.getCurrentTotalUnitsInBaseCamp())
		{
			flag2 = true;
			int val2 = player.boatdatamanager.GetMostRecentlySelectedBoatData().SeatsBuilt - 1 - player.playerarmy.getCurrentTotalUnitsInBaseCamp();
			val = Math.Max(val, val2);
		}
		if (flag || flag2)
		{
			List<string> list = new List<string>();
			list.Add("TROOP WARNING! YOU DON'T HAVE ENOUGH RECRUITS IN YOUR CAMP TO COMPLETE YOUR RAIDING PARTIES!");
			if (flag && flag)
			{
				list.Add("YOUR LAND BATTLE ARMY AND OCEAN RAIDING PARTY WILL BE AFFECTED!");
			}
			else if (flag)
			{
				list.Add("YOUR OCEAN RAIDING PARTY WILL BE AFFECTED!");
			}
			else
			{
				list.Add("YOUR LAND BATTLE ARMY WILL BE AFFECTED!");
			}
			list.Add("GO TO THE TOWN AREA AND BUY " + val + " MORE");
			MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, "HINT!");
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
		if (Game1.IsPlayingLandBattle && LandBattleLocationManager.PlayerLostGame)
		{
			if (player.herostatusinfo.HeroesForLandBattles.Count == 1 && player.herostatusinfo.HeroesForLandBattles[0] == 0 && player.siegetowerstatus.GetNumberOfHeroesThatCanBeDeployed() < 2)
			{
				List<string> list2 = new List<string>();
				list2.Add("YOU JUST LOST A LAND BATTLE! MODIFY YOUR ARMY IN THE SIEGE TOWER!");
				list2.Add("TAKE OUT STRONGER HEROES! AND INVEST IN UPGRADES");
				MessageBase_GeneralAnnouncement messageToAdd2 = new MessageBase_GeneralAnnouncement(list2, "HINT!");
				PendingMessages.AddNewmessage(messageToAdd2, player);
			}
			else if (player.siegetowerstatus.GetHeroQuartersUpgradePurchased() == 0)
			{
				List<string> list3 = new List<string>();
				list3.Add("YOU JUST LOST A LAND BATTLE!");
				list3.Add("THE BEST STRATEGY IS TO BUY MORE HERO QUARTERS FOR YOUR SIEGE TOWER SO YOU CAN TAKE MORE HEROES INTO BATTLE");
				list3.Add("YOU CAN UPGRADE OTHER THINGS TOO!");
				MessageBase_GeneralAnnouncement messageToAdd3 = new MessageBase_GeneralAnnouncement(list3, "HINT!");
				PendingMessages.AddNewmessage(messageToAdd3, player);
			}
		}
	}
}
