using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class WhiteLine : GameObject
{
	private float VerticalScale;

	private bool Deactivating;

	public bool IsFullyExtended;

	private int length;

	public WhiteLine()
	{
		length = 72;
		IsFullyExtended = false;
		bActive = false;
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		DrawOrigin.Y = 1f;
		scale = SceneData.PixelScale;
		SetAllColours(1f, 0f, 0f);
	}

	public void Deactivate()
	{
		Deactivating = true;
		SetAlpha(AlphaTargetOnly: true, 1f, 1f, 0f);
	}

	public void ActivateIcon()
	{
		IsFullyExtended = false;
		Deactivating = false;
		bActive = true;
		VerticalScale = 0f;
		SetAlpha(AlphaTargetOnly: false, 0.3f, 0.6f, 0.6f);
	}

	public void UpdateWhiteLine(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		if (!Deactivating)
		{
			if (VerticalScale < (float)length)
			{
				VerticalScale += DeltaTime * 500f;
				if (VerticalScale > (float)length)
				{
					IsFullyExtended = true;
					VerticalScale = length;
				}
			}
		}
		else if (VerticalScale > 0f)
		{
			VerticalScale -= DeltaTime * 500f;
			if (VerticalScale <= 0f)
			{
				bActive = false;
			}
		}
	}

	public void DrawWhiteLine(SpriteBatch pointspritebatch, Vector2 ParentPoint)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, ParentPoint, new Vector2(scale, VerticalScale));
		}
	}
}
