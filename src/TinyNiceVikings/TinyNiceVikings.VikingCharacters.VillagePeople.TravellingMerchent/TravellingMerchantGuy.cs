using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.MerchantShop;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravellingMerchantTextMaker;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class TravellingMerchantGuy
{
	internal static bool justloaded;

	internal static TravellingSalesmanScheduler scheduler;

	internal static bool StartedRoll = false;

	private MerchantGuyCoreGameObject merchantobject;

	internal static TravellingGuyMessageDisplayHandler travellingmerchanttextboxhandler;

	private bool MerchantGuyIsActive;

	internal static bool MerchantIsPresent;

	private MerchantTimeDisplay merchanttimedisplay;

	private static bool WaitingToResetCalculator;

	internal static bool ForceStopTalking;

	internal static bool ForceRecheckCalc;

	internal static bool FinishedRoll = false;

	internal static bool GachaDropComplete = false;

	internal static bool ForceReset = false;

	private int WaitingForThisBuyerPackToBePurchased;

	public TravellingMerchantGuy(Player player)
	{
		WaitingForThisBuyerPackToBePurchased = -1;
		merchantobject = new MerchantGuyCoreGameObject();
		if (scheduler == null || justloaded)
		{
			SetUpNewCalc(player);
			SetUpPartTwo(player);
			justloaded = false;
			MainMenuManager.merchantreveal.merchantshop = new MerchantShopManager(player, IsShop: false);
			ShortCutmanager.ExitNomad(player);
		}
		if (travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.Gift && scheduler != null)
		{
			scheduler.ShowingTravelingSalesManGuy = true;
			TravellingMerchantRevealManager.CanRevealSomething = true;
		}
		if (travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.NothingToGive)
		{
			SetUpNewCalc(player);
			SetUpPartTwo(player);
		}
		else
		{
			SetUpPartTwo(player);
		}
	}

	public void SetUpNewCalc(Player player)
	{
		scheduler = new TravellingSalesmanScheduler(player, ref travellingmerchanttextboxhandler);
	}

	private void SetUpPartTwo(Player player)
	{
		MerchantGuyIsActive = scheduler.ShowingTravelingSalesManGuy;
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			MerchantGuyIsActive = true;
			merchantobject.SayThis(MerchantTextMaker.GetMerchecntTutorialRevealText());
		}
		else if (MerchantGuyIsActive)
		{
			merchantobject.SayThis(MerchantTextMaker.GetText(travellingmerchanttextboxhandler.salesmanMessageType, player));
		}
		MerchantIsPresent = MerchantGuyIsActive;
	}

	internal static Rectangle GetMerchantFocusRect()
	{
		return MerchantGuyCoreGameObject.GetFocusScreenRect();
	}

	public void UpdateTravellingMerchantGuy(float DeltaTime, Player player, TravellingMerchantRevealManager merchantreveal)
	{
		if (MerchantGuyIsActive)
		{
			if (StartedRoll)
			{
				StartedRoll = false;
				merchantobject.SayThis(MerchantTextMaker.GetRollString());
			}
			if (FinishedRoll)
			{
				FinishedRoll = false;
				merchantobject.SayThis(MerchantTextMaker.GetRollComplete());
				merchantobject.textbox.textbox.AutoCompleteParagraph();
			}
			if (GachaDropComplete)
			{
				GachaDropComplete = false;
				merchantobject.SayThis(MerchantTextMaker.GetReRoll(), ShorterString: true);
				merchantobject.textbox.textbox.AutoCompleteParagraph();
			}
			if (ForceRecheckCalc && !Game1.purchaseoverlay.IsPurchaseActiave())
			{
				SetUpNewCalc(player);
				SetUpPartTwo(player);
			}
			if (ForceStopTalking)
			{
				ForceStopTalking = false;
				merchantobject.StopTalking();
			}
			if (merchantobject.UpdateMerchantGuyCoreGameObject(DeltaTime, player, out var _))
			{
				if (!TravellingMerchantRevealManager.IsActive)
				{
					Game1.timemanager.GetDateTimeNow(out var WasServerTime);
					if (travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.IAPOffer || travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.MonsterBox)
					{
						WasServerTime = true;
					}
					if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
					{
						TravellingMerchantRevealManager.CanRevealSomething = false;
						travellingmerchanttextboxhandler.salesmanMessageType = SalesmanMessageType.Gift;
						MainMenuManager.merchantreveal.ActivateReveal(travellingmerchanttextboxhandler.salesmanMessageType, travellingmerchanttextboxhandler.gachapair, player, travellingmerchanttextboxhandler, scheduler);
						merchantobject.StopTalking();
						merchantobject.SayThis(MerchantTextMaker.GetAfterTutorialString(), ShorterString: true);
						scheduler.ShowingTravelingSalesManGuy = false;
					}
					else if (WasServerTime)
					{
						TravellingMerchantRevealManager.CanRevealSomething = false;
						MainMenuManager.merchantreveal.ActivateReveal(travellingmerchanttextboxhandler.salesmanMessageType, travellingmerchanttextboxhandler.gachapair, player, travellingmerchanttextboxhandler, scheduler);
						WaitingToResetCalculator = true;
						merchantobject.StopTalking();
						if (travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.IAPOffer)
						{
							WaitingForThisBuyerPackToBePurchased = player.travellingmerchentData.IAPIndexesPurchased.Count + 1;
							merchantobject.SayThis(MerchantTextMaker.GetIAPText(travellingmerchanttextboxhandler), ShorterString: true);
						}
						else if (travellingmerchanttextboxhandler.salesmanMessageType == SalesmanMessageType.MonsterBox)
						{
							merchantobject.SayThis(MerchantTextMaker.GetMonsterBoxText(travellingmerchanttextboxhandler), ShorterString: true);
						}
					}
					else
					{
						TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet = true;
						merchantobject.SayThis(MerchantTextMaker.GetOffLineString(), ShorterString: true);
					}
				}
				else if (!TravellingMerchantRevealManager.IsActive)
				{
					merchantobject.SayThis(MerchantTextMaker.GetIAPText(travellingmerchanttextboxhandler), ShorterString: true);
				}
			}
			else if (merchantobject.IsTalking() && TownTutorialManager.activetowntutorial == ActiveTownTutorial.None && player.stats.NEWTUTORIALS_Shown[20] && player.player.touchinput.ReleaseTapArray[0].X > 0f && player.player.touchinput.ReleaseTapArray[0].X > 512f && player.player.touchinput.ReleaseTapArray[0].X < 800f && player.player.touchinput.ReleaseTapArray[0].Y > 300f && player.player.touchinput.ReleaseTapArray[0].Y < 600f)
			{
				if (merchantobject.textbox.textbox.paragraph.ParagraphIsComplete)
				{
					merchantobject.StopTalking();
				}
				else
				{
					merchantobject.textbox.textbox.paragraph.AutoCompleteParagraph();
				}
			}
		}
		if (WaitingToResetCalculator && !TravellingMerchantRevealManager.IsActive)
		{
			WaitingToResetCalculator = false;
			SetUpNewCalc(player);
			SetUpPartTwo(player);
		}
	}

	public void DrawTravellingMerchantGuy(SpriteBatch pointspritebatch)
	{
		if (MerchantGuyIsActive)
		{
			merchantobject.DrawMerchantGuyCoreGameObject(pointspritebatch);
		}
	}
}
