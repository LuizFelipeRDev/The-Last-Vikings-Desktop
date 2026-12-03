using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.HeroView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.HeroView;

internal class HeroViewManager
{
	private UITextButton backbutton;

	private BuyThingThing buythingthing;

	private static SiegeTowerCharacter salesman;

	private PurchaseStatusFrame statusframe;

	private DarkBGForBuyingShit dragerbg;

	private HeroAssignButton heroselectbutton;

	private TopUpButtonHolder topupbuttonholder;

	public HeroViewManager(Player player, bool Flash = false)
	{
		dragerbg = new DarkBGForBuyingShit(Flash);
		backbutton = ButtonGetter.GetBackButton();
		LootList nextSiegeTowerCost = SiegeTowerCosts.GetNextSiegeTowerCost(LevellButtonType.SiegeTower_MoreHeroes, player);
		buythingthing = new BuyThingThing(nextSiegeTowerCost, player, _DrawWithBlackBG: true);
		if (Flash)
		{
			salesman.SetText(HeroText.getPurchasedText(player.siegetowerstatus.HeroQuarters_SubUpgradesPurchased == 0));
		}
		else
		{
			salesman = new SiegeTowerCharacter(SiegeTowerPage.Heroes, HeroText.GetIntroText(player));
		}
		statusframe = new PurchaseStatusFrame(SiegeTowerPage.Heroes, player);
		heroselectbutton = new HeroAssignButton();
		heroselectbutton.vLocation = new Vector2(150f, 400f);
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			heroselectbutton.vLocation = new Vector2(825f, 160f + 150f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buythingthing = new BuyThingThing(nextSiegeTowerCost, player, _DrawWithBlackBG: false, ConstructInStarightLine: true);
			buythingthing.resourcepurchaser.vLocation.X -= 160f;
			buythingthing.resourcepurchaser.vLocation.Y += 50f;
			topupbuttonholder = new TopUpButtonHolder(nextSiegeTowerCost, player, LevellButtonType.SiegeTower_MoreHeroes, buythingthing.resourcepurchaser.vLocation + buythingthing.resourcepurchaser.icons[0].vLocation);
		}
	}

	public bool UpdateHeroViewManager(float DeltaTime, Vector2 Offset, Player player, out bool ResetFromPurchase, out bool PressedHeroView)
	{
		PressedHeroView = false;
		bool result = false;
		ResetFromPurchase = false;
		dragerbg.UpdateDareBGBuyingShit(DeltaTime);
		if (Offset.X == 0f)
		{
			result = backbutton.IsClicked(player.player.touchinput, Offset);
			if (player.inputmap.BackTapped)
			{
				result = true;
				player.inputmap.ConsumBackButton();
			}
			PressedHeroView = heroselectbutton.UpdateHeroAssignButton(player, Offset);
		}
		bool flag = false;
		bool UsedHackSilverToBuy = false;
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			if (!statusframe.nextpurchase.IsAtMax)
			{
				flag = topupbuttonholder.UpdateTopUpButtonHolder(player, DeltaTime, Offset, out UsedHackSilverToBuy);
				buythingthing.UpdateBuyThingThing(DeltaTime, player, Offset);
			}
		}
		else
		{
			flag = buythingthing.UpdateBuyThingThing(DeltaTime, player, Offset);
		}
		if (flag && (buythingthing.CanAfford || UsedHackSilverToBuy))
		{
			if (player.inventory.TryToBuySiegeTowerUpgrade(player, LevellButtonType.SiegeTower_MoreHeroes, UsedHackSilverToBuy))
			{
				player.siegetowerstatus.GiveHero(player);
			}
			ResetFromPurchase = true;
		}
		salesman.UpdateSiegeTowerCharacter(DeltaTime);
		statusframe.updatePurchaseStatusFrame(DeltaTime);
		return result;
	}

	public void DrawHeroViewManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		dragerbg.DrawDarkBGForBuyingShit(pointspritebatch, Offset);
		backbutton.DrawButton(pointspritebatch, Offset);
		buythingthing.DrawBuyThingThing(pointspritebatch, Offset);
		salesman.DrawSiegeTowerCharacter(pointspritebatch, Offset);
		statusframe.DrawPurchaseStatusFrame(pointspritebatch, Offset);
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout && !statusframe.nextpurchase.IsAtMax && !statusframe.nextpurchase.IsAtMax)
		{
			topupbuttonholder.DrawTopUpButtonHolder(pointspritebatch, Offset);
		}
		heroselectbutton.DrawHeroAssignButton(pointspritebatch, Offset);
	}
}
