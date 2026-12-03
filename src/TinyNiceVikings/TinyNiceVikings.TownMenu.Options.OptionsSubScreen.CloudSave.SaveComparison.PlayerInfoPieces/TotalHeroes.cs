using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class TotalHeroes : GameObject
{
	private string TextZero;

	private string TextTwo;

	public TotalHeroes(Player player)
	{
		int num = 0;
		for (int i = 0; i < player.herostatusinfo.herostatuses.Length; i++)
		{
			if (player.herostatusinfo.herostatuses[i].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
			{
				num++;
			}
		}
		TextZero = Localization.GetText(1735) + num;
		int num2 = 0;
		for (int j = 0; j < player.inventory.weaponsInventory.WeaponInventoryStatus.Length; j++)
		{
			if (player.inventory.weaponsInventory.WeaponInventoryStatus[j].NumberHeldInReserve >= 0)
			{
				num2++;
			}
		}
		TextTwo = Localization.GetText(1736) + num2;
		vLocation.X = 45f;
		scale = AssetContainer.TextBoxTextSize;
		SetAllColours(ColourData.GoldTextColour);
	}

	public void DrawTotalHeroes(ref Vector2 Offset, SpriteBatch pointspritebatch)
	{
		float num = 30f;
		TextFunctions.DrawTextWithDropShadow(TextZero, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += num;
		TextFunctions.DrawTextWithDropShadow(TextTwo, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += num;
	}
}
