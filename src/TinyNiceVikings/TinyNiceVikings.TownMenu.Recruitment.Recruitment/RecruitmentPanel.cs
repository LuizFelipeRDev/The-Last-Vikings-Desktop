using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class RecruitmentPanel : GameObject
{
	private NewVikingManager newvikingmanager;

	private GenericBuyText buytext;

	private RecruitmentTextHandler recruitmenttexthandler;

	private float PanelCentre;

	private BarManager barmanager;

	private GameObject CostDisplay;

	private GameObject RecruitmentDisplayIcon;

	public RecruitmentPanel(float ParentScale, Player player)
	{
		buytext = new GenericBuyText(EconomyData.GetCostForAVikingUnit(), player);
		PanelCentre = 1340f;
		DrawRect = new Rectangle(811, 286, 213, 102);
		scale = ParentScale;
		vLocation = new Vector2(318f, 87f) * ParentScale;
		vLocation.Y *= Sengine.ScreenRationReductionMultiplier.Y;
		vLocation.Y = SwapButton.YHeightForRecruitment * Sengine.UltraWideSreenDownardsMultiplier;
		newvikingmanager = new NewVikingManager(vLocation.Y);
		recruitmenttexthandler = new RecruitmentTextHandler(player, vLocation, PanelCentre);
		barmanager = new BarManager(player, vLocation, PanelCentre);
		RecruitmentDisplayIcon = new GameObject();
		RecruitmentDisplayIcon.DrawRect = new Rectangle(400, 0, 68, 59);
		RecruitmentDisplayIcon.vLocation = vLocation;
		RecruitmentDisplayIcon.scale = 1f;
		CostDisplay = new GameObject();
		CostDisplay.scale = 4f;
		CostDisplay.SetAllColours(ColourData.GoldTextColour);
		CostDisplay.vLocation = new Vector2(0f, -150f);
		CostDisplay.vLocation.Y = -65f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		CostDisplay.scale = AssetContainer.TextBoxTextSize;
		CostDisplay.vLocation.X = 8f;
	}

	internal void AddKeyboardFocusTargets(Vector2 offset, List<KeyboardFocusTarget> targets)
	{
		if (offset.X != -761.5f)
		{
			return;
		}
		Vector2 center = offset + newvikingmanager.Location;
		Vector2 size = new Vector2(200f, 300f);
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false));
	}

	public void UpdateRecruitmentPanel(float DeltaTime, Player player, Vector2 Offset, TownArmyManager townarmymanager, PopOutVikingManager popoutvikingmanager)
	{
		if (Offset.X == -761.5f)
		{
			buytext.UpdateGenericBuyText(DeltaTime, player);
			if (player.player.touchinput.ReleaseTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + newvikingmanager.Location, 1f, 200f, 300f, player.player.touchinput.ReleaseTapArray[0]))
			{
				player.player.touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
				if (buytext.CanAfford)
				{
					if (player.inventory.SpendGold(buytext.Cost, player.pvp_ticketsystem, LocationOfSpend.Recruits_PurchasedInTown))
					{
						newvikingmanager.BuyViking(Offset, popoutvikingmanager);
					}
					if (player.inventory.GetItemCount(LootType.Gold) < EconomyData.GetCostForAVikingUnit())
					{
						buytext.CheckCost(player);
					}
				}
				else
				{
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotAffordBoat);
				}
			}
		}
		newvikingmanager.updateNewVikingManager(DeltaTime, townarmymanager);
		recruitmenttexthandler.UpdateRecruitmentTextHandler(popoutvikingmanager, player);
		barmanager.UpdateBarManager(DeltaTime, recruitmenttexthandler.finalArmySize, player);
	}

	public void DrawRecruitmentPanel(SpriteBatch pointspritebatch, Vector2 Offset, Player player)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		newvikingmanager.DrawNewVikingManager(pointspritebatch, Offset);
		recruitmenttexthandler.DrawRecruitmentTextHandler(pointspritebatch, Offset, player);
		barmanager.DrawBarManager(pointspritebatch, Offset);
		TextFunctions.DrawJustifiedText(Localization.GetText(1569) + ": " + EconomyData.GetCostForAVikingUnit(), CostDisplay.scale, CostDisplay.vLocation + Offset + newvikingmanager.Location, CostDisplay.GetColour(), CostDisplay.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		buytext.DrawBuyText(pointspritebatch, Offset + newvikingmanager.Location + new Vector2(0f, 17f));
		RecruitmentDisplayIcon.Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
	}
}
