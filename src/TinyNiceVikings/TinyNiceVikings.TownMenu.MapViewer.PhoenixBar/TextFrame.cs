using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.MapViewer.PhoenixBar;

internal class TextFrame : GameObject
{
	private Vector2 Scale;

	public TextFrame()
	{
		bActive = false;
		Scale = new Vector2(550f, 60f);
		SetAllColours(0f, 0f, 0f);
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		SetAlpha(0.7f);
	}

	public void UpdateTextFrame()
	{
	}

	public void DrawTextFrame(SpriteBatch pointspruitebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Scale = new Vector2(550f, 60f);
			Draw(pointspruitebatch, AssetContainer.SpriteSheet, Offset, Scale);
			TextFunctions.DrawJustifiedText(Localization.GetText(2122), AssetContainer.TextBoxTextSize, Offset + new Vector2(0f, -10f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspruitebatch);
			TextFunctions.DrawJustifiedText(Localization.GetText(2123), AssetContainer.TextBoxTextSize, Offset + new Vector2(0f, 20f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspruitebatch);
		}
	}
}
