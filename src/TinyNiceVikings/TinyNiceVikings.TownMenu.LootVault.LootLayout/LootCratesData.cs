using Microsoft.Xna.Framework;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootCratesData
{
	internal static Rectangle GetLootCratesType(LootType pvplootcrate)
	{
		Rectangle result = new Rectangle(959, 258, 16, 16);
		switch (pvplootcrate)
		{
		case LootType.Gold:
			result = new Rectangle(959, 258, 16, 16);
			break;
		case LootType.Wood:
			result = new Rectangle(959, 258, 16, 16);
			break;
		case LootType.Nails:
			result = new Rectangle(959, 258, 16, 16);
			break;
		case LootType.Cloth:
			result = new Rectangle(959, 258, 16, 16);
			break;
		case LootType.Rope:
			result = new Rectangle(959, 258, 16, 16);
			break;
		case LootType.None:
			result = new Rectangle(0, 0, 1, 1);
			break;
		}
		return result;
	}
}
