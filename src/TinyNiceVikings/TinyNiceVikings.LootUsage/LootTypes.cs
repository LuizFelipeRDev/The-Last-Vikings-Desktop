using Microsoft.Xna.Framework;
using SEngine.Localization;
using TinyNiceVikings.PVPRaid;

namespace TinyNiceVikings.LootUsage;

internal class LootTypes
{
	internal static Rectangle GetLootTypeToRectangle(LootType loottype)
	{
		Rectangle result = Game1.WHitePixelRect;
		switch (loottype)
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
		case LootType.Gold:
			result = new Rectangle(310, 0, 17, 14);
			break;
		}
		return result;
	}

	internal static LootType GetPVPDropToLootType(PVPDrop pvpdrop)
	{
		LootType result = LootType.Gold;
		switch (pvpdrop)
		{
		case PVPDrop.Cloth:
			result = LootType.Cloth;
			break;
		case PVPDrop.Nails:
			result = LootType.Nails;
			break;
		case PVPDrop.Rope:
			result = LootType.Rope;
			break;
		case PVPDrop.Wood:
			result = LootType.Wood;
			break;
		case PVPDrop.Gold:
			result = LootType.Gold;
			break;
		}
		return result;
	}

	internal static string GetPVPDropToPVPResultsString(PVPDrop pvpDrop, int NumberOfPieces, string EnemyName)
	{
		string text = "";
		string text2 = "";
		switch (pvpDrop)
		{
		case PVPDrop.Cloth:
			text2 = GetLootTypeToString(LootType.Cloth);
			text = NumberOfPieces switch
			{
				0 => EnemyName + Localization.GetText(1205), 
				1 => string.Format(Localization.GetText(1206), EnemyName), 
				_ => string.Format(Localization.GetText(1208), NumberOfPieces, EnemyName), 
			};
			break;
		case PVPDrop.Gold:
			text2 = GetLootTypeToString(LootType.Gold);
			text = NumberOfPieces switch
			{
				0 => EnemyName + Localization.GetText(1210), 
				1 => string.Format(Localization.GetText(1211), EnemyName), 
				_ => string.Format(Localization.GetText(1212), NumberOfPieces, EnemyName), 
			};
			break;
		case PVPDrop.Nails:
			text2 = GetLootTypeToString(LootType.Nails);
			text = NumberOfPieces switch
			{
				0 => EnemyName + Localization.GetText(1214), 
				1 => string.Format(Localization.GetText(1215), EnemyName), 
				_ => string.Format(Localization.GetText(1216), NumberOfPieces, EnemyName), 
			};
			break;
		case PVPDrop.Rope:
			text2 = GetLootTypeToString(LootType.Rope);
			text = NumberOfPieces switch
			{
				0 => EnemyName + Localization.GetText(1218), 
				1 => string.Format(Localization.GetText(1219), EnemyName), 
				_ => string.Format(Localization.GetText(1220), NumberOfPieces, EnemyName), 
			};
			break;
		case PVPDrop.Wood:
			text2 = GetLootTypeToString(LootType.Wood);
			text = NumberOfPieces switch
			{
				0 => EnemyName + Localization.GetText(1222), 
				1 => string.Format(Localization.GetText(1223), EnemyName), 
				_ => string.Format(Localization.GetText(1224), NumberOfPieces, EnemyName), 
			};
			break;
		}
		if (PVPRaidManager.PVP_AllyTax > 0)
		{
			text += string.Format(Localization.GetText(1225), (int)(Game1.PVP_AllyRed * 100f), NumberOfPieces - PVPRaidManager.PVP_AllyTax);
		}
		return text;
	}

	internal static string GetLootTypeToString(LootType loottype)
	{
		string text = "";
		return loottype switch
		{
			LootType.Wood => Localization.GetText(1221), 
			LootType.Nails => Localization.GetText(1213), 
			LootType.Cloth => Localization.GetText(1204), 
			LootType.Rope => Localization.GetText(1217), 
			LootType.BoatPlans => Localization.GetText(1231), 
			LootType.WeaponPlans => "WEAPON PLANS", 
			LootType.Iron => "IRON", 
			LootType.Steel => "STEEL", 
			LootType.Copper => "COPPER", 
			LootType.Tin => "TIN", 
			LootType.Mithryil => "MITHRYIL", 
			LootType.Flint => "FLINT", 
			LootType.Stone => "STONE", 
			LootType.Leather => "LEATHER", 
			LootType.Wool_HackSilverInIdleGame => "WOOL", 
			LootType.WeaponsBox => Localization.GetText(409), 
			LootType.Nothing => Localization.GetText(1242), 
			LootType.Gold => Localization.GetText(1209), 
			LootType.Pet => Localization.GetText(418), 
			LootType.heroSoul => Localization.GetText(421), 
			_ => "NOTHING", 
		};
	}
}
