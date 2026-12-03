using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class Nugget : GameObject
{
	private Vector2 vScale;

	internal static int NumberInAColumn = 4;

	internal static int MaxColumns = 5;

	public Nugget(int TotalNuggets, int ThisNugget)
	{
		if (TotalNuggets > MaxColumns * NumberInAColumn)
		{
			TotalNuggets = MaxColumns * NumberInAColumn;
		}
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		vScale.Y = GetHeightScale(TotalNuggets);
		SetYPosition(TotalNuggets, ThisNugget);
		SetXScaleAndPosition(TotalNuggets, ThisNugget);
		vScale *= 3f;
		SetAlpha(0.2f);
		vScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		vLocation *= 3f;
		vScale.Y -= 2f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	private float GetHeightScale(int TotalNuggets)
	{
		float num = TotalNuggets;
		if (TotalNuggets >= NumberInAColumn)
		{
			num = NumberInAColumn;
		}
		return 17f / num;
	}

	private void SetYPosition(int TotalNuggets, int ThisNugget)
	{
		float num = (float)ThisNugget % (float)NumberInAColumn;
		vLocation.Y = num * (17f / Math.Min((float)TotalNuggets, (float)NumberInAColumn) * Sengine.ScreenRatioUpwardsMultiplier.Y);
		float num2 = Math.Min((float)TotalNuggets, (float)NumberInAColumn);
		vLocation.Y += 17f / num2 * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		vLocation.Y -= 8.5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	private void SetXScaleAndPosition(int TotalNuggets, int ThisNugget)
	{
		float x = 17f;
		int num = TotalNuggets % NumberInAColumn;
		int num2 = ThisNugget % NumberInAColumn;
		int num3 = 1;
		if (TotalNuggets > NumberInAColumn)
		{
			num3 = 2;
		}
		if (TotalNuggets > NumberInAColumn * 2)
		{
			num3 = 3;
		}
		if (TotalNuggets > NumberInAColumn * 3)
		{
			num3 = 4;
		}
		if (TotalNuggets > NumberInAColumn * 3)
		{
			num3 = 5;
		}
		if ((num3 == 2 && num2 < num) || num3 > 2 || (num == 0 && num3 == 2))
		{
			x = 8f;
			if (ThisNugget < NumberInAColumn)
			{
				vLocation.X -= 4.25f;
			}
			else
			{
				vLocation.X += 4.25f;
			}
		}
		if ((num3 == 3 && num2 < num) || (num == 0 && num3 == 3))
		{
			x = 5f;
			if (ThisNugget < NumberInAColumn)
			{
				vLocation.X = -5.6661f;
			}
			else if (ThisNugget < NumberInAColumn * 2)
			{
				vLocation.X = 0f;
			}
			else
			{
				vLocation.X = 5.6666102f;
			}
		}
		if ((num3 == 4 && num2 < num) || (num == 0 && num3 == 4))
		{
			x = 5f;
			if (ThisNugget < NumberInAColumn)
			{
				vLocation.X = -4.25f;
			}
			else if (ThisNugget < NumberInAColumn * 2)
			{
				vLocation.X = 0f;
			}
			else
			{
				vLocation.X = 5.6666102f;
			}
		}
		if ((num3 == 5 && num2 < num) || (num == 0 && num3 == 5))
		{
			x = 15 / num3;
			if (ThisNugget < NumberInAColumn)
			{
				vLocation.X = 17f / (float)num3 * -2f;
			}
			else if (ThisNugget < NumberInAColumn * 2)
			{
				vLocation.X = 17f / (float)num3 * -1f;
			}
			else if (ThisNugget < NumberInAColumn * 3)
			{
				vLocation.X = 0f;
			}
			else if (ThisNugget < NumberInAColumn * 4)
			{
				vLocation.X = 17f / (float)num3 * 1f;
			}
			else
			{
				vLocation.X = 17f / (float)num3 * 2f;
			}
		}
		vScale.X = x;
	}

	public void SetFilledIn(bool IsFilledIn)
	{
		if (IsFilledIn)
		{
			SetAlpha(0.5f);
		}
		else
		{
			SetAlpha(0.2f);
		}
	}

	public void DrawNugget(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
