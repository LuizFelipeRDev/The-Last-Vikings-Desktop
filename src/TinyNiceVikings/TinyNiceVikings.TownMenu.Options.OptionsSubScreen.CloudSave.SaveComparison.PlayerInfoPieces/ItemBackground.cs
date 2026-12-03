using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class ItemBackground : GameObject
{
	private Vector2 vScale;

	private bool IsLeft;

	public ItemBackground(bool _IsLeft)
	{
		IsLeft = _IsLeft;
		vScale = new Vector2(500f, 600f);
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		SetAllColours(ColourData.StandardDarkBGCenter);
		vLocation = new Vector2(256f, Sengine.ReferenceScreenRes.Y * 0.5f);
		if (IsLeft)
		{
			vLocation.X += 1.5f;
		}
		else
		{
			vLocation.X -= 1.5f;
		}
		fAlpha = 0.6f;
	}

	public void DrawItemBackground(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Offset.Y = 0f;
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
