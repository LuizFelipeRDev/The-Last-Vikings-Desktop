using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.World.MainLayer.Fireflies;

internal class PurpleGlowBalls : GameObject
{
	private DualSinOscillator smalloscilator;

	private DualSinOscillator BigOscillator;

	private Vector2 Anchor;

	public PurpleGlowBalls()
	{
		int num = Game1.Rnd.Next(0, 9);
		if (num == 0 || num == 1)
		{
			DrawRect = new Rectangle(356, 5, 15, 15);
		}
		else if (num == 2)
		{
			DrawRect = new Rectangle(340, 5, 15, 15);
		}
		else
		{
			DrawRect = new Rectangle(328, 5, 11, 11);
		}
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		Anchor = new Vector2(Game1.Rnd.Next(-3400, -3200), Game1.Rnd.Next(-90, 0));
		vLocation = Anchor;
		smalloscilator = new DualSinOscillator((float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
		SetZDepth((float)Game1.Rnd.Next(0, 30) * 0.01f);
		BigOscillator = new DualSinOscillator((float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
	}

	public void UpdatePurpleGlowBalls(float DeltaTime)
	{
		smalloscilator.UpdateDualSinOscillator(DeltaTime);
		BigOscillator.UpdateDualSinOscillator(DeltaTime);
		vLocation = Anchor + smalloscilator.CurrentOffset + BigOscillator.CurrentOffset;
	}

	public void DrawPurpleGlowBalls(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
