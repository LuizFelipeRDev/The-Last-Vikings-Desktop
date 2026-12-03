using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.MerchantShop;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire;

internal class TravellingMerchantRevealManager
{
	internal static bool IsActive;

	internal static bool CanRevealSomething = false;

	private IAPViewManager iapviewmanager;

	private SalesmanMessageType viewtype;

	private GachaRevealManager gacharevealmanager;

	private HeroGachaManager herogachamanager;

	internal static bool CanNotRevealAnythingDueToInternet = false;

	internal static bool ForceTextUpdate = false;

	public MerchantShopManager merchantshop;

	internal static void ActiavetTravellingMerchantRevealManager()
	{
	}

	public void ActivateReveal(SalesmanMessageType travellertype, GachaPair gachapairForAuto, Player player, TravellingGuyMessageDisplayHandler travellingguy_textbox_displayhandler, TravellingSalesmanScheduler travellingdudestuff)
	{
		merchantshop = new MerchantShopManager(player);
		viewtype = SalesmanMessageType.MerchantMainSelect;
		IsActive = true;
	}

	public void SelectEntry(SalesmanMessageType travellertype, GachaPair gachapairForAuto, TravellingGuyMessageDisplayHandler travellingguy_textbox_displayhandler, TravellingSalesmanScheduler travellingdudestuff, Player player)
	{
		if (travellertype == SalesmanMessageType.Gift && (gachapairForAuto == null || travellingguy_textbox_displayhandler == null))
		{
			if (travellingguy_textbox_displayhandler == null)
			{
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrwM", 1);
			}
			else
			{
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsAM", 1);
			}
			return;
		}
		MenuPositionHandler.BlockMenuDrag = true;
		viewtype = travellertype;
		IsActive = true;
		ForceTextUpdate = false;
		if (iapviewmanager == null)
		{
			iapviewmanager = new IAPViewManager();
		}
		switch (travellertype)
		{
		case SalesmanMessageType.IAPOffer:
			iapviewmanager.Activate(travellingguy_textbox_displayhandler, player);
			break;
		case SalesmanMessageType.Gift:
			player.travellingmerchentData.SetGiftGiven();
			gacharevealmanager = new GachaRevealManager(gachapairForAuto, player, _WillUseLerper: true, 0f, GachaLocation.Merchant);
			merchantshop = new MerchantShopManager(player);
			break;
		case SalesmanMessageType.MonsterBox:
			herogachamanager = new HeroGachaManager(player, travellingdudestuff);
			break;
		}
	}

	public void UpdateTravellingMerchantRevealManager(float DeltaTime, Player player, TravellingMerchantGuy travellingmerchantguy, HSData hsdata)
	{
		if (!IsActive)
		{
			return;
		}
		switch (viewtype)
		{
		case SalesmanMessageType.MerchantMainSelect:
		{
			bool GoBack = false;
			ShopIconType shopIconType = merchantshop.UpdateMerchantShopManager(player, DeltaTime, out GoBack);
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			switch (shopIconType)
			{
			case ShopIconType.FreeThing:
				SelectEntry(SalesmanMessageType.Gift, merchantshop.freestuff.GiveFreeStuff(), TravellingMerchantGuy.travellingmerchanttextboxhandler, TravellingMerchantGuy.scheduler, player);
				break;
			case ShopIconType.FTBP01:
				TravellingMerchantGuy.scheduler.ForceLootList(ShopIconType.FTBP01, player, ref TravellingMerchantGuy.travellingmerchanttextboxhandler);
				SelectEntry(SalesmanMessageType.IAPOffer, null, TravellingMerchantGuy.travellingmerchanttextboxhandler, TravellingMerchantGuy.scheduler, player);
				break;
			case ShopIconType.FTBP02:
				TravellingMerchantGuy.scheduler.ForceLootList(ShopIconType.FTBP02, player, ref TravellingMerchantGuy.travellingmerchanttextboxhandler);
				SelectEntry(SalesmanMessageType.IAPOffer, null, TravellingMerchantGuy.travellingmerchanttextboxhandler, TravellingMerchantGuy.scheduler, player);
				break;
			case ShopIconType.MonsterBox:
				TravellingMerchantGuy.scheduler.ForceLootList(ShopIconType.FTBP02, player, ref TravellingMerchantGuy.travellingmerchanttextboxhandler);
				SelectEntry(SalesmanMessageType.MonsterBox, null, TravellingMerchantGuy.travellingmerchanttextboxhandler, TravellingMerchantGuy.scheduler, player);
				break;
			case ShopIconType.Count:
				if (GoBack)
				{
					IsActive = false;
					MenuPositionHandler.BlockMenuDrag = false;
				}
				break;
			}
			break;
		}
		case SalesmanMessageType.IAPOffer:
			if (iapviewmanager.UpdateIAPViewManager(player, DeltaTime))
			{
				IsActive = false;
				MenuPositionHandler.BlockMenuDrag = false;
				ShortCutmanager.ExitNomad(player);
			}
			break;
		case SalesmanMessageType.Gift:
			if (gacharevealmanager.UpdateGachaRevealManager(DeltaTime, player))
			{
				IsActive = false;
				MenuPositionHandler.BlockMenuDrag = false;
				ShortCutmanager.ExitNomad(player);
			}
			break;
		case SalesmanMessageType.MonsterBox:
			if (herogachamanager.UpdateHeroGachaManager(DeltaTime, player, TravellingMerchantGuy.scheduler, hsdata))
			{
				if (TravellingMerchantGuy.ForceReset)
				{
					TravellingMerchantGuy.ForceReset = false;
					travellingmerchantguy.SetUpNewCalc(player);
				}
				IsActive = false;
				MenuPositionHandler.BlockMenuDrag = false;
				ShortCutmanager.ExitNomad(player);
			}
			break;
		}
		player.inputmap.ConsumBackButton();
	}

	public void DrawTravellingMerchantRevealManager(SpriteBatch pointspritebatch, MainMenuManager mainmenumanager)
	{
		if (IsActive)
		{
			switch (viewtype)
			{
			case SalesmanMessageType.MerchantMainSelect:
				merchantshop.DrawMerchantShopManager(mainmenumanager);
				break;
			case SalesmanMessageType.IAPOffer:
				iapviewmanager.DrawIAPViewManager(pointspritebatch);
				mainmenumanager?.DrawMainMenuManager(pointspritebatch);
				break;
			case SalesmanMessageType.Gift:
				gacharevealmanager.DrawGachaRevealManager(pointspritebatch);
				break;
			case SalesmanMessageType.MonsterBox:
				herogachamanager.DrawHeroGachaManager(pointspritebatch, mainmenumanager);
				break;
			case SalesmanMessageType.NothingToGive:
				break;
			}
		}
	}
}
