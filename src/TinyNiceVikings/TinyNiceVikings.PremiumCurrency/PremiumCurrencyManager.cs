using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.PremiumCurrency.Purchase;
using TinyNiceVikings.TownMenu.MessageDisplay;

namespace TinyNiceVikings.PremiumCurrency;

internal class PremiumCurrencyManager
{
	internal static IAPType iaptype;

	internal static bool ActivatePremiumSpendNow = false;

	internal static bool PremiumOverlayactive = false;

	internal static bool IapOnlyStartedExitingThisFrame = false;

	private OverlayFrame overlayframe;

	private BUTTON_RESULT buttonResult;

	public StatusBar statusbar;

	internal static bool HARDBLOCKSTATUSBAR = false;

	internal static bool StartLerpingOffStatusBar = false;

	public PremiumCurrencyManager()
	{
		HARDBLOCKSTATUSBAR = false;
		overlayframe = new OverlayFrame();
		buttonResult = BUTTON_RESULT.NONE;
	}

	internal static void InstantDisable()
	{
		ActivatePremiumSpendNow = false;
		PremiumOverlayactive = false;
		IapOnlyStartedExitingThisFrame = false;
		KeyboardFocusManager.Clear();
	}

	private void ResetButtonResult()
	{
		buttonResult = BUTTON_RESULT.NONE;
	}

	public void UpdatePremiumCurrencyManager(float DeltaTime, Player player)
	{
		if (ActivatePremiumSpendNow && !PremiumOverlayactive)
		{
			PremiumOverlayactive = true;
			overlayframe.ActivateNewFrame(iaptype, player);
			statusbar = new StatusBar(player);
		}
		if (PremiumOverlayactive)
		{
			statusbar.UpdateStatusBar(DeltaTime, player);
			overlayframe.UpdateKeyboardFocus(player);
			if (!overlayframe.Update(DeltaTime, player, ref buttonResult))
			{
				PremiumOverlayactive = false;
				ActivatePremiumSpendNow = false;
				KeyboardFocusManager.Clear();
				if (buttonResult == BUTTON_RESULT.SPEND_PREMIUM_MONEY)
				{
					PremiumCurrencyResult.MakePurchase(iaptype, LayoutSharedData.hacksilverToSpend, player);
					ResetButtonResult();
				}
				else if (buttonResult == BUTTON_RESULT.SENDHSOUL)
				{
					if (player.inventory.SpendHeroSouls(LayoutSharedData.goldToSpend))
					{
						Game1.screenfade.BeginFade(FadeToBlack: true);
						Game1.nextgamestate = GameState.EvolutionSetUp;
						player.herostatusinfo.TryToEvolve(LevelUpViewManager.HeroIDForEvolve, player);
						player.SaveThisPlayer();
					}
				}
				else if (buttonResult == BUTTON_RESULT.SPEND_GOLD)
				{
					PremiumCurrencyResult.SpendGold(iaptype, LayoutSharedData.goldToSpend, player);
					ResetButtonResult();
				}
				else if (buttonResult == BUTTON_RESULT.SPECIAL_ACTION)
				{
					PremiumCurrencyResult.DoSpecialAction(iaptype, player);
					ResetButtonResult();
				}
			}
			else if (buttonResult == BUTTON_RESULT.SPEND_REAL_MONEY_Pile_Of_HackSilver || buttonResult == BUTTON_RESULT.SPEND_REAL_MONEY_Sack_Of_Hack || buttonResult == BUTTON_RESULT.SPEND_REAL_MONEY_Stash_Of_Hacksilver || buttonResult == BUTTON_RESULT.SPEND_REAL_MONEY_Chest_Of_HackSilver || buttonResult == BUTTON_RESULT.SPEND_REAL_MONEY_GoldChest_ofHackSilver)
			{
				Logger.Print("GOLD COST: " + LayoutSharedData.realmoneyToBeSpent);
				Logger.Print("GET HACKSILVER: " + LayoutSharedData.hacksilverToBePurchased);
				VikingsPType purchasetype = VikingsPType.None;
				switch (buttonResult)
				{
				case BUTTON_RESULT.SPEND_REAL_MONEY_Pile_Of_HackSilver:
					purchasetype = VikingsPType.Pile_Of_HackSilver;
					break;
				case BUTTON_RESULT.SPEND_REAL_MONEY_Sack_Of_Hack:
					purchasetype = VikingsPType.Sack_Of_Hack;
					break;
				case BUTTON_RESULT.SPEND_REAL_MONEY_Stash_Of_Hacksilver:
					purchasetype = VikingsPType.Stash_Of_Hacksilver;
					break;
				case BUTTON_RESULT.SPEND_REAL_MONEY_Chest_Of_HackSilver:
					purchasetype = VikingsPType.Chest_Of_HackSilver;
					break;
				case BUTTON_RESULT.SPEND_REAL_MONEY_GoldChest_ofHackSilver:
					purchasetype = VikingsPType.GoldChest_ofHackSilver;
					break;
				}
				int goldCost = PurchaseData.GetGoldCost(purchasetype);
				if (goldCost != int.MaxValue && player.inventory.SpendGold(goldCost, player.pvp_ticketsystem, LocationOfSpend.None))
				{
					Game1.purchaseoverlay.StartPurchase();
					Game1.purchaseoverlay.EndPPurchase(WasSuccess: true);
					IAPManager.Ix = -(int)purchasetype;
					Player.Bx = true;
				}
				else
				{
					player.player.touchinput.CancelNextTapRelease = true;
					AddDefaultMessages.AddPurchaseErrorMessage(player);
				}
				ResetButtonResult();
			}
			if (statusbar != null)
			{
				if (overlayframe.IsFullyDeactivated() || StartLerpingOffStatusBar)
				{
					StartLerpingOffStatusBar = false;
					statusbar.StartExit();
				}
				if (statusbar.isExiting)
				{
					statusbar.UpdateStatusBar(DeltaTime, player);
				}
			}
		}
		if (PremiumOverlayactive)
		{
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			if (player.player.touchinput.DragVector != Vector2.Zero)
			{
				player.player.touchinput.DragVector = Vector2.Zero;
			}
			player.inputmap.ConsumBackButton();
		}
	}

	internal static void ActivatePremiumCurrencyManager(IAPType iaptoactivate)
	{
		PremiumCurrencyResult.resetAll();
		HARDBLOCKSTATUSBAR = false;
		iaptype = iaptoactivate;
		ActivatePremiumSpendNow = true;
	}

	internal static void ActivatePremiumCurrencyManager(IAPType iaptoactivate, LootList lootlist)
	{
		PremiumCurrencyResult.resetAll();
		iaptype = iaptoactivate;
		ActivatePremiumSpendNow = true;
	}

	public void DrawPremiumCurrencyManager(SpriteBatch pointspritebatch)
	{
		if (statusbar != null && PremiumOverlayactive)
		{
			statusbar.DrawStatusBar(pointspritebatch);
		}
		if (PremiumOverlayactive)
		{
			overlayframe.DrawFrame(pointspritebatch);
			if (!HARDBLOCKSTATUSBAR)
			{
				statusbar.DrawStatusBar(pointspritebatch);
			}
		}
	}
}
