using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.Buttons;

internal class BuyBoatButton
{
	public GenericBuyText buytext;

	public Vector2 ButtonLocation;

	private LootList BoatCost;

	public bool HasNotUnlockedBoatYet;

	private BoatType nextboattype;

	private bool AllBoatsPurchased;

	public BuyBoatButton(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		CostInfo nextBoatCosts = BoatCosts.GetNextBoatCosts(mostRecentlySelectedBoatData, out nextboattype);
		BoatCost = nextBoatCosts.GetAsLootList();
		buytext = new GenericBuyText(BoatCost, player);
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType);
		if (mostRecentlySelectedBoatData.SeatsBuilt < maximumSeatsForThisBoat)
		{
			buytext.SetToLocked();
			HasNotUnlockedBoatYet = true;
		}
		if (mostRecentlySelectedBoatData.ThisBoatType < BoatType.Count && !player.boatdatamanager.playerboatdata[(int)(mostRecentlySelectedBoatData.ThisBoatType + 1)].IsAvailableForPurchase)
		{
			buytext.SetToLocked();
			HasNotUnlockedBoatYet = true;
		}
		ButtonLocation = new Vector2(340f, Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight);
		ButtonLocation.Y -= 345f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		CheckAllBoatsPurchased(player);
	}

	public void CheckAllBoatsPurchased(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		BoatType nextBoatUnlocked = BoatData.GetNextBoatUnlocked(mostRecentlySelectedBoatData.ThisBoatType);
		if (nextBoatUnlocked == BoatType.Count)
		{
			AllBoatsPurchased = true;
			buytext.SetToMax();
		}
	}

	public bool UpdateBuyBoatButton(float DeltaTime, Player player, TouchInput touchinput, Vector2 Offset)
	{
		bool flag = false;
		buytext.UpdateGenericBuyText(DeltaTime, player);
		if (Offset == Vector2.Zero && touchinput.ReleaseTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + ButtonLocation + new Vector2(0f, -40f), SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y, 38f, 38f, touchinput.ReleaseTapArray[0]))
		{
			flag = true;
		}
		if (flag)
		{
			touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			if (AllBoatsPurchased)
			{
				flag = false;
			}
			else if (HasNotUnlockedBoatYet)
			{
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.BoatNotUnlockedForPurchase);
				flag = false;
			}
			else if (!buytext.CanAfford)
			{
				Gpgs_GeneralMetrics.PlayerattemptedToBuyBoatWithNotEnoughMoney();
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotAffordBoat, BoatCost);
				flag = false;
			}
			else
			{
				player.boatdatamanager.UnlockNewBoat(nextboattype, player);
			}
		}
		return flag;
	}

	public void DrawBuyBoatButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buytext.DrawBuyText(pointspritebatch, Offset + ButtonLocation);
	}
}
