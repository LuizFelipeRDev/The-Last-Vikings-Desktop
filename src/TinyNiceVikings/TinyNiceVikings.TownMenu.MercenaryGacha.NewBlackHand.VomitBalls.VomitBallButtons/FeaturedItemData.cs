using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class FeaturedItemData
{
	internal static Rectangle GetItemsRectangle(GachaPair gachapair, ref bool WillCycle, Player player, ref int LastChoice, ref Texture2D texturetodraw)
	{
		GACHATYPE gachaType = gachapair.GetGachaType();
		if (gachaType == GACHATYPE.WeaponOrHero)
		{
		}
		Rectangle result = new Rectangle(0, 0, 100, 100);
		if (gachaType == GACHATYPE.Gold || gachaType == GACHATYPE.PotionAmbrosia || gachaType == GACHATYPE.PotionMajor || gachaType == GACHATYPE.PotionMinor || gachaType == GACHATYPE.PotionSuperior)
		{
			WillCycle = false;
			result = ItemGFX.BagOfoldRectangle;
			texturetodraw = AssetContainer.UISheet;
		}
		else if (gachaType == GACHATYPE.Hero || gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.RareWeapon || gachaType == GACHATYPE.WeaponOrHero)
		{
			if (Game1.Rnd.Next(0, 3) == 0)
			{
				int num = LastChoice;
				bool flag = true;
				int num2 = 0;
				while (flag)
				{
					RarityDropType raritytype = RarityDropType.Normal;
					num = (int)HeroGachaList.getHeroFromRareGachaList(RarityDropType.Rare, ref raritytype);
					if (num != LastChoice || num2 > 25)
					{
						Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
						result = HeroData.GetHeroPortraitRectangle((HEROTYPE)num, ref DrawWithThisTexture);
						LastChoice = num;
						texturetodraw = DrawWithThisTexture;
						flag = false;
					}
					num2++;
				}
			}
			else
			{
				int num3 = LastChoice;
				bool flag2 = true;
				int num4 = 0;
				while (flag2)
				{
					RarityDropType raritytype2 = RarityDropType.Normal;
					num3 = (int)WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.Rare, ref raritytype2);
					if (num3 != LastChoice || num4 > 25)
					{
						result = WeaponData.GetWeaponRect((Weapon)num3);
						LastChoice = num3;
						texturetodraw = AssetContainer.SpriteSheet2;
						flag2 = false;
					}
					num4++;
				}
			}
		}
		else if (gachaType == GACHATYPE.Resource)
		{
			int num5 = LastChoice;
			bool flag3 = true;
			int num6 = 0;
			while (flag3)
			{
				num5 = Game1.Rnd.Next(0, 4);
				if (num5 != LastChoice || num6 > 25)
				{
					switch (num5)
					{
					case 0:
						result = GashaponData.GetDrawRectForGashapon(LootType.Wood);
						flag3 = false;
						break;
					case 1:
						result = GashaponData.GetDrawRectForGashapon(LootType.Nails);
						flag3 = false;
						break;
					case 2:
						result = GashaponData.GetDrawRectForGashapon(LootType.Rope);
						flag3 = false;
						break;
					case 3:
						result = GashaponData.GetDrawRectForGashapon(LootType.Cloth);
						flag3 = false;
						break;
					}
					LastChoice = num5;
					texturetodraw = AssetContainer.UISheet;
				}
				num6++;
			}
		}
		return result;
	}
}
