using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.Game.Colossus;

internal class SinkingController
{
	private DualSinOscillator oscillator;

	public float SinkHeight;

	private float SinkSpeed;

	private CollosalWater watermanager;

	public SinkingController(GameObject Monster)
	{
		oscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.3f, (float)Game1.Rnd.Next(20, 50) * 0.04f, 2f);
		SinkHeight = Monster.DrawRect.Height;
		float num = 4f;
		SinkSpeed = (float)Monster.DrawRect.Height / num;
		watermanager = new CollosalWater();
	}

	public void UpdateSinkingController(float DeltaTime, ref Vector2 ShakerOffset)
	{
		oscillator.UpdateDualSinOscillator(DeltaTime);
		ShakerOffset = oscillator.CurrentOffset;
		SinkHeight -= DeltaTime * SinkSpeed;
		if (SinkHeight < 0f)
		{
			SinkHeight = 0f;
			watermanager.StopSinking();
		}
		watermanager.UpdateCollosalWater(DeltaTime);
	}

	public void DrawSinkingController(SpriteBatch pointspritebatch, Vector2 MiddlePointOfCollosus)
	{
		watermanager.DrawCollosalWater(pointspritebatch, MiddlePointOfCollosus);
	}
}
