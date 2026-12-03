using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class MainFrameForDistance : GameObject
{
	private GameObject Text;

	public MainFrameForDistance()
	{
		DrawRect = new Rectangle(0, 877, 100, 28);
		scale = SceneData.PixelScale;
		Text = new GameObject();
		Text.vLocation = new Vector2(10f, 8f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Text.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void UpdateMainFrameForDistance(Player player)
	{
	}

	public void DrawMainFrameForDistance(SpriteBatch pointsoritebatch, Vector2 Offset)
	{
		Draw(pointsoritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawTextWithDropShadow(Localization.GetText(352), 4f, Text.vLocation + Offset, Text.GetColour(), Text.fAlpha, AssetContainer.PixelFont, pointsoritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
