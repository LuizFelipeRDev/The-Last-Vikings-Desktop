using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.GenericUI.AlchemistTopUp;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class TopUpButtonHolder
{
	internal static bool ForceMakeNewButton = false;

	private AlchemistTopUpButton alchemisttopupbutton;

	private bool WaitingForIAPToClose;

	private bool WaitingToGoBackToIAPSummary;

	private LootList lootlisttoBuy;

	private LocationOfSpend PlaceOfSpend;

	private float YLoc;

	public TopUpButtonHolder(LootList _lootlisttoBuy, Player player, LevellButtonType lvlbuttontype, Vector2 IconLocationFromBuySTuffList)
	{
		lootlisttoBuy = _lootlisttoBuy;
		PlaceOfSpend = LocationOfSpend.SiegeTower_Barracks;
		switch (lvlbuttontype)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			PlaceOfSpend = LocationOfSpend.SiegeTower_Herores;
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			PlaceOfSpend = LocationOfSpend.SiegeTower_Barracks;
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			PlaceOfSpend = LocationOfSpend.SiegeTower_BarSpeed;
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			PlaceOfSpend = LocationOfSpend.SiegeTower_RecruitTraining;
			break;
		}
		YLoc = IconLocationFromBuySTuffList.Y;
		MakeButton(player);
	}

	private void MakeButton(Player player)
	{
		alchemisttopupbutton = new AlchemistTopUpButton(player, lootlisttoBuy, PlaceOfSpend);
		alchemisttopupbutton.vLocation.Y = YLoc;
		alchemisttopupbutton.vLocation.X = 830f;
	}

	public bool UpdateTopUpButtonHolder(Player player, float DeltaTime, Vector2 Offset, out bool UsedHackSilverToBuy)
	{
		bool result = false;
		UsedHackSilverToBuy = false;
		bool flag = alchemisttopupbutton.UpdateAlchemistTopUpButton(player, DeltaTime, Offset);
		if (ForceMakeNewButton)
		{
			MakeButton(player);
			ForceMakeNewButton = false;
		}
		if (WaitingForIAPToClose && !PremiumCurrencyManager.PremiumOverlayactive)
		{
			WaitingForIAPToClose = false;
			if (WaitingToGoBackToIAPSummary)
			{
				MakeButton(player);
			}
			else if (AlchemistTopUpButton.MadePurchase)
			{
				AlchemistTopUpButton.MadePurchase = false;
				result = true;
				UsedHackSilverToBuy = true;
			}
			else if (AlchemistTopUpButton.ForceIAPPopUp)
			{
				AlchemistTopUpButton.ForceIAPPopUp = false;
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
				WaitingToGoBackToIAPSummary = true;
				WaitingForIAPToClose = true;
				MakeButton(player);
			}
		}
		if (flag)
		{
			if (alchemisttopupbutton.CanAffordWithResources)
			{
				result = true;
			}
			else if (alchemisttopupbutton.CanAffordWithHackSilver)
			{
				WaitingForIAPToClose = true;
			}
		}
		return result;
	}

	public void DrawTopUpButtonHolder(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		alchemisttopupbutton.DrawAlchemistTopUpButton(pointspritebatch, Offset);
	}
}
