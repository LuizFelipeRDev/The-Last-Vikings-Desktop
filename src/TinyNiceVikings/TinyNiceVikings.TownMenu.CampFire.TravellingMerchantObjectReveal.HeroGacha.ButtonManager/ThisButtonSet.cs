using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.ButtonManager;

internal class ThisButtonSet
{
	private UITextButton backbutton;

	private LerpHandler_Float lerperForBackButton;

	private bool WaitingForIap;

	private SpendSomeHackSilverButton spendsomehacksilver;

	public ThisButtonSet(Player player, TravellingSalesmanScheduler travellingSalesmanScheduler)
	{
		backbutton = ButtonGetter.GetBackButton();
		lerperForBackButton = new LerpHandler_Float();
		lerperForBackButton.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		spendsomehacksilver = new SpendSomeHackSilverButton(travellingSalesmanScheduler.mbox.Cost, player);
	}

	public void StartExit()
	{
		lerperForBackButton.SetLerp(SetStartingSize: false, 0f, -768f, 3f, ForceResetSpeed: true);
	}

	public void ResetAfterGacha(TravellingSalesmanScheduler travellingSalesmanScheduler, Player player)
	{
		WaitingForIap = false;
		spendsomehacksilver = new SpendSomeHackSilverButton(travellingSalesmanScheduler.mbox.Cost, player);
	}

	public void HeroTabClosed()
	{
		if (WaitingForIap)
		{
			WaitingForIap = false;
		}
	}

	public void IAPWasActivated()
	{
		PremiumCurrencyManager.IapOnlyStartedExitingThisFrame = false;
		WaitingForIap = true;
	}

	public void UpdateThisButtonSet(float DeltaTime, Player player, Vector2 Offset, out bool StartExit, out bool PressedBuy, TravellingSalesmanScheduler travellingSalesmanScheduler, out bool ServerTimeResetSynch)
	{
		ServerTimeResetSynch = false;
		StartExit = false;
		PressedBuy = false;
		if (WaitingForIap)
		{
			if (PremiumCurrencyManager.IapOnlyStartedExitingThisFrame)
			{
				spendsomehacksilver = new SpendSomeHackSilverButton(1150, player);
				WaitingForIap = false;
			}
			if (!PremiumCurrencyManager.PremiumOverlayactive)
			{
				spendsomehacksilver = new SpendSomeHackSilverButton(1150, player);
				WaitingForIap = false;
			}
			return;
		}
		if (Offset.X == 0f)
		{
			StartExit = backbutton.IsClicked(player.player.touchinput, Offset, 10f, 20f);
		}
		PressedBuy = spendsomehacksilver.UpdateSpendSomeHackSilverButton(Offset, player, DeltaTime, travellingSalesmanScheduler, out ServerTimeResetSynch);
		if (PressedBuy && !spendsomehacksilver.CanAfford)
		{
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
			PremiumCurrencyManager.IapOnlyStartedExitingThisFrame = false;
			WaitingForIap = true;
			PressedBuy = false;
		}
		if (Offset.X != 0f)
		{
			PressedBuy = false;
		}
		lerperForBackButton.UpdateLerpHandler(DeltaTime);
	}

	public void DrawThisButtonSet(Vector2 Offset, SpriteBatch pointspritebatch, float Vertical_lerperValue)
	{
		backbutton.DrawButton(pointspritebatch, new Vector2(Offset.X + lerperForBackButton.Value, 0f));
		spendsomehacksilver.DrawSpendSomeHackSilverButton(pointspritebatch, new Vector2(Offset.X, Vertical_lerperValue));
	}
}
