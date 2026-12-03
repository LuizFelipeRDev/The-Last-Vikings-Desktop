using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.owls;

internal class Owl : AnimatedGameObject
{
	public Owl()
	{
		DrawRect = new Rectangle(189, 89, 31, 28);
		scale = SceneData.PixelScale;
		DrawOrigin = new Vector2(4f, 19f);
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
	}

	public void StartFlying()
	{
		DrawRect = new Rectangle(189, 89, 31, 28);
		DrawOrigin = new Vector2(4f, 19f);
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
	}

	public void StartHover()
	{
		DrawRect = new Rectangle(194, 118, 32, 28);
		DrawOrigin = new Vector2(9f, 17f);
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
	}

	public void UpdateOwl(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
	}

	public void DrawOwl(SpriteBatch pointspritebatch, Vector2 LocationToDrawBeak)
	{
		vLocation = LocationToDrawBeak;
		Draw(pointspritebatch, AssetContainer.UISheet);
	}
}
