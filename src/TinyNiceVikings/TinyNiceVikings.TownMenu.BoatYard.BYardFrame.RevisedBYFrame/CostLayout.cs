using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.AlchemistTopUp;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.NewBoatReveal;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class CostLayout
{
	public SetOrBoatChecker seatorboatcost;

	private ViewContainer viewcontainer;

	private TapReminder tapper;

	private Vector2 TapperPos;

	private AlchemistTopUpButton alchemisttopupbutton;

	public CostLayout(Player player, Vector2 FrameTop)
	{
		seatorboatcost = new SetOrBoatChecker();
		seatorboatcost.CheckSeatOrBoatAvailabilityAndCost(player);
		float xShift = 0f;
		viewcontainer = new ViewContainer(player, seatorboatcost, FrameTop, xShift);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
		{
			tapper = new TapReminder(_IsHold: false, _IsSideWays: true);
			TapperPos = new Vector2(810f, FrameTop.Y + 250f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			TapperPos.Y += 30f;
			if (player.inventory.Gipc() < 12 && !AlchemistTopUpButton.MadePurchase)
			{
				player.inventory.Gipc(12 - player.inventory.Gipc(), PCSource.StartOfGame);
			}
		}
		LocationOfSpend thisButtonBuySource = LocationOfSpend.BoatSeat;
		if (seatorboatcost.CurrentBoatAtMaxSeats)
		{
			thisButtonBuySource = LocationOfSpend.NewBoat;
		}
		alchemisttopupbutton = new AlchemistTopUpButton(player, seatorboatcost.costforThing, thisButtonBuySource);
		alchemisttopupbutton.vLocation = viewcontainer.buylayout.resourcepurchaser.icons[2].vLocation;
		alchemisttopupbutton.vLocation += viewcontainer.buylayout.resourcepurchaser.vLocation;
		alchemisttopupbutton.vLocation.X = 512f;
		alchemisttopupbutton.vLocation.X += 200f;
		alchemisttopupbutton.vLocation.Y += 130f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void AddKeyboardFocusTargets(Vector2 Offset, List<KeyboardFocusTarget> targets)
	{
		alchemisttopupbutton.AddKeyboardFocusTarget(Offset, targets);
	}

	public bool UpdateCostLayout(Vector2 Offset, float DeltaTime, Player player)
	{
		bool Pressed = alchemisttopupbutton.UpdateAlchemistTopUpButton(player, DeltaTime, Offset);
		viewcontainer.UpdateViewContainer(DeltaTime, player, Offset);
		if (Pressed)
		{
			TryToBuy(player, ref Pressed);
		}
		if (tapper != null)
		{
			tapper.UpdateSCreenSpaceTapReminder(DeltaTime, TapperPos + Offset);
		}
		return Pressed;
	}

	private void TryToBuy(Player player, ref bool Pressed)
	{
		if (seatorboatcost.AllBoatsPurchased && seatorboatcost.CurrentBoatAtMaxSeats)
		{
			Pressed = false;
		}
		if (!seatorboatcost.CurrentBoatAtMaxSeats)
		{
			if (!viewcontainer.buylayout.resourcepurchaser.CanAfford)
			{
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotAffordBoatSeat);
				Pressed = false;
				Gpgs_GeneralMetrics.PlayerattemptedToBuyBoatSeatWithNotEnoughMoney();
			}
			else
			{
				bool flag = TryToBuySeat.TryToBuySeatNow(player, player.GetMostRecentlySelectedBoatData().ThisBoatType);
				SwitchtoBuy(WasSeat: true);
			}
		}
		else if (!seatorboatcost.AllBoatsPurchased && !seatorboatcost.NextBoatHasBeenUnlcokedThroughtGuardian)
		{
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.BoatNotUnlockedForPurchase);
			Pressed = false;
		}
		else if (!viewcontainer.buylayout.resourcepurchaser.CanAfford)
		{
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotAffordBoat);
			Pressed = false;
			Gpgs_GeneralMetrics.PlayerattemptedToBuyBoatWithNotEnoughMoney();
		}
		else
		{
			player.boatdatamanager.UnlockNewBoat(seatorboatcost.nextboattype, player);
			SwitchtoBuy(WasSeat: false);
		}
	}

	private void SwitchtoBuy(bool WasSeat)
	{
		NewBoatRevealManager.BoatSeatWasPurchased = WasSeat;
		NewBoatRevealManager.newBoatWasPurchased = !WasSeat;
		if (!Game1.screenfade.FadeActive)
		{
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.BoatRevalSetUp;
		}
	}

	public void DrawCostLayout(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		viewcontainer.DrawViewContainer(pointspritebatch, Offset);
		alchemisttopupbutton.DrawAlchemistTopUpButton(pointspritebatch, Offset);
		if (tapper != null)
		{
			tapper.DrawTapReminder(pointspritebatch);
		}
	}
}
