using Microsoft.Xna.Framework;
using SEngine.Objects;

namespace TinyNiceVikings.Boats;

internal class BoatOscillator
{
	private DualSinOscillator oscillator;

	public Vector2 BoatOffset;

	public BoatOscillator()
	{
		oscillator = new DualSinOscillator((float)Game1.Rnd.Next(10, 30) * 0.01f, (float)Game1.Rnd.Next(25, 45) * 0.01f, 4f, 2f);
	}

	public void UpdateBoatOscillator(float DeltaTime)
	{
		oscillator.UpdateDualSinOscillator(DeltaTime);
		BoatOffset = new Vector2(oscillator.CurrentOffset.X, oscillator.CurrentOffset.Y);
	}
}
