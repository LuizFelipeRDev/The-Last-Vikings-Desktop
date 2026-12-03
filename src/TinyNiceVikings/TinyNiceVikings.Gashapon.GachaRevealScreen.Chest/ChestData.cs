using Microsoft.Xna.Framework;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest;

internal class ChestData
{
	internal static Rectangle GetChectRectangle(GachaPair gachapair, bool IsWhite = false, bool IsSmallRect = false, bool IsFloatingChest = false)
	{
		Rectangle result = Game1.WHitePixelRect;
		GACHATYPE gachaType = gachapair.GetGachaType();
		if (IsFloatingChest)
		{
			if (gachaType == GACHATYPE.Gold || gachaType == GACHATYPE.PotionSuperior || gachaType == GACHATYPE.PotionMinor || gachaType == GACHATYPE.PotionMajor || gachaType == GACHATYPE.PotionAmbrosia)
			{
				result = ((!IsWhite) ? new Rectangle(894, 759, 50, 34) : new Rectangle(894, 724, 50, 34));
			}
			if (gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.WeaponOrHero || gachaType == GACHATYPE.Hero)
			{
				result = ((!IsWhite) ? new Rectangle(894, 684, 66, 39) : new Rectangle(894, 644, 66, 39));
			}
			if (gachaType == GACHATYPE.Resource)
			{
				result = ((!IsWhite) ? new Rectangle(961, 679, 50, 34) : new Rectangle(961, 644, 50, 34));
			}
		}
		else
		{
			if (gachaType == GACHATYPE.Gold)
			{
				result = ((!IsWhite) ? new Rectangle(901, 609, 50, 34) : new Rectangle(901, 574, 50, 34));
				if (IsSmallRect)
				{
					result = new Rectangle(745, 321, 16, 16);
				}
			}
			if (gachaType == GACHATYPE.PotionSuperior || gachaType == GACHATYPE.PotionMinor || gachaType == GACHATYPE.PotionMajor || gachaType == GACHATYPE.PotionAmbrosia)
			{
				result = ((!IsWhite) ? new Rectangle(843, 742, 50, 34) : new Rectangle(843, 707, 50, 34));
			}
			if (gachaType == GACHATYPE.Resource)
			{
				if (gachapair.loottype == LootType.Wood)
				{
					result = ((!IsWhite) ? new Rectangle(843, 672, 50, 34) : new Rectangle(843, 637, 50, 34));
					if (IsSmallRect)
					{
						result = new Rectangle(711, 321, 16, 16);
					}
				}
				if (gachapair.loottype == LootType.Cloth)
				{
					result = ((!IsWhite) ? new Rectangle(952, 609, 50, 34) : new Rectangle(952, 574, 50, 34));
					if (IsSmallRect)
					{
						result = new Rectangle(728, 321, 16, 16);
					}
				}
				if (gachapair.loottype == LootType.Nails)
				{
					result = ((!IsWhite) ? new Rectangle(961, 749, 50, 34) : new Rectangle(961, 714, 50, 34));
					if (IsSmallRect)
					{
						result = new Rectangle(694, 321, 16, 16);
					}
				}
				if (gachapair.loottype == LootType.Rope)
				{
					result = ((!IsWhite) ? new Rectangle(790, 756, 52, 34) : new Rectangle(790, 721, 52, 34));
					if (IsSmallRect)
					{
						result = new Rectangle(677, 321, 16, 16);
					}
				}
			}
			if (gachaType == GACHATYPE.WeaponOrHero)
			{
				result = new Rectangle(737, 761, 52, 39);
			}
			if (gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.RareWeapon)
			{
				result = ((!IsWhite) ? new Rectangle(737, 761, 52, 39) : new Rectangle(737, 721, 52, 39));
			}
			if (gachaType == GACHATYPE.Hero)
			{
				result = ((!IsWhite) ? new Rectangle(958, 824, 66, 39) : new Rectangle(958, 784, 66, 39));
			}
			if (gachaType == GACHATYPE.PremiumCurrency)
			{
				result = ((!IsWhite) ? new Rectangle(907, 829, 50, 34) : new Rectangle(907, 794, 50, 34));
			}
			if (gachaType == GACHATYPE.PetToken)
			{
				result = ((!IsWhite) ? new Rectangle(907, 829, 50, 34) : new Rectangle(907, 794, 50, 34));
			}
			if (gachaType != GACHATYPE.PotionSuperior)
			{
			}
		}
		return result;
	}
}
