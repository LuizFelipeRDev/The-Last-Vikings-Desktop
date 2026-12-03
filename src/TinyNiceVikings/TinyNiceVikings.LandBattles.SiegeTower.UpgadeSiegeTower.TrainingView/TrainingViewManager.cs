using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.TrainingView;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.TrainingView;

internal class TrainingViewManager
{
	private UITextButton backbutton;

	private BuyThingThing buythingthing;

	private static SiegeTowerCharacter salesman;

	private PurchaseStatusFrame statuspageframe;

	private DarkBGForBuyingShit dragerbg;

	private TopUpButtonHolder topupbuttonholder;

	public TrainingViewManager(Player player, bool Flash = false)
	{
		dragerbg = new DarkBGForBuyingShit(Flash);
		backbutton = ButtonGetter.GetBackButton();
		LootList nextSiegeTowerCost = SiegeTowerCosts.GetNextSiegeTowerCost(LevellButtonType.SiegeTower_TrainTroops, player);
		buythingthing = new BuyThingThing(nextSiegeTowerCost, player, _DrawWithBlackBG: true);
		if (Flash)
		{
			salesman.SetText(TrainingViewTextGetter.getPurchasedText(player.siegetowerstatus.TrainingRoom_SubUpgradesPurchased == 0));
		}
		else
		{
			salesman = new SiegeTowerCharacter(SiegeTowerPage.Training, TrainingViewTextGetter.GetIntroText());
		}
		statuspageframe = new PurchaseStatusFrame(SiegeTowerPage.Training, player);
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			buythingthing = new BuyThingThing(nextSiegeTowerCost, player, _DrawWithBlackBG: false, ConstructInStarightLine: true);
			buythingthing.resourcepurchaser.vLocation.X -= 160f;
			buythingthing.resourcepurchaser.vLocation.Y += 50f;
			topupbuttonholder = new TopUpButtonHolder(nextSiegeTowerCost, player, LevellButtonType.SiegeTower_TrainTroops, buythingthing.resourcepurchaser.vLocation + buythingthing.resourcepurchaser.icons[0].vLocation);
		}
	}

	public bool UpdateTrainingViewManager(float DeltaTime, Vector2 Offset, Player player, out bool ResetFromPurchase)
	{
		ResetFromPurchase = false;
		bool result = false;
		dragerbg.UpdateDareBGBuyingShit(DeltaTime);
		if (Offset.X == 0f)
		{
			result = backbutton.IsClicked(player.player.touchinput, Offset);
			if (player.inputmap.BackTapped)
			{
				result = true;
				player.inputmap.ConsumBackButton();
			}
		}
		bool UsedHackSilverToBuy = false;
		bool flag = false;
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			if (!statuspageframe.nextpurchase.IsAtMax)
			{
				flag = topupbuttonholder.UpdateTopUpButtonHolder(player, DeltaTime, Offset, out UsedHackSilverToBuy);
			}
			buythingthing.UpdateBuyThingThing(DeltaTime, player, Offset);
		}
		else
		{
			flag = buythingthing.UpdateBuyThingThing(DeltaTime, player, Offset);
		}
		if (flag && (buythingthing.CanAfford || UsedHackSilverToBuy))
		{
			if (player.inventory.TryToBuySiegeTowerUpgrade(player, LevellButtonType.SiegeTower_TrainTroops, UsedHackSilverToBuy))
			{
				player.siegetowerstatus.DoTraining(player);
			}
			ResetFromPurchase = true;
		}
		salesman.UpdateSiegeTowerCharacter(DeltaTime);
		statuspageframe.updatePurchaseStatusFrame(DeltaTime);
		return result;
	}

	public void DrawTrainingViewManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		dragerbg.DrawDarkBGForBuyingShit(pointspritebatch, Offset);
		backbutton.DrawButton(pointspritebatch, Offset);
		buythingthing.DrawBuyThingThing(pointspritebatch, Offset);
		salesman.DrawSiegeTowerCharacter(pointspritebatch, Offset);
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout && !statuspageframe.nextpurchase.IsAtMax)
		{
			topupbuttonholder.DrawTopUpButtonHolder(pointspritebatch, Offset);
		}
		statuspageframe.DrawPurchaseStatusFrame(pointspritebatch, Offset);
	}
}
