using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class ButtonGlowForReadyPower : GameObject
{
	public ButtonGlowForReadyPower()
	{
		DrawRect = new Rectangle(614, 178, 23, 23);
		SetDrawOriginToCentre();
		scale = 3.5f;
		SetAllColours(1f, 0.8f, 0f);
	}

	public void UpdateButtonGlowForReadyPower(float DeltaTime)
	{
		AlphaCycle(1f, 1f, 0.7f);
		UpdateColours(DeltaTime);
	}

	public void DrawButtonGlowForReadyPower(SpriteBatch pointspritebatch, Vector2 Offset, bool IsOnTop = false)
	{
		float num = 1f;
		if (IsOnTop)
		{
			num = 0.6f;
		}
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, scale, 0f, DrawInToRectangle: true, DrawRect, fAlpha * num, GetColour());
	}
}
