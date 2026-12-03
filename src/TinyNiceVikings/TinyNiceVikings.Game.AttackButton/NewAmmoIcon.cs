using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.AttackButton;

internal class NewAmmoIcon : GameObject
{
	private float Timer;

	public NewAmmoIcon()
	{
		scale = SceneData.PixelScale;
		DrawRect = new Rectangle(234, 288, 17, 16);
		SetDrawOriginToCentre();
	}

	public void SetUpNewAmmoIcon(Vector2 Position)
	{
		vLocation = Position;
		SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		Timer = 0.2f;
	}

	public void UpdateNewAmmoIcon(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		if (Timer > 0f)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
			}
		}
	}

	public void DrawNewAmmoIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		scale = SceneData.PixelScale + SceneData.PixelScale * ((1f - fAlpha) * 1.5f);
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
