using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;

internal class SpinnerPiece : GameObject
{
	private float SpawnTimer;

	private float TargetScale;

	private float ScaleLerpSpeed;

	public SpinnerPiece(float _SpawnTimer, float _Scale, float _TargetScale, bool IsThin = true, float _ScaleLerpSpeed_NonLinear_JustMessWithIIt = 0.1f)
	{
		if (IsThin)
		{
			DrawRect = new Rectangle(920, 0, 80, 540);
			SetDrawOriginToCentre();
			DrawOrigin.Y = 500f;
		}
		else
		{
			DrawRect = new Rectangle(720, 0, 200, 360);
			SetDrawOriginToCentre();
			DrawOrigin.Y = 260f;
		}
		bActive = false;
		SpawnTimer = _SpawnTimer;
		TargetScale = _TargetScale;
		scale = _Scale;
		ScaleLerpSpeed = _ScaleLerpSpeed_NonLinear_JustMessWithIIt;
		SetAlpha(0.7f);
	}

	public void UpdateSpinnerPiece(float DeltaTime)
	{
		if (!bActive)
		{
			SpawnTimer -= DeltaTime;
			if (SpawnTimer < 0f)
			{
				bActive = true;
			}
			return;
		}
		AlphaCycle(1f, 0.7f, 0.4f);
		UpdateColours(DeltaTime);
		if (scale != TargetScale)
		{
			float num = Math.Min((TargetScale - scale) * (DeltaTime * ScaleLerpSpeed), 1f);
			scale += num;
			if (Math.Abs(TargetScale - scale) < 0.01f)
			{
				scale = TargetScale;
			}
		}
	}

	public void DrawSpinnerPiece(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		}
	}
}
