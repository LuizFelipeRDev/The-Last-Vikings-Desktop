using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;

internal class MultiSpinnerHolder
{
	private SpinnerManager spinnermanager;

	private SpinnerManager spinnermanagerTwo;

	public MultiSpinnerHolder()
	{
		spinnermanager = new SpinnerManager(Vector2.Zero, Thin: true, 2f, 1.5f, 0.2f, 0.8f);
		spinnermanagerTwo = new SpinnerManager(Vector2.Zero, Thin: false, -0.5f, 3f, 0.3f, 1.2f);
	}

	public void UpdateMultiSpinnerHolder(float DeltaTime)
	{
		spinnermanager.UpdateSpeiinerManager(DeltaTime);
		spinnermanagerTwo.UpdateSpeiinerManager(DeltaTime);
	}

	public void DrawMultiSpinnerHolder(SpriteBatch pointspritebatch, Vector2 Position)
	{
		spinnermanager.DrawSpeiinerManager(pointspritebatch, Position);
		spinnermanagerTwo.DrawSpeiinerManager(pointspritebatch, Position);
	}
}
