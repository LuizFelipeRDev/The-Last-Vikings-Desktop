using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class BouncingArrowManager
{
	private BouncingArrow bouncingarrow;

	public BouncingArrowManager()
	{
		bouncingarrow = new BouncingArrow();
	}

	public void Activate()
	{
	}

	public void UpdateBouncingArrowManager(float DeltaTime)
	{
		bouncingarrow.UpdateBouncingArrow(DeltaTime);
	}

	public void DrawBouncingArrowManager(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha)
	{
		bouncingarrow.DrawBouncingArrow(pointspritebatch, CenterOfBox, BoxAlpha, IsSideWays: false);
	}
}
