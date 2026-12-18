using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;
using TinyNiceVikings.GenericUI.ResourcePurchase;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Alchemist;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp;

internal class AlchemistTopUpButton
{
	public Vector2 vLocation;

	public bool IsActive;

	private ItemFrameBG itemframe;

	private AlCs aic;

	private int HSC;

	private GameObject PriceClr;

	private GameObject HeadingClr;

	private AlchemistButtonFrame buttonframe;

	private HackSilver hacksilversprite;

	private AlchemistGuy alchemistguy;

	private string Header;

	public bool CanAffordWithHackSilver;

	public bool CanAffordWithResources;

	private bool WaitingForIAP;

	internal static AlchemistData acdc;

	private LocationOfSpend ThisButtonBuySource;

	private LootList shortbythismuch;

	internal static bool ForcePress;

	internal static bool MadePurchase;

	internal static bool ForceResetViewNow;

	internal static bool ForceIAPPopUp;

	internal static bool ForceBackToAlchemistView = false;

	internal static bool UsedHS = false;

	private GameObject BuyText;

	public AlchemistTopUpButton(Player player, LootList lootlisttobuy, LocationOfSpend _ThisButtonBuySource)
	{
		CanAffordWithResources = false;
		ThisButtonBuySource = _ThisButtonBuySource;
		Header = Localization.GetText(434);
		bool flag = false;
		if (_ThisButtonBuySource == LocationOfSpend.BoatSeat)
		{
			Header = Localization.GetText(435);
		}
		else if (ThisButtonBuySource == LocationOfSpend.NewBoat)
		{
			Header = Localization.GetText(436);
		}
		if (!player.inventory.CanPlayerAffordThs(lootlisttobuy))
		{
			Header = Localization.GetText(437);
			flag = true;
			IsActive = true;
		}
		else
		{
			CanAffordWithResources = true;
		}
		buttonframe = new AlchemistButtonFrame();
		itemframe = new ItemFrameBG(3f, LootType.Copper);
		aic = new AlCs();
		shortbythismuch = player.inventory.GetLootListForHowMuchThePlayerCannotAfford(lootlisttobuy);
		HSC = aic.GetCostInHackSilver(shortbythismuch);
		hacksilversprite = new HackSilver(3f);
		hacksilversprite.vLocation.Y -= 0f;
		HeadingClr = new GameObject();
		HeadingClr.scale = AssetContainer.TextBoxTextSize;
		HeadingClr.SetAllColours(ColourData.GoldTextColour);
		HeadingClr.vLocation.Y -= 35f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		PriceClr = new GameObject();
		PriceClr.scale = AssetContainer.TextScaleFour;
		PriceClr.vLocation.Y += 40f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		PriceClr.vLocation.X = 40f;
		if (HSC <= player.inventory.Gipc(VallidateValue: true))
		{
			CanAffordWithHackSilver = true;
			PriceClr.SetAllColours(ColourData.MainGreen);
		}
		else
		{
			CanAffordWithHackSilver = false;
			PriceClr.SetAllColours(ColourData.MainRed);
		}
		if (flag)
		{
			HeadingClr.SetAllColours(ColourData.MainRed);
		}
		alchemistguy = new AlchemistGuy(IsActive);
		hacksilversprite.vLocation = new Vector2(40f, 2f);
		BuyText = new GameObject();
		BuyText.SetAllColours(ColourData.MainGreen);
		BuyText.vLocation.Y += 15f;
	}

	internal void AddKeyboardFocusTarget(Vector2 Offset, List<KeyboardFocusTarget> targets)
	{
		Vector2 center = Offset + vLocation;
		Vector2 size = new Vector2(buttonframe.DrawRect.Width * 2f * buttonframe.scale, buttonframe.DrawRect.Height * buttonframe.scale);
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: false, useMultiTouchTap: true));
	}

	public bool UpdateAlchemistTopUpButton(Player player, float DeltaTime, Vector2 Offset)
	{
		bool result = false;
		if (WaitingForIAP)
		{
			if (!PremiumCurrencyManager.PremiumOverlayactive)
			{
				WaitingForIAP = false;
				if (MadePurchase && (acdc.spendloc == LocationOfSpend.NewBoat || acdc.spendloc == LocationOfSpend.BoatSeat))
				{
					MadePurchase = false;
					ForcePress = true;
				}
			}
			if (!WaitingForIAP && !Game1.purchaseoverlay.IsPurchaseActiave())
			{
				if (ForceIAPPopUp)
				{
					ForceIAPPopUp = false;
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
					WaitingForIAP = true;
					ForceBackToAlchemistView = true;
				}
				else if (ForceBackToAlchemistView)
				{
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.AlchemistInfo);
					ForceBackToAlchemistView = false;
					WaitingForIAP = true;
					if (acdc.spendloc != LocationOfSpend.NewBoat && acdc.spendloc != LocationOfSpend.BoatSeat)
					{
						TopUpButtonHolder.ForceMakeNewButton = true;
					}
				}
				else if (!UsedHS)
				{
				}
			}
		}
		if (Offset.X == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, buttonframe.scale, buttonframe.DrawRect.Width * 2, buttonframe.DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
		{
			if (IsActive && !CanAffordWithHackSilver)
			{
				WaitingForIAP = true;
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.AlchemistInfo);
				acdc = new AlchemistData(ThisButtonBuySource, HSC * -2, shortbythismuch);
			}
			else if (IsActive && CanAffordWithHackSilver)
			{
				WaitingForIAP = true;
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.AlchemistInfo);
				acdc = new AlchemistData(ThisButtonBuySource, HSC * -2, shortbythismuch);
			}
			else
			{
				result = true;
			}
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
		}
		if (ForcePress)
		{
			ForcePress = false;
			result = true;
		}
		alchemistguy.UpdateAlchemistGuy(DeltaTime);
		hacksilversprite.UpdateHackSilver(DeltaTime);
		return result;
	}

	public void DrawAlchemistTopUpButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buttonframe.DrawAlchemistButtonFrame(pointspritebatch, Offset + vLocation);
		if (CanAffordWithResources)
		{
			TextFunctions.DrawJustifiedText(Header, HeadingClr.scale, HeadingClr.vLocation + Offset + vLocation, HeadingClr.GetColour(), HeadingClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText(Localization.GetText(430), AssetContainer.TextScaleSix, Offset + vLocation + BuyText.vLocation, BuyText.GetColour(), HeadingClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			return;
		}
		TextFunctions.DrawJustifiedText(Header, HeadingClr.scale, HeadingClr.vLocation + Offset + vLocation, HeadingClr.GetColour(), HeadingClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		if (IsActive)
		{
			TextFunctions.DrawJustifiedText("x" + HSC, PriceClr.scale, PriceClr.vLocation + Offset + vLocation, PriceClr.GetColour(), PriceClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			hacksilversprite.DrawHackSilver(pointspritebatch, Offset + vLocation);
		}
		alchemistguy.DrawAlchemistGuy(pointspritebatch, Offset + vLocation);
	}
}
