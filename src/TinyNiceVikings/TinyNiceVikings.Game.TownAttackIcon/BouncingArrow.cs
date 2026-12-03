using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class BouncingArrow : GameObject
{
	private float Timer;

	private float YOffset;

	public BouncingArrow()
	{
		scale = SceneData.PixelScale;
		vLocation = new Vector2(0f, 180f);
		DrawRect = new Rectangle(192, 80, 13, 8);
		SetDrawOriginToCentre();
	}

	public void UpdateBouncingArrow(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		YOffset = SinOscillator.OscillateWithSin(ref Timer, 1f, DeltaTime);
	}

	public void DrawBouncingArrow(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha, bool IsSideWays)
	{
		Draw(Offset: CenterOfBox + ((!IsSideWays) ? new Vector2(0f, YOffset * 10f) : new Vector2(YOffset * 10f, 0f)), spritebatch: pointspritebatch, SpriteToDraw: AssetContainer.UISheet);
	}
}
