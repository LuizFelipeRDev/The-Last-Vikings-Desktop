using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.ShortCuts;

internal class ShortCutData
{
	internal static Rectangle GetShortCutRect(SHORTCUT shortcuttype, out Texture2D textureforicon)
	{
		textureforicon = AssetContainer.UISheet;
		Rectangle result = new Rectangle(0, 0, 1000, 10000);
		switch (shortcuttype)
		{
		case SHORTCUT.BuySeat:
			result = new Rectangle(421, 297, 59, 59);
			break;
		case SHORTCUT.BuyBoat:
			result = new Rectangle(116, 806, 59, 59);
			break;
		case SHORTCUT.NewWeapon:
			result = new Rectangle(481, 297, 59, 59);
			break;
		case SHORTCUT.UpgradeWeapon:
			result = new Rectangle(421, 357, 59, 59);
			break;
		case SHORTCUT.NewHero:
			result = new Rectangle(481, 357, 59, 59);
			break;
		case SHORTCUT.UpgradeHero:
			result = new Rectangle(541, 378, 59, 59);
			break;
		case SHORTCUT.WeaponFix:
			result = new Rectangle(541, 438, 59, 59);
			break;
		case SHORTCUT.IAP_Sale:
			result = new Rectangle(421, 417, 59, 59);
			break;
		case SHORTCUT.TunnelOfTime:
			result = new Rectangle(481, 417, 59, 59);
			break;
		case SHORTCUT.UpgradeRecruits:
			result = new Rectangle(0, 906, 59, 59);
			break;
		case SHORTCUT.NoMoreRecruits:
			result = new Rectangle(60, 906, 59, 59);
			break;
		case SHORTCUT.Nomad_Gift:
			result = new Rectangle(697, 563, 59, 59);
			textureforicon = AssetContainer.UISheetThree;
			break;
		case SHORTCUT.Nomad_IAP:
			result = new Rectangle(757, 563, 59, 59);
			textureforicon = AssetContainer.UISheetThree;
			break;
		case SHORTCUT.Nomad_MonsterBox:
			result = new Rectangle(817, 563, 59, 59);
			textureforicon = AssetContainer.UISheetThree;
			break;
		case SHORTCUT.DailyCheckIn:
			result = new Rectangle(637, 563, 59, 59);
			textureforicon = AssetContainer.UISheetThree;
			break;
		}
		return result;
	}
}
