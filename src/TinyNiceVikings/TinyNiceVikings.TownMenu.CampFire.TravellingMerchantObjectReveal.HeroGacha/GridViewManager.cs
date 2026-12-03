using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.ButtonManager;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha;

internal class GridViewManager
{
	private Vector2 Offset;

	private HeroOrWeaponGrid grid;

	private LerpHandler_Float lerper;

	private ThisButtonSet buttons;

	private BlackScreen blackscreen;

	private IAP_Spcial_Heading specialheading;

	private StuffBar_ForIAP frame;

	private LerpHandler_Float Vertical_lerper;

	private PremiumCurrencyDisplayManager premiumdisplay;

	private DateTime OfferEndsAt;

	private bool Exiting;

	private bool ShowingDiceRoller;

	private Vector2 PremiumDisplayOffset;

	public GridViewManager(Player player, TravellingSalesmanScheduler travellingSalesmanScheduler)
	{
		PremiumDisplayOffset = new Vector2(275f, 0f);
		premiumdisplay = new PremiumCurrencyDisplayManager();
		premiumdisplay.Activate(QuickLerp: true);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
		grid = new HeroOrWeaponGrid(IsForSixDice: true, travellingSalesmanScheduler, player);
		buttons = new ThisButtonSet(player, travellingSalesmanScheduler);
		blackscreen = new BlackScreen(FullOpacity: false);
		specialheading = new IAP_Spcial_Heading(MonsterBox: true);
		frame = new StuffBar_ForIAP();
		Vertical_lerper = new LerpHandler_Float();
		Vertical_lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
		Exiting = false;
		OfferEndsAt = travellingSalesmanScheduler.mbox.EndTime;
	}

	public void SetValue(int Value, bool RollStopped)
	{
		grid.SetValue(Value, RollStopped);
	}

	public void UpdateDuringDiceRoll(float DeltaTime)
	{
		grid.UpdateDuringDiceRoll(DeltaTime);
	}

	public void ResetAfterGachaUnlock(TravellingSalesmanScheduler travellingSalesmanScheduler, Player player)
	{
		grid.GachaCompleteResetAlpha();
		buttons.ResetAfterGacha(travellingSalesmanScheduler, player);
	}

	public void HeroTabClosed()
	{
		buttons.HeroTabClosed();
	}

	public HEROTYPE UpdateGridViewManager(float DeltaTime, Player player, Vector2 ExtraOffset, out bool ExitNow, out bool PressedBuy, TravellingSalesmanScheduler travellingSalesmanScheduler, out bool ServerTimeResetSynch)
	{
		ExitNow = false;
		HEROTYPE ht = HEROTYPE.None;
		specialheading.UpdateIAP_Spcial_Heading(DeltaTime, player);
		specialheading.UpdateTimerString(OfferEndsAt);
		buttons.UpdateThisButtonSet(DeltaTime, player, Offset + ExtraOffset, out var StartExit, out PressedBuy, travellingSalesmanScheduler, out ServerTimeResetSynch);
		if (StartExit && !Exiting)
		{
			Exiting = true;
			Vertical_lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f, ForceResetSpeed: true);
			buttons.StartExit();
			premiumdisplay.Exit();
		}
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		grid.UpdateHeroOrWeaponGrid(DeltaTime, ref ht, player, Offset);
		if (Exiting)
		{
			ht = HEROTYPE.None;
			if (Vertical_lerper.Value < -769f)
			{
				ExitNow = true;
			}
		}
		if (premiumdisplay.UpdatePremiumCurrencyDisplayManager(DeltaTime, player, PremiumDisplayOffset + ExtraOffset))
		{
			buttons.IAPWasActivated();
		}
		Vertical_lerper.UpdateLerpHandler(DeltaTime);
		return ht;
	}

	public void DrawGridViewManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset, bool ShowingDiceRoller)
	{
		blackscreen.DrawBlackScreen(pointspritebatch, new Vector2(0f, Vertical_lerper.Value));
		premiumdisplay.DrawPremiumCurrencyDisplayManager(pointspritebatch, PremiumDisplayOffset + ExtraOffset);
		Vector2 vector = new Vector2(0f, Vertical_lerper.Value) + ExtraOffset;
		specialheading.DrawIAP_Spcial_Heading(pointspritebatch, vector + new Vector2(-200f, 0f), HasMadePurchase: false);
		Vector2 vector2 = vector;
		if (ShowingDiceRoller)
		{
			vector2.X = 0f;
			vector2.Y = vector.X * 0.15f;
		}
		frame.DrawStuffBar_ForIAP(new Vector2(0f, 300f) + vector2, pointspritebatch);
		if (vector2.X > -1024f)
		{
			grid.DrawHeroOrWeaponGrid(pointspritebatch, vector2);
		}
		buttons.DrawThisButtonSet(Offset + ExtraOffset, pointspritebatch, Vertical_lerper.Value);
	}
}
