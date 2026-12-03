using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class DarkeBar : GameObject
{
	private Vector2 vScale;

	private bool LerpingOn;

	private bool LerpingOff;

	public bool Active;

	private bool MultiplySpeed;

	public DarkeBar()
	{
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(1024f, 250f);
		vLocation = new Vector2(1024f, 200f);
		LerpingOn = true;
		SetAlpha(AlphaTargetOnly: false, 1f, 0f, 0.7f);
		SetAllColours(0f, 0f, 0f);
		DrawOrigin = new Vector2(0f, 0.5f);
		LerpingOff = false;
		Active = true;
	}

	public void LerpOff(bool _MultiplySpeed = false)
	{
		MultiplySpeed = _MultiplySpeed;
		LerpingOff = true;
	}

	public void UpdateDarkeBar(float DeltaTime, ref int PhaseOfIntro)
	{
		if (!Active)
		{
			return;
		}
		UpdateColours(DeltaTime);
		float num = 0f;
		if (LerpingOff)
		{
			num = -1024f;
		}
		if (MultiplySpeed)
		{
			DeltaTime *= 3f;
		}
		if ((!LerpingOn && !LerpingOff) || !(vLocation.X > num))
		{
			return;
		}
		vLocation.X -= DeltaTime * 1924f;
		if (!(vLocation.X <= num))
		{
			return;
		}
		vLocation.X = num;
		if (LerpingOn)
		{
			LerpingOn = false;
			if (PhaseOfIntro == 0)
			{
				PhaseOfIntro = 1;
			}
		}
		else if (LerpingOff)
		{
			Active = false;
		}
	}

	public void DrawDarkeBar(SpriteBatch pointspritebatch, Vector2 ExtraOffset, bool ExtraBig = false)
	{
		if (Active)
		{
			if (ExtraBig)
			{
				ExtraOffset.Y += 130f * Sengine.UltraWideSreenUpwardsMultiplier;
				ExtraOffset.Y -= 130f;
				Draw(pointspritebatch, AssetContainer.SpriteSheet, ExtraOffset, vScale * new Vector2(1f, Sengine.UltraWideSreenUpwardsMultiplier));
			}
			else
			{
				Draw(pointspritebatch, AssetContainer.SpriteSheet, ExtraOffset, vScale);
			}
		}
	}
}
