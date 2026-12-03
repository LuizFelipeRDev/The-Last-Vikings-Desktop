using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu;

internal class BuySeatButton
{
	public GenericBuyText buytext;

	public Vector2 ButtonLocation;

	private LootList CurrentCostForSeat;

	public BuySeatButton(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		CurrentCostForSeat = EconomyData.GetCostForBoatSeat(mostRecentlySelectedBoatData.ThisBoatType);
		buytext = new GenericBuyText(CurrentCostForSeat, player);
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType);
		CheckMaxSeats(player);
		ButtonLocation = new Vector2(340f, Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight);
		ButtonLocation.Y -= 209f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void CheckMaxSeats(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType);
		if (mostRecentlySelectedBoatData.SeatsBuilt >= maximumSeatsForThisBoat)
		{
			buytext.SetToMax();
		}
	}

	public bool UpdateBuySeatButton(float DeltaTime, Player player, TouchInput touchinput, Vector2 Offset)
	{
		bool result = false;
		if (Offset == Vector2.Zero && touchinput.ReleaseTapArray[0].X > 0f && !Game1.screenfade.FadeActive && MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + ButtonLocation + new Vector2(0f, -40f), SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y, 38f, 38f, touchinput.ReleaseTapArray[0]))
		{
			if (buytext.CanAfford)
			{
				ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.COIN, touchinput.ReleaseTapArray[0]);
				PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
				bool flag = TryToBuySeat.TryToBuySeatNow(player, mostRecentlySelectedBoatData.ThisBoatType);
				result = true;
				if (flag)
				{
					player.stats.BuyNewSeatIncreaseCount(1);
					if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
					{
						TownTutorialManager.DeactivateTutorial(player);
					}
					buytext.CheckCost(player);
				}
			}
			else
			{
				Gpgs_GeneralMetrics.PlayerattemptedToBuyBoatSeatWithNotEnoughMoney();
				if (buytext.AtMax)
				{
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.BoatSeatsAtMax, CurrentCostForSeat);
				}
				else
				{
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotAffordBoatSeat, CurrentCostForSeat);
				}
			}
			touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			buytext.DoPopScale();
		}
		buytext.UpdateGenericBuyText(DeltaTime, player);
		return result;
	}

	public void DrawSeatButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buytext.DrawBuyText(pointspritebatch, Offset + ButtonLocation);
	}
}
