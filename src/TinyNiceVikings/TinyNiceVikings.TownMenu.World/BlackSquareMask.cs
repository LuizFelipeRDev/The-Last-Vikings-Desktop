using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World;

internal class BlackSquareMask : GameObject
{
	private Vector2 vScale;

	public BlackSquareMask()
	{
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
	}

	public void UpdateBlackSquareMask()
	{
		Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(new Vector2(0f, 18f * SceneData.PixelScale));
		if (vector.Y < Sengine.ReferenceScreenRes.Y)
		{
			bActive = true;
			vLocation.Y = vector.Y;
			if (vLocation.Y < 0f)
			{
				vLocation.Y = 0f;
			}
			vScale = new Vector2(1024f, Sengine.ReferenceScreenRes.Y + 5f - vLocation.Y);
		}
		else
		{
			bActive = false;
		}
	}

	public void DrawBlackSquareMask(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, vScale);
		}
	}
}
