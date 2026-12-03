using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.ButtonManager;

internal class SpendSomeHackSilverButton : GameObject
{
	private string TextToDraw;

	private string CostToDraw;

	private GameObject CostObject;

	private HackSilver hacksilvericon;

	public bool CanAfford;

	public bool HasServerTime;

	private GameObject GreyClr;

	private bool DidSpend;

	public SpendSomeHackSilverButton(int Cost, Player player)
	{
		scale = 3f;
		DrawRect = new Rectangle(146, 125, 47, 59);
		SetDrawOriginToCentre();
		vLocation = new Vector2(800f, 600f);
		CostObject = new GameObject();
		CostObject.SetAllColours(ColourData.MainGreen);
		CostObject.vLocation = new Vector2(0f, -50f);
		hacksilvericon = new HackSilver(3f);
		TextToDraw = Localization.GetText(2165);
		CostToDraw = Cost.ToString() ?? "";
		CanAfford = player.inventory.Gipc() >= Cost;
		HasServerTime = Game1.timemanager.IsCurrentlyUsingServerTime;
		if (!CanAfford || !HasServerTime)
		{
			CostObject.SetAllColours(ColourData.MainRed);
		}
		GreyClr = new GameObject();
		GreyClr.SetAllColours(ColourData.GreyTextColour);
		DidSpend = false;
	}

	public void ResetOnReturnFromGacha()
	{
		DidSpend = false;
	}

	public bool UpdateSpendSomeHackSilverButton(Vector2 Offset, Player player, float DeltaTime, TravellingSalesmanScheduler travellingSalesmanScheduler, out bool ServerTimeResetSynch)
	{
		ServerTimeResetSynch = false;
		hacksilvericon.UpdateHackSilver(DeltaTime);
		CostObject.AlphaCycle(0.3f, 1f, 0.6f);
		CostObject.UpdateColours(DeltaTime);
		bool flag = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
		}
		if (!HasServerTime)
		{
			if (CanAfford)
			{
				flag = false;
			}
			bool WasServerTime = false;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			if (WasServerTime)
			{
				ServerTimeResetSynch = true;
				if (dateTimeNow > travellingSalesmanScheduler.mbox.StartTime && dateTimeNow < travellingSalesmanScheduler.mbox.EndTime)
				{
					ServerTimeResetSynch = false;
					HasServerTime = true;
					if (CanAfford)
					{
						CostObject.SetAllColours(ColourData.MainGreen);
					}
				}
			}
		}
		else if (!DidSpend && flag && CanAfford)
		{
			if (player.inventory.Spc(travellingSalesmanScheduler.mbox.Cost, PcLoc.MerchantHeroBox))
			{
				DidSpend = true;
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public void DrawSpendSomeHackSilverButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		if (!HasServerTime)
		{
			float num = 0.5f + FlashingAlpha.Slow.fAlpha * 0.5f;
			Vector2 vector = new Vector2(0f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			TextFunctions.DrawJustifiedText(Localization.GetText(2166), AssetContainer.TextBoxTextSize, vLocation + CostObject.vLocation + vector + Offset, CostObject.GetColour(), CostObject.fAlpha * num, AssetContainer.RevisedPixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText(Localization.GetText(2167), AssetContainer.TextBoxTextSize, vLocation + (CostObject.vLocation + new Vector2(0f, 30f) + vector) + Offset, CostObject.GetColour(), CostObject.fAlpha * num, AssetContainer.RevisedPixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText(Localization.GetText(1569), AssetContainer.TextScaleFour, vLocation + Offset, GreyClr.GetColour(), GreyClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText(CostToDraw, AssetContainer.TextScaleFour, vLocation - CostObject.vLocation + Offset, GreyClr.GetColour(), GreyClr.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
		else
		{
			hacksilvericon.DrawHackSilver(pointspritebatch, Offset + vLocation);
			TextFunctions.DrawJustifiedText(TextToDraw, AssetContainer.TextScaleFour, vLocation + CostObject.vLocation + Offset, CostObject.GetColour(), CostObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText(CostToDraw, AssetContainer.TextScaleFour, vLocation - CostObject.vLocation + Offset, CostObject.GetColour(), CostObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}
