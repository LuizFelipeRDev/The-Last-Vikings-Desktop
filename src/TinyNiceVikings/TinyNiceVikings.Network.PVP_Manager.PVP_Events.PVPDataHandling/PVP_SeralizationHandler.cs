using System;
using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;

internal class PVP_SeralizationHandler
{
	internal static LootType GetPVP_INVENTORYORDERToLootType(PVP_INVENTORYORDER _PVP_INVENTORYORDER)
	{
		LootType result = LootType.Gold;
		if (_PVP_INVENTORYORDER == PVP_INVENTORYORDER.Rope_BattlesLost || _PVP_INVENTORYORDER == PVP_INVENTORYORDER.Rope)
		{
			result = LootType.Rope;
		}
		if (_PVP_INVENTORYORDER == PVP_INVENTORYORDER.Nails || _PVP_INVENTORYORDER == PVP_INVENTORYORDER.Nails_BattlesLost)
		{
			result = LootType.Nails;
		}
		if (_PVP_INVENTORYORDER == PVP_INVENTORYORDER.Cloth_BattlesLost || _PVP_INVENTORYORDER == PVP_INVENTORYORDER.Cloth)
		{
			result = LootType.Cloth;
		}
		if (_PVP_INVENTORYORDER == PVP_INVENTORYORDER.Wood_BattlesLost || _PVP_INVENTORYORDER == PVP_INVENTORYORDER.Wood)
		{
			result = LootType.Wood;
		}
		return result;
	}

	internal static PVP_INVENTORYORDER GetLootTypeToPVP_INVENTORYORDER(LootType loottype)
	{
		PVP_INVENTORYORDER result = PVP_INVENTORYORDER.Gold;
		if (loottype == LootType.Wood)
		{
			result = PVP_INVENTORYORDER.Wood;
		}
		if (loottype == LootType.Cloth)
		{
			result = PVP_INVENTORYORDER.Cloth;
		}
		if (loottype == LootType.Nails)
		{
			result = PVP_INVENTORYORDER.Nails;
		}
		if (loottype == LootType.Rope)
		{
			result = PVP_INVENTORYORDER.Rope;
		}
		return result;
	}

	internal static PVP_INVENTORYORDER GetGachaGenToInventoryOrder(GachaGen gachagen, out PVP_INVENTORYORDER inventoryorder_Atomic)
	{
		PVP_INVENTORYORDER result = PVP_INVENTORYORDER.Gold;
		inventoryorder_Atomic = PVP_INVENTORYORDER.Gold_BattlesLost;
		switch (gachagen.pvpdrop)
		{
		case PVPDrop.Cloth:
			inventoryorder_Atomic = PVP_INVENTORYORDER.Cloth_BattlesLost;
			result = PVP_INVENTORYORDER.Cloth;
			break;
		case PVPDrop.Gold:
			inventoryorder_Atomic = PVP_INVENTORYORDER.Gold_BattlesLost;
			result = PVP_INVENTORYORDER.Gold;
			break;
		case PVPDrop.Nails:
			inventoryorder_Atomic = PVP_INVENTORYORDER.Nails_BattlesLost;
			result = PVP_INVENTORYORDER.Nails;
			break;
		case PVPDrop.Rope:
			inventoryorder_Atomic = PVP_INVENTORYORDER.Rope_BattlesLost;
			result = PVP_INVENTORYORDER.Rope;
			break;
		case PVPDrop.Wood:
			inventoryorder_Atomic = PVP_INVENTORYORDER.Wood_BattlesLost;
			result = PVP_INVENTORYORDER.Wood;
			break;
		}
		return result;
	}

	internal static int[] ConvertPlayerIventory(Player player)
	{
		return new int[5]
		{
			player.inventory.GetItemCount(LootType.Gold) - player.inventory.InvisibleLootlist.GetItemCount(LootType.Gold),
			player.inventory.GetItemCount(LootType.Rope) - player.inventory.InvisibleLootlist.GetItemCount(LootType.Rope),
			player.inventory.GetItemCount(LootType.Wood) - player.inventory.InvisibleLootlist.GetItemCount(LootType.Wood),
			player.inventory.GetItemCount(LootType.Cloth) - player.inventory.InvisibleLootlist.GetItemCount(LootType.Cloth),
			player.inventory.GetItemCount(LootType.Nails) - player.inventory.InvisibleLootlist.GetItemCount(LootType.Nails)
		};
	}

	internal static string SetArmyString(Player player)
	{
		string text = "";
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		string text2 = text;
		int thisBoatType = (int)mostRecentlySelectedBoatData.ThisBoatType;
		text = text2 + thisBoatType;
		text += ",";
		string text3 = text;
		thisBoatType = mostRecentlySelectedBoatData.SeatsBuilt;
		text = text3 + thisBoatType;
		text += ",";
		for (int i = 0; i < player.herostatusinfo.HeroesForPVP.Count; i++)
		{
			if (i < mostRecentlySelectedBoatData.SeatsBuilt)
			{
				text += player.herostatusinfo.HeroesForPVP[i];
				text += ".";
				text += player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetAsscensionLevel();
				text += ",";
			}
		}
		text += "!";
		for (int j = 0; j < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; j++)
		{
			if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X > -1)
			{
				text += player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X;
				text += ".";
				text += player.inventory.weaponsInventory.WeaponInventoryStatus[player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X].CurrentUpgradeLevel;
				text += ",";
			}
		}
		text += "!";
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			text += Math.Round(player.playerarmy.BasicUnitStrength.Critical);
			text += ",";
			text += Math.Round(player.playerarmy.BasicUnitStrength.AttackDmg);
			text += ",";
			text += Math.Round(player.playerarmy.BasicUnitStrength.Evade);
		}
		else
		{
			text += Math.Round(player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X * 10f);
			text += ",";
			text += Math.Round(player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y * 10f);
			text += ",";
			text += Math.Round(player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z * 10f);
		}
		text += ",";
		text += player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		text += ",";
		if (player.playerpvpinfo.SelectedNemesisUID == "?" || string.IsNullOrEmpty(player.playerpvpinfo.SelectedNemesisUID))
		{
			text += ",";
		}
		else
		{
			text += player.playerpvpinfo.SelectedNemesisUID;
			text += ",";
		}
		if (player.playerpvpinfo.SecondaryNemesisIDs.Count > 0)
		{
			for (int k = 0; k < player.playerpvpinfo.SecondaryNemesisIDs.Count; k++)
			{
				text += player.playerpvpinfo.SecondaryNemesisIDs[k];
				text += ",";
			}
		}
		text += "!";
		text += player.playerpvpinfo.NemesisAvatarIndex;
		text += "!";
		for (int l = 0; l < player.herostatusinfo.HeroesForPVP.Count; l++)
		{
			if (l < mostRecentlySelectedBoatData.SeatsBuilt)
			{
				text += player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[l]].GetEvolutionLevel();
				text = ((l >= player.herostatusinfo.HeroesForPVP.Count - 1) ? (text + "!") : (text + ","));
			}
		}
		return text;
	}

	internal static void SetOpponentFromString(string OpponentString, string DisplayName, int[] inventory, string UID)
	{
		bool flag = false;
		if (inventory == null)
		{
			inventory = new int[10];
			flag = true;
		}
		if (string.IsNullOrEmpty(OpponentString))
		{
			OpponentString = "6,5,17.0,15.0,16.0,23.0,!6.0,3.0,8.0,11.0,!1,1,1,82,,!0!";
			flag = true;
		}
		if (flag)
		{
			for (int i = 0; i < 5; i++)
			{
				inventory[i] = 10;
			}
		}
		if (string.IsNullOrEmpty(DisplayName))
		{
			DisplayName = "???";
		}
		OponentManager.currentoponent.Viking_UID = UID;
		OponentManager.currentoponent.DisplayName = DisplayName;
		OponentManager.currentoponent.HerosAndLevels = new List<Vector3Int>();
		OponentManager.currentoponent.WaeponsAndLevels = new List<Vector3Int>();
		bool flag2 = true;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		string text = "";
		int num = 0;
		Vector3Int vector3Int = new Vector3Int();
		for (int j = 0; j < OpponentString.Length; j++)
		{
			if (flag2)
			{
				if (OpponentString[j] == ',')
				{
					OponentManager.currentoponent.boattype = (BoatType)Convert.ToInt32(text);
					flag2 = false;
					flag3 = true;
					text = "";
				}
				else
				{
					text += OpponentString[j];
				}
			}
			else if (flag3)
			{
				if (OpponentString[j] == ',')
				{
					OponentManager.currentoponent.NumberOfSeatsInThisBoat = Convert.ToInt32(text);
					flag3 = false;
					flag4 = true;
					num = 0;
					text = "";
					vector3Int = new Vector3Int();
				}
				else
				{
					text += OpponentString[j];
				}
			}
			else if (flag4)
			{
				if (OpponentString[j] == '!')
				{
					flag4 = false;
					flag5 = true;
					num = 0;
					text = "";
					vector3Int = new Vector3Int();
				}
				else if (OpponentString[j] == ',')
				{
					vector3Int.Y = Convert.ToInt32(text);
					num = 0;
					text = "";
					OponentManager.currentoponent.HerosAndLevels.Add(vector3Int);
					vector3Int = new Vector3Int();
				}
				else if (OpponentString[j] == '.')
				{
					vector3Int.X = Convert.ToInt32(text);
					num = 1;
					text = "";
				}
				else
				{
					text = ((num != 0) ? (text + OpponentString[j]) : (text + OpponentString[j]));
				}
			}
			else if (flag5)
			{
				if (OpponentString[j] == ',')
				{
					vector3Int.Y = Convert.ToInt32(text);
					num = 0;
					text = "";
					OponentManager.currentoponent.WaeponsAndLevels.Add(vector3Int);
					vector3Int = new Vector3Int();
				}
				else if (OpponentString[j] == '!')
				{
					flag6 = true;
					num = 0;
					flag5 = false;
					text = "";
					OponentManager.currentoponent.BasicUnitStats = new Vector3Int();
				}
				else if (OpponentString[j] == '.')
				{
					vector3Int.X = Convert.ToInt32(text);
					num = 1;
					text = "";
				}
				else
				{
					text = ((num != 0) ? (text + OpponentString[j]) : (text + OpponentString[j]));
				}
			}
			else if (flag6)
			{
				if (OpponentString[j] == ',')
				{
					switch (num)
					{
					case 0:
						OponentManager.currentoponent.BasicUnitStats.X = Convert.ToInt32(text);
						num++;
						text = "";
						break;
					case 1:
						OponentManager.currentoponent.BasicUnitStats.Y = Convert.ToInt32(text);
						num++;
						text = "";
						break;
					case 2:
						OponentManager.currentoponent.BasicUnitStats.Z = Convert.ToInt32(text);
						num++;
						text = "";
						break;
					case 3:
						OponentManager.currentoponent.TotalNormalVikingsLeft = Convert.ToInt32(text);
						flag7 = true;
						OponentManager.currentoponent.NemesisUID = new List<string>();
						num = 0;
						flag6 = false;
						text = "";
						break;
					}
				}
				else
				{
					text += OpponentString[j];
				}
			}
			else if (flag7)
			{
				char c = OpponentString[j];
				if (OpponentString[j] == ',')
				{
					if (text.Length == 0)
					{
						OponentManager.currentoponent.NemesisUID.Add("?");
						num = 1;
					}
					else
					{
						OponentManager.currentoponent.NemesisUID.Add(text);
						text = "";
					}
				}
				else if (OpponentString[j] == '!')
				{
					flag7 = false;
					flag8 = true;
				}
				else
				{
					text += OpponentString[j];
				}
			}
			else if (flag8)
			{
				if (OpponentString[j] == '!')
				{
					OponentManager.currentoponent.NemesisAvatarIndex = Convert.ToInt32(text);
					flag9 = true;
					text = "";
					flag8 = false;
					num = 0;
				}
				else
				{
					text += OpponentString[j];
				}
			}
			else if (flag9)
			{
				if (OpponentString[j] == ',')
				{
					OponentManager.currentoponent.HerosAndLevels[num].Z = Convert.ToInt32(text);
					text = "";
					num = 0;
				}
				else
				{
					text += OpponentString[j];
				}
			}
		}
		OponentManager.currentoponent.ExtraValuesForServerScrewUpsWhereValueIsUnderZeroForBattleCount = new int[10];
		int num2 = 0;
		if (inventory.Length >= 10)
		{
			for (int k = 5; k < 10; k++)
			{
				if (FlagSettings.UseServerBattleCounterCleanUp && inventory[k] < 0)
				{
					OponentManager.currentoponent.ExtraValuesForServerScrewUpsWhereValueIsUnderZeroForBattleCount[k] = -inventory[k];
					inventory[k] = 0;
				}
				num2 += inventory[k];
			}
		}
		float num3 = (float)Game1.PVPPercentX4 / 4f * 0.01f;
		OponentManager.currentoponent.OpponentInventory = new PlayerInventory(IsOpponent: true);
		int num4 = inventory[5];
		for (int l = 0; l < num4; l++)
		{
			inventory[0] -= (int)Math.Ceiling((float)inventory[0] * num3);
		}
		OponentManager.currentoponent.OpponentInventory.AddLootToOpponent(LootType.Gold, inventory[0]);
		int num5 = inventory[6];
		for (int m = 0; m < num5; m++)
		{
			inventory[1] -= (int)Math.Ceiling((float)inventory[1] * num3);
		}
		OponentManager.currentoponent.OpponentInventory.AddLootToOpponent(LootType.Rope, inventory[1]);
		int num6 = inventory[7];
		for (int n = 0; n < num6; n++)
		{
			inventory[2] -= (int)Math.Ceiling((float)inventory[2] * num3);
		}
		OponentManager.currentoponent.OpponentInventory.AddLootToOpponent(LootType.Wood, inventory[2]);
		int num7 = inventory[8];
		for (int num8 = 0; num8 < num7; num8++)
		{
			inventory[3] -= (int)Math.Ceiling((float)inventory[3] * num3);
		}
		OponentManager.currentoponent.OpponentInventory.AddLootToOpponent(LootType.Cloth, inventory[3]);
		int num9 = inventory[9];
		for (int num10 = 0; num10 < num9; num10++)
		{
			inventory[4] -= (int)Math.Ceiling((float)inventory[4] * num3);
		}
		OponentManager.currentoponent.OpponentInventory.AddLootToOpponent(LootType.Nails, inventory[4]);
		int num11 = OponentManager.currentoponent.NumberOfSeatsInThisBoat - OponentManager.currentoponent.HerosAndLevels.Count;
		OponentManager.currentoponent.TotalNormalVikingsLeft -= num11 * num2;
		if (OponentManager.currentoponent.TotalNormalVikingsLeft < 0)
		{
			OponentManager.currentoponent.TotalNormalVikingsLeft = 0;
		}
	}
}
