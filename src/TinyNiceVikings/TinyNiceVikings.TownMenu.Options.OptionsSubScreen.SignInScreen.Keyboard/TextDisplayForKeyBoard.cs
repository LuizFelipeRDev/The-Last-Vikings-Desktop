using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.Keyboard;

internal class TextDisplayForKeyBoard : GameObject
{
	private GameObject FrameThing;

	private Vector2 vScale;

	public TextDisplayForKeyBoard(float TextScale, int MaxCharacters)
	{
		FrameThing = new GameObject();
		FrameThing.DrawRect = Game1.WHitePixelRect;
		FrameThing.SetDrawOriginToCentre();
		FrameThing.vLocation.X = 512f;
		FrameThing.vLocation.Y += 4.5f * TextScale;
		string text = "";
		for (int i = 0; i < MaxCharacters; i++)
		{
			text += "W";
		}
		vScale = SpringFontUtil.MeasureString(text, AssetContainer.RevisedPixelFont) * TextScale;
		vLocation = new Vector2(512f - vScale.X * 0.5f, 0f);
		vScale.X += 5f;
		vScale.Y += 5f;
		scale = TextScale;
		SetAllColours(0f, 0f, 0f);
	}

	public void UpdateTextDisplayForKeyBoard()
	{
	}

	public void DrawTextDisplayForKeyBoard(SpriteBatch pointspritebatch, string CurrentString, Vector2 Offset)
	{
		Offset.Y -= 150f;
		FrameThing.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
		if (!string.IsNullOrEmpty(CurrentString))
		{
			TextFunctions.DrawTextWithDropShadow(CurrentString, scale, Offset + vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
