using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class SuccessRateDisplay : GameObject
{
	private Vector2 PERCENTAGE_OFFSET = new Vector2(145f, 25f);

	public int successRate = 0;

	private MiniWeaponPanel[] weaponPanel;

	public SuccessRateDisplay(Weapon weapon, int initialSuccessRate = 20)
	{
		scale = SceneData.PixelScale;
		PERCENTAGE_OFFSET.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		successRate = initialSuccessRate;
		weaponPanel = new MiniWeaponPanel[2]
		{
			new MiniWeaponPanel(weapon),
			new MiniWeaponPanel(weapon)
		};
		weaponPanel[0].vLocation.X -= 115f;
		weaponPanel[0].vLocation.Y += 7f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		weaponPanel[1].vLocation.X -= 145f;
	}

	public void DrawSuccessRateDisplay(SpriteBatch pointspritebatch, Vector2 offset)
	{
		for (int num = weaponPanel.Length - 1; num >= 0; num--)
		{
			weaponPanel[num].DrawWeaponPanel(pointspritebatch, vLocation + offset);
		}
		TextFunctions.DrawTextWithDropShadow(Localization.GetText(1398), SceneData.PixelScale, vLocation + offset, CommonData.FrameTextOrangeColor, 1f, CommonData.FrameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(successRate + "%", SceneData.PixelScale * 4f, vLocation + offset + PERCENTAGE_OFFSET, Color.White, 1f, CommonData.FrameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}
