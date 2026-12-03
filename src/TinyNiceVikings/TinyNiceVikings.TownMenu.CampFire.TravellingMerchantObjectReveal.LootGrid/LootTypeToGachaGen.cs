using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.LootGrid;

internal class LootTypeToGachaGen
{
	internal static GachaGen GetLootTypeToGachagen(LootType loottype, int NumberOfPieces)
	{
		GachaGen gachaGen = new GachaGen();
		gachaGen.LootCount = NumberOfPieces;
		switch (loottype)
		{
		case LootType.Wood:
			gachaGen.loottypedrop = LootType.Wood;
			break;
		case LootType.Cloth:
			gachaGen.loottypedrop = LootType.Cloth;
			break;
		case LootType.Nails:
			gachaGen.loottypedrop = LootType.Nails;
			break;
		case LootType.Rope:
			gachaGen.loottypedrop = LootType.Rope;
			break;
		case LootType.Gold:
			gachaGen.loottypedrop = LootType.Gold;
			break;
		}
		return gachaGen;
	}
}
