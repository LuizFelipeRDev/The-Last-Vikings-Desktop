using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LevelUpView.Effects;

internal class LightningPiece : GameObject
{
	private float DelayTimer;

	public LightningPiece(bool LeftToRight, ref Vector2 NextPosition)
	{
		vLocation = NextPosition;
		DrawRect = LightningPieceData.getLightningPiece(LeftToRight, ref DrawOrigin, ref NextPosition);
		scale = SceneData.PixelScale;
		NextPosition *= scale;
		NextPosition += vLocation;
		bActive = false;
	}

	public void SetLightningPiecDelay(int Index)
	{
		DelayTimer = (float)Index * 0.01f;
		bActive = false;
	}

	public void UpdateLightning(float DeltaTime)
	{
		if (!bActive)
		{
			DelayTimer -= DeltaTime;
			if (DelayTimer < 0f)
			{
				bActive = true;
			}
		}
	}

	public void DrawLightningPiece(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		}
	}
}
