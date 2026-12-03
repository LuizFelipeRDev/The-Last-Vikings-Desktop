using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.Colossus;

internal class Splash : AnimatedGameObject
{
	public Splash(int Index)
	{
		SetAlpha(AlphaTargetOnly: false, (float)Game1.Rnd.Next(3, 10) * 0.1f, 0f, 1f);
		DrawRect = new Rectangle(129, 822, 25, 21);
		SetUpAnimation(DrawRect, 5, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height - 1;
		scale = 3f;
		vLocation.X += Index * Game1.Rnd.Next(DrawRect.Width - 10, DrawRect.Width - 2);
		vLocation.X *= scale;
	}

	public void CollosusSinkDone()
	{
		SetAlpha(AlphaTargetOnly: true, (float)Game1.Rnd.Next(3, 10) * 0.1f, 0f, 0f);
	}

	public void UpdateSplash(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
		UpdateColours(DeltaTime);
	}

	public void DrawSplash(SpriteBatch pointpritebatch, Vector2 MiddlePointOfCollosus)
	{
		WorldOffsetDraw(pointpritebatch, AssetContainer.vikingIslands, vLocation + MiddlePointOfCollosus, scale, 0f);
	}
}
