using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.SplashScreen;

internal class SplashLogo : GameObject
{
	public SplashLogo()
	{
		DrawRect = new Rectangle(117, 0, 53, 14);
		SetAllColours(0f, 0f, 0f);
		scale = 12f;
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
		vLocation.X += 6f;
		SetDrawOriginToCentre();
	}

	public void DrawSplashLogo(SpriteBatch pointspritebatch, Texture2D SriteSheet)
	{
		Draw(pointspritebatch, SriteSheet);
	}
}
