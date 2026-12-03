using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class MaxButton : UITextButton
{
	public MaxButton()
		: base("max", 0.5f)
	{
		buttonFrame.scale = 2f;
	}

	public void UpdateMaxButton(float DeltaTime, Player player, Vector2 offset, ref int goldAmt, ref int SuccessRate)
	{
		if (bActive)
		{
			int itemCount = player.inventory.GetItemCount(LootType.Gold);
			TouchInput touchinput = player.player.touchinput;
			if (touchinput.MultiTouchTouchLocations[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, offset + vLocation, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.MultiTouchTouchLocations[0]))
			{
				SuccessRate = WeaponMergePercentages.MergeMaxSuccessRate;
				goldAmt = WeaponMergePercentages.GetCostForThisPercent(SuccessRate);
			}
			bActive = SuccessRate < WeaponMergePercentages.MergeMaxSuccessRate;
		}
	}
}
