using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

internal class SpinningCore : GameObject
{
	private float Speed;

	private DualSinOscillator oscillator;

	private DualSinOscillator oscillatorForScale;

	private float BaseScale;

	private float ScaleFluctuation;

	public SpinningCore(int Index)
	{
		DrawRect = TunnelData.GetCenterSpinningVortex();
		SetDrawOriginToCentre();
		Speed = (float)Game1.Rnd.Next(90, 120) * 0.01f;
		oscillator = new DualSinOscillator((float)Game1.Rnd.Next(10, 30) * 0.01f, (float)Game1.Rnd.Next(25, 45) * 0.01f);
		oscillatorForScale = new DualSinOscillator((float)Game1.Rnd.Next(10, 30) * 0.01f, (float)Game1.Rnd.Next(25, 45) * 0.01f);
		Rotation = Game1.Rnd.Next(0, 25);
		SetAlpha(0.4f);
		BaseScale = 2.8f;
		ScaleFluctuation = Game1.Rnd.Next(20, 60);
		ScaleFluctuation *= 0.01f;
		scale = BaseScale;
		if (Index % 2 == 1)
		{
			Speed = 0f - Speed;
		}
	}

	public void UpdateSpinningCore(float DeltaTime)
	{
		Rotation += Speed * DeltaTime;
		oscillator.UpdateDualSinOscillator(DeltaTime);
		oscillatorForScale.UpdateDualSinOscillator(DeltaTime);
		scale = BaseScale + ScaleFluctuation * oscillatorForScale.CurrentOffset.X;
	}

	public void DrawSpinningCore(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset + oscillator.CurrentOffset * new Vector2(5f, 5f));
	}
}
