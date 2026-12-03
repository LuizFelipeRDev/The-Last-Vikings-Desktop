using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Vallhalla.ValhallaData;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class vFloor : GameObject
{
	private GameObject BasMask;

	private Vector2 BaseMaskvScale;

	public vFloor()
	{
		scale = 2f;
		DrawRect = ValahallaData.GetGroundRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height - 18;
		BasMask = new GameObject();
		BasMask.DrawRect = Game1.WHitePixelRect;
		BasMask.bActive = false;
		BasMask.SetAllColours(0f, 0f, 0f);
	}

	public void UpdatevFloor()
	{
		BasMask.bActive = false;
		BaseMaskvScale = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
		if (BaseMaskvScale.Y < Sengine.ReferenceScreenRes.Y)
		{
			BasMask.vLocation.Y = BaseMaskvScale.Y + 2f;
			BaseMaskvScale = new Vector2(Sengine.ReferenceScreenRes.X, Sengine.ReferenceScreenRes.Y - BaseMaskvScale.Y);
			BasMask.bActive = true;
		}
	}

	public void DrawvFloor(SpriteBatch pointspritebatch)
	{
		if (BasMask.bActive)
		{
			BasMask.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, BaseMaskvScale);
		}
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
	}
}
