using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Iap;
using TinyNiceVikings.TownMenu.MessageDisplay;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;

internal class IAPViewManager
{
	private TMBlackWall blackwall;

	private IAPButton iapbutton;

	private LootToGetDisplayer lootdisplay;

	private LerpHandler_Float lerper;

	private IAP_Spcial_Heading iapheader;

	private Vector2 Offset;

	private UITextButton Back_btn;

	private bool Exiting;

	private VikingsPType inap;

	private int HackyThingForCancellingView;

	private bool HasMadePurchase;

	internal static bool JustMadePurchaselOfFTB = false;

	public IAPViewManager()
	{
		blackwall = new TMBlackWall();
		Back_btn = ButtonGetter.GetBackButton();
	}

	public void Activate(TravellingGuyMessageDisplayHandler displayhandler, Player player)
	{
		blackwall.Activate();
		iapbutton = new IAPButton(displayhandler);
		lootdisplay = new LootToGetDisplayer(displayhandler);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -800f, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		iapheader = new IAP_Spcial_Heading(displayhandler.apytype);
		Exiting = false;
		inap = displayhandler.apytype;
		HackyThingForCancellingView = player.travellingmerchentData.IAPIndexesPurchased.Count;
	}

	public bool UpdateIAPViewManager(Player player, float DeltaTime)
	{
		bool result = false;
		if (inap == VikingsPType.None)
		{
			result = true;
		}
		if (JustMadePurchaselOfFTB)
		{
			iapbutton.SetCannotBuy();
			JustMadePurchaselOfFTB = false;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		blackwall.UpdateBlackWall(DeltaTime);
		bool flag = iapbutton.UpdateIAPButton(player, Exiting, Offset, DeltaTime);
		if (flag)
		{
			if (CanClaimPack(player, inap))
			{
				Game1.purchaseoverlay.StartPurchase();
				Game1.purchaseoverlay.EndPPurchase(WasSuccess: true);
				IAPManager.Ix = -(int)inap;
				Player.Bx = true;
			}
			else
			{
				AddDefaultMessages.AddPurchaseErrorMessage(player);
			}
		}
		lootdisplay.UpdateLootToGetDisplay(DeltaTime);
		iapheader.UpdateIAP_Spcial_Heading(DeltaTime, player, HasMadePurchase);
		if (lerper.Value == 0f || flag)
		{
			bool flag2 = Back_btn.IsClicked(player.player.touchinput, Vector2.Zero);
			if (HackyThingForCancellingView < player.travellingmerchentData.IAPIndexesPurchased.Count && !HasMadePurchase)
			{
				HasMadePurchase = true;
				iapbutton.SetCannotBuy();
			}
			if ((flag2 || flag || player.inputmap.BackTapped) && !Exiting && !Game1.purchaseoverlay.IsPurchaseActiave())
			{
				player.inputmap.ConsumBackButton();
				lerper.SetLerp(SetStartingSize: false, 0f, -800f, 3f);
				blackwall.Deactivate();
				Exiting = true;
				TravellingMerchantGuy.ForceStopTalking = true;
			}
		}
		if (Exiting && lerper.Value == lerper.TargetValue)
		{
			result = true;
		}
		return result;
	}

	private static bool CanClaimPack(Player player, VikingsPType pack)
	{
		bool firstPackClaimed = player.travellingmerchentData.HasPurchasedFTBP0 || player.travellingmerchentData.IAPIndexesPurchased.Contains(0);
		if (pack == VikingsPType.SecondTimeBuyerPack_t09)
		{
			return firstPackClaimed
				&& !player.travellingmerchentData.IAPIndexesPurchased.Contains(1)
				&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.SecondPackLevelRequirement;
		}
		return !firstPackClaimed
			&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.FirstPackLevelRequirement;
	}

	public void DrawIAPViewManager(SpriteBatch pointspritebatch)
	{
		blackwall.DrawBlackWall(pointspritebatch, Offset);
		iapbutton.DrawIAPButton(pointspritebatch, Offset);
		iapheader.DrawIAP_Spcial_Heading(pointspritebatch, Offset, HasMadePurchase);
		lootdisplay.DrawLootToGetDisplayer(Offset, pointspritebatch);
		Back_btn.DrawButton(pointspritebatch, new Vector2(Offset.Y, 0f));
	}
}
