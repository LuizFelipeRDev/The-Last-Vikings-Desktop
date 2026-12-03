using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class PlayerDistanceDisplay : GameObject
{
	public int Distance;

	public PlayerDistanceDisplay()
	{
		scale = 3f;
		vLocation = new Vector2(10f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void UpdatePlayerDistanceDisplay(Player player, float DeltaTime)
	{
		Distance = player.livestats.CurrentDistainceForRun;
	}

	public void DrawPlayerDistanceDisplay(SpriteBatch pointspritebtch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(Distance.ToString() ?? "", scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebtch, DrawWithDropShadow: false, RightJustified: false);
	}
}
