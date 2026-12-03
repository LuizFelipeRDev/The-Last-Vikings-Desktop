using Microsoft.Xna.Framework;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Gashapon;

internal class GashaponData
{
	internal static Rectangle GetDrawRectForGoldDrop(MoneyDrop moneytype)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (moneytype)
		{
		case MoneyDrop.MoneyNone:
			result = new Rectangle(297, 0, 12, 12);
			break;
		case MoneyDrop.MoneyLess:
			result = new Rectangle(310, 0, 17, 14);
			break;
		case MoneyDrop.MoneyMore:
			result = new Rectangle(287, 0, 9, 14);
			break;
		case MoneyDrop.MoneyPlenty:
			result = new Rectangle(271, 0, 12, 12);
			break;
		}
		return result;
	}

	internal static Rectangle GetDrawRectForPVPDrop(PVPDrop pvpdroptype)
	{
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		return pvpdroptype switch
		{
			PVPDrop.Cloth => GetDrawRectForGashapon(LootType.Cloth), 
			PVPDrop.Nails => GetDrawRectForGashapon(LootType.Nails), 
			PVPDrop.Rope => GetDrawRectForGashapon(LootType.Rope), 
			PVPDrop.Wood => GetDrawRectForGashapon(LootType.Wood), 
			PVPDrop.Gold => GetDrawRectForGoldDrop(MoneyDrop.MoneyPlenty), 
			_ => rectangle, 
		};
	}

	internal static Rectangle GetDrawRectForRecruit(RecruitDrop recruittype)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (recruittype)
		{
		case RecruitDrop.VikingNone:
			result = new Rectangle(317, 24, 17, 14);
			break;
		case RecruitDrop.VikingLess:
			result = new Rectangle(216, 65, 11, 12);
			break;
		case RecruitDrop.VikingMore:
			result = new Rectangle(228, 65, 11, 11);
			break;
		case RecruitDrop.VikingPlenty:
			result = new Rectangle(240, 65, 14, 13);
			break;
		}
		return result;
	}

	internal static Rectangle GetDrawRectForGashapon(LootType gacha)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (gacha)
		{
		case LootType.Wood:
			result = new Rectangle(234, 52, 20, 10);
			break;
		case LootType.Nails:
			result = new Rectangle(200, 51, 12, 12);
			break;
		case LootType.Cloth:
			result = new Rectangle(213, 52, 20, 12);
			break;
		case LootType.Rope:
			result = new Rectangle(197, 66, 15, 13);
			break;
		case LootType.BoatPlans:
			result = new Rectangle(184, 65, 15, 14);
			break;
		case LootType.WeaponPlans:
			result = new Rectangle(200, 65, 15, 14);
			break;
		case LootType.Iron:
			result = new Rectangle(15, 92, 16, 14);
			break;
		case LootType.Steel:
			result = new Rectangle(32, 92, 16, 14);
			break;
		case LootType.Copper:
			result = new Rectangle(49, 92, 16, 14);
			break;
		case LootType.Tin:
			result = new Rectangle(66, 92, 16, 14);
			break;
		case LootType.Mithryil:
			result = new Rectangle(84, 92, 19, 15);
			break;
		case LootType.Flint:
			result = new Rectangle(104, 92, 14, 11);
			break;
		case LootType.Stone:
			result = new Rectangle(119, 92, 15, 12);
			break;
		case LootType.Leather:
			result = new Rectangle(135, 92, 15, 13);
			break;
		case LootType.Wool_HackSilverInIdleGame:
			result = new Rectangle(151, 92, 15, 11);
			break;
		case LootType.WeaponsBox:
			result = new Rectangle(0, 92, 14, 14);
			break;
		case LootType.Nothing:
			result = new Rectangle(167, 92, 11, 11);
			break;
		case LootType.Gold:
			return GetDrawRectForGoldDrop(MoneyDrop.MoneyMore);
		case LootType.heroSoul:
			result = new Rectangle(396, 129, 16, 16);
			break;
		}
		return result;
	}
}
