using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class ForgeSky : GameObject
{
	private Vector2 vScale;

	public ForgeSky()
	{
		DrawRect = new Rectangle(0, 594, 1, 512);
		vScale = new Vector2(Sengine.ReferenceScreenRes.X / (float)DrawRect.Width, Sengine.ReferenceScreenRes.Y / (float)DrawRect.Height);
		DrawOrigin.X = 0.5f;
		vLocation.X = 512f;
	}

	public void DrawForgeSky(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheetTwo, Vector2.Zero, vScale);
	}
}
