using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class ValSky : GameObject
{
	private Vector2 vScale;

	public ValSky()
	{
		DrawRect = new Rectangle(1023, 0, 1, 512);
		vScale = new Vector2(Sengine.ReferenceScreenRes.X / (float)DrawRect.Width, Sengine.ReferenceScreenRes.Y / (float)DrawRect.Height);
		DrawOrigin.X = 0.5f;
		vLocation.X = 512f;
	}

	public void DrawValSky(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheetTwo, Vector2.Zero, vScale);
	}
}
