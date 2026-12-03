using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class PlusButton : UIImageButton
{
	private const float HOLD_INTERVAL = 0.2f;

	private float holdElapsed;

	private int HoldCounter;

	public PlusButton()
		: base(new Rectangle(78, 715, 29, 18), AssetContainer.UISheet)
	{
	}

	public bool UpdatePlusButton(float DeltaTime, Player player, Vector2 offset, ref int goldAmt, ref int SuccessRate)
	{
		if (!bActive)
		{
			scale -= DeltaTime * 10f;
			if (scale < 0f)
			{
				scale = 0f;
			}
			return false;
		}
		scale += DeltaTime * 10f;
		if (scale > SceneData.PixelScale)
		{
			scale = SceneData.PixelScale;
		}
		bool result = false;
		TouchInput touchinput = player.player.touchinput;
		if (touchinput.MultiTouchTouchLocations[0].X >= 0f && SuccessRate < WeaponMergePercentages.MergeMaxSuccessRate)
		{
			if (MathStuff.CheckPointCollision(CollisionFromCentre: true, offset + vLocation, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.MultiTouchTouchLocations[0]))
			{
				holdElapsed -= DeltaTime;
				if (holdElapsed < 0f)
				{
					HoldCounter++;
					SuccessRate++;
					goldAmt = WeaponMergePercentages.GetCostForThisPercent(SuccessRate);
					holdElapsed = 0f;
					result = true;
					holdElapsed = 0.2f;
					if (HoldCounter > 1)
					{
						holdElapsed *= 0.4f;
					}
					if (HoldCounter > 15)
					{
						holdElapsed *= 0.5f;
					}
					if (HoldCounter > 25)
					{
						holdElapsed *= 0.5f;
					}
				}
			}
			else
			{
				holdElapsed = 0f;
				HoldCounter = 0;
			}
		}
		else
		{
			holdElapsed = 0f;
			HoldCounter = 0;
		}
		return result;
	}
}
