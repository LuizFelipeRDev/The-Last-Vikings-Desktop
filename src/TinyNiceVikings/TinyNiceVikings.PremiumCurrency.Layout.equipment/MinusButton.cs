using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class MinusButton : UIImageButton
{
	private const float HOLD_INTERVAL = 0.2f;

	private int minGoldAmt;

	private float holdElapsed;

	private int HoldCounter;

	public MinusButton(int _minGoldAmt)
		: base(new Rectangle(143, 682, 29, 18), AssetContainer.UISheet)
	{
		minGoldAmt = _minGoldAmt;
	}

	public bool UpdateMinusButton(float DeltaTime, Player player, Vector2 offset, ref int goldAmt, ref int SuccessRate)
	{
		bActive = ((goldAmt > minGoldAmt) ? true : false);
		if (!bActive)
		{
			return false;
		}
		bool result = false;
		TouchInput touchinput = player.player.touchinput;
		int itemCount = player.inventory.GetItemCount(LootType.Gold);
		if (touchinput.MultiTouchTouchLocations[0].X >= 0f)
		{
			if (MathStuff.CheckPointCollision(CollisionFromCentre: true, offset + vLocation, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.MultiTouchTouchLocations[0]))
			{
				holdElapsed -= DeltaTime;
				if (holdElapsed < 0f)
				{
					HoldCounter++;
					do
					{
						SuccessRate--;
						goldAmt = WeaponMergePercentages.GetCostForThisPercent(SuccessRate);
						result = true;
						holdElapsed = 0f;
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
					while (itemCount < goldAmt);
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
