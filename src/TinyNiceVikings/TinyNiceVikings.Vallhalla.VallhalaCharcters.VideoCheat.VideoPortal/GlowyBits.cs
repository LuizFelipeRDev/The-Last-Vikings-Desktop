using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

internal class GlowyBits : GameObject
{
	private DualSinOscillator smalloscilator;

	private DualSinOscillator BigOscillator;

	private Vector2 Anchor;

	public GlowyBits()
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
		Anchor = new Vector2(Game1.Rnd.Next(-25, 25), Game1.Rnd.Next(-25, 25));
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		smalloscilator = new DualSinOscillator((float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
		BigOscillator = new DualSinOscillator((float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(2, 10) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
	}

	public void UpdateGlowyBits(float DeltaTime)
	{
		smalloscilator.UpdateDualSinOscillator(DeltaTime);
		BigOscillator.UpdateDualSinOscillator(DeltaTime);
	}

	public void DrawGlowyBits(SpriteBatch pointspritebatch, Vector2 Position, Vector2 EntireWidth)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Position + Anchor + smalloscilator.CurrentOffset + BigOscillator.CurrentOffset, scale * EntireWidth);
	}
}
