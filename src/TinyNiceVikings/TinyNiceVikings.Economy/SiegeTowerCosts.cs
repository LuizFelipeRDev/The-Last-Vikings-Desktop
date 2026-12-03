using System;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class SiegeTowerCosts
{
	internal static int GetNumberOfLevelsForThisPurchase(LevellButtonType type, Player player)
	{
		int num = 1;
		int currentLevel = GetCurrentLevel(type, player);
		int maxUpgradesOfThisType = GetMaxUpgradesOfThisType(type);
		currentLevel++;
		float num2 = (float)currentLevel / (float)maxUpgradesOfThisType;
		int num3 = (int)(num2 * (float)(Nugget.MaxColumns * Nugget.NumberInAColumn));
		if (num3 == 0)
		{
			num3 = 1;
		}
		num = num3;
		if (num > 4)
		{
			num = 4;
		}
		return num;
	}

	internal static string getCurrentBarOfChanceSpeedMultiplierAsString(Player player)
	{
		float currentBarOfChanceSpeedMultiplier = getCurrentBarOfChanceSpeedMultiplier(player);
		int num = (int)Math.Floor(currentBarOfChanceSpeedMultiplier);
		string text = num.ToString() ?? "";
		if (currentBarOfChanceSpeedMultiplier > (float)num + 0.1f)
		{
			text += ".f";
		}
		return text;
	}

	internal static float getCurrentBarOfChanceSpeedMultiplier(Player player, bool getNextLevel = false)
	{
		float num = 100f;
		int num2 = player.siegetowerstatus.GetAttackStratgists_BarSpeedUpgradePurchased();
		if (getNextLevel)
		{
			num2++;
		}
		if (num2 < 6)
		{
			num += (float)(num2 * 10);
		}
		else
		{
			num += 50f;
			if (num2 < 11)
			{
				num += (float)((num2 - 5) * 5);
			}
			else
			{
				num += 25f;
				if (num2 < 21)
				{
					num += (float)((num2 - 10) * 2);
				}
				else
				{
					num += 30f;
					if (num2 < 51)
					{
						num += (float)((num2 - 20) * 2);
					}
					else
					{
						num += 60f;
						if (num2 < 91)
						{
							num += (float)(num2 - 50);
						}
						else
						{
							num += 40f;
							num += (float)(num2 - 90) * 0.5f;
						}
						if (num2 == 99)
						{
							num = 300f;
						}
					}
				}
			}
		}
		return num;
	}

	internal static int GetMaxUpgradesOfThisType(LevellButtonType type)
	{
		int result = 0;
		switch (type)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			result = 20;
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			result = 30;
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			result = 99;
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			result = 49;
			break;
		}
		return result;
	}

	private static int GetCurrentLevel(LevellButtonType type, Player player)
	{
		int result = 0;
		switch (type)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			result = player.siegetowerstatus.GetHeroQuartersUpgradePurchased();
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			result = player.siegetowerstatus.GetTroopCapacityUpgradePurchased();
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			result = player.siegetowerstatus.GetAttackStratgists_BarSpeedUpgradePurchased();
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			result = player.siegetowerstatus.getTrainingRoomUpgradePurchased();
			break;
		}
		return result;
	}

	internal static LootList GetNextSiegeTowerCost(LevellButtonType type, Player player)
	{
		LootList lootlist = new LootList(UseCon: false);
		int currentLevel = GetCurrentLevel(type, player);
		int maxUpgradesOfThisType = GetMaxUpgradesOfThisType(type);
		switch (type)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			if (currentLevel < 2)
			{
				DoLoot(ref lootlist, 100, 10, 10, 10, 10);
				break;
			}
			if (currentLevel < 6)
			{
				DoLoot(ref lootlist, 1000, 30, 30, 30, 30);
				break;
			}
			if (currentLevel < 11)
			{
				DoLoot(ref lootlist, 2000, 50, 50, 50, 50);
				break;
			}
			if (currentLevel < 16)
			{
				DoLoot(ref lootlist, 2500, 75, 75, 75, 75);
				break;
			}
			switch (currentLevel)
			{
			case 15:
				DoLoot(ref lootlist, 2800, 80, 80, 80, 80);
				break;
			case 16:
				DoLoot(ref lootlist, 3000, 100, 100, 100, 100);
				break;
			case 17:
				DoLoot(ref lootlist, 4000, 120, 120, 120, 120);
				break;
			case 18:
				DoLoot(ref lootlist, 6000, 150, 150, 150, 150);
				break;
			default:
				DoLoot(ref lootlist, 10000, 250, 250, 250, 250);
				break;
			}
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			if (currentLevel < 2)
			{
				DoLoot(ref lootlist, 20, 5, 5, 5, 5);
			}
			else if (currentLevel < 6)
			{
				DoLoot(ref lootlist, 50, 10, 10, 10, 10);
			}
			else if (currentLevel < 11)
			{
				DoLoot(ref lootlist, 75, 20, 20, 20, 20);
			}
			else if (currentLevel < 16)
			{
				DoLoot(ref lootlist, 100, 30, 30, 30, 30);
			}
			else if (currentLevel < 21)
			{
				DoLoot(ref lootlist, 150, 50, 50, 50, 50);
			}
			else if (currentLevel < 26)
			{
				DoLoot(ref lootlist, 200, 75, 75, 75, 75);
			}
			else
			{
				DoLoot(ref lootlist, 500, 100, 100, 100, 100);
			}
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			if (currentLevel < 11)
			{
				int num4 = currentLevel + 1;
				num4 *= 2;
				DoLoot(ref lootlist, (int)((float)num4 * 2.5f), num4, num4, num4, num4);
			}
			else
			{
				float num5 = currentLevel;
				num5 *= 0.1f;
				num5 = (float)Math.Ceiling(num5);
				int num6 = (int)(num5 * 10f);
				DoLoot(ref lootlist, (int)((float)num6 * 2.5f), num6, num6, num6, num6);
			}
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			if (currentLevel < 11)
			{
				int num = currentLevel + 1;
				num *= 2;
				DoLoot(ref lootlist, (int)((float)num * 2.5f), num, num, num, num);
			}
			else
			{
				float num2 = currentLevel;
				num2 *= 0.1f;
				num2 = (float)Math.Ceiling(num2);
				int num3 = (int)(num2 * 20f);
				DoLoot(ref lootlist, (int)((float)num3 * 2.5f), num3, num3, num3, num3);
			}
			break;
		}
		return lootlist;
	}

	private static void DoLoot(ref LootList lootlist, int Gold, int Wood, int Rope, int Cloth, int Nails)
	{
		lootlist.AddLootEntry(LootType.Gold, Gold);
		lootlist.AddLootEntry(LootType.Wood, Wood);
		lootlist.AddLootEntry(LootType.Rope, Rope);
		lootlist.AddLootEntry(LootType.Cloth, Cloth);
		lootlist.AddLootEntry(LootType.Nails, Nails);
	}

	public int getBaseTroops()
	{
		return -2;
	}

	public int getBaseHeroes()
	{
		return -1;
	}

	internal static float GetGameButtonValueToPercentage(int ButtonLevel, LevellButtonType levelbuttontype, ref string Descriptor, int SpecialVal)
	{
		float num = 1f;
		switch (levelbuttontype)
		{
		case LevellButtonType.Game_ExtraAttack:
			num += (float)ButtonLevel * 0.1f;
			Descriptor = GetPercentFromButtons(ButtonLevel);
			break;
		case LevellButtonType.Game_ExtraCritical:
			num += (float)ButtonLevel * 0.1f;
			Descriptor = GetPercentFromButtons(ButtonLevel);
			break;
		case LevellButtonType.Game_ExtraEvade:
			num += (float)ButtonLevel * 0.1f;
			Descriptor = GetPercentFromButtons(ButtonLevel);
			break;
		case LevellButtonType.Game_ExtraBarSpeed:
			num += (float)ButtonLevel * 0.1f;
			Descriptor = GetPercentFromButtons(ButtonLevel);
			break;
		case LevellButtonType.Game_ReplenishATroop:
			Descriptor = "+" + SpecialVal;
			break;
		case LevellButtonType.Game_Special:
			Descriptor = "+" + SpecialVal;
			break;
		}
		return num;
	}

	private static string GetPercentFromButtons(int ButtonLevel)
	{
		return 100 + ButtonLevel * 10 + "%";
	}
}
