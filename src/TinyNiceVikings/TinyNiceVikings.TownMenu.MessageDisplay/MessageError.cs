using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class MessageError : GameObject
{
	private string TextTowrite;

	public MessageError(string ErrorSTring)
	{
		SetAllColours(ColourData.MainRed);
		scale = AssetContainer.TextScaleFive;
		vLocation = new Vector2(512f, 250f);
		TextTowrite = ErrorSTring;
	}

	public void UpdateMessageError(float DeltaTime)
	{
		AlphaCycle(1f, 1f, 0.7f);
		ColourCycle(0.5f, ColourData.MainRed.X, ColourData.MainRed.Y, ColourData.MainRed.Z, ColourData.DarkRed.X, ColourData.DarkRed.Y, ColourData.DarkRed.Z);
		UpdateColours(DeltaTime);
	}

	public void DrawMessageError(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(TextTowrite, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
