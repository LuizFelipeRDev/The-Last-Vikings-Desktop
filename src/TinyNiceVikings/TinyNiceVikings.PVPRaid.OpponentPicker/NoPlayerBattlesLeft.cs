using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.OpponentPicker;

internal class NoPlayerBattlesLeft : GameObject
{
	private string TextToDraw;

	public NoPlayerBattlesLeft()
	{
		SetAllColours(ColourData.GoldTextColour);
		TextToDraw = "ONLY ONE FRIEND BATTLE PER CHARGE";
	}

	public void DrawNoPlayerTunrms(Vector2 Position, SpriteBatch pointspritebatrch)
	{
		TextFunctions.DrawJustifiedText("ONLY ONE", AssetContainer.TextScaleFour, Position + vLocation + new Vector2(0f, -40f), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatrch);
		TextFunctions.DrawJustifiedText("FRIEND BATTLE", AssetContainer.TextScaleFour, Position + vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatrch);
		TextFunctions.DrawJustifiedText("PER SESSION", AssetContainer.TextScaleFour, Position + vLocation + new Vector2(0f, 40f), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatrch);
	}
}
