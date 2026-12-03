using System;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.CloudSerilazation;

internal class StringGenerator
{
	internal static string GeneratePVPString(Player player)
	{
		string text = "";
		int num = 0;
		BoatType boatType = BoatType.None;
		for (int i = 0; i < player.boatdatamanager.playerboatdata.Length; i++)
		{
			if (player.boatdatamanager.playerboatdata[i].SeatsBuilt > 0 && num >= player.boatdatamanager.playerboatdata[i].SeatsBuilt)
			{
				boatType = player.boatdatamanager.playerboatdata[i].ThisBoatType;
				num = player.boatdatamanager.playerboatdata[i].SeatsBuilt;
			}
		}
		player.playerarmy.VallidateArmy(player);
		text += num;
		text += ",";
		string text2 = text;
		int num2 = (int)boatType;
		text = text2 + num2;
		text += ",";
		text += Math.Min(player.playerarmy.getCurrentTotalUnitsInBaseCamp(), num);
		text += ",";
		text += player.playerarmy.armyinBoat.PrimaryUnit.AttackDmg;
		text += ",";
		text += player.playerarmy.armyinBoat.PrimaryUnit.Evade;
		text += ",";
		text += player.playerarmy.armyinBoat.PrimaryUnit.Critical;
		text += ",";
		for (int j = 0; j < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; j++)
		{
			text += player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j];
			text = ((j >= player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count - 1) ? (text + "#") : (text + ","));
		}
		return text;
	}
}
