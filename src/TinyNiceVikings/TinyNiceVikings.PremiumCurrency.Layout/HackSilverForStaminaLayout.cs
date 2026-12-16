using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class HackSilverForStaminaLayout : BaseLayout
{
	// Desktop: rewarded ads are gone, so the refill is priced per stamina point.
	// 2 HS per point keeps a full bar meaningful without turning it into a toll.
	internal const int HacksilverPerStaminaPoint = 2;

	internal const int MinimumCost = 20;

	internal const int MinimumStaminaGiven = 10;

	private int STCost = MinimumCost;

	private int refillTarget;

	private UITextButton backButton;

	private UITextButton yesButton;

	private FrameSpecialStringPlacementManager frameStrings;

	private HackSilver hacksilver;

	internal static bool StartedExit = false;

	public HackSilverForStaminaLayout(Player player)
	{
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frameBox.vLocation.Y = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "GET STAMINA";
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.BACK_AND_YES);
		backButton = buttons[0] as UITextButton;
		yesButton = buttons[1] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		refillTarget = GetRefillTarget(player);
		STCost = GetCostForGain(refillTarget - player.stam.GetCurrentStamina(QuickGet: false));
		if (player.inventory.Gipc() < STCost)
		{
			yesButton.SetText("+");
			SetText(new string[3]
			{
				"REFILL YOUR STAMINA BAR ",
				"TO MAXIMUM FOR",
				CommonData.FrameTextRedColorTag + STCost + " HACKSILVER" + CommonData.FrameTextColorTag + "?"
			});
		}
		else
		{
			SetText(new string[3]
			{
				"REFILL YOUR STAMINA BAR ",
				"TO MAXIMUM FOR",
				CommonData.FrameTextGreenColorTag + STCost + " HACKSILVER" + CommonData.FrameTextColorTag + "?"
			});
		}
		hacksilver = new HackSilver(6f);
		hacksilver.vLocation = new Vector2(0f, -30f);
		if (Sengine.ScreenRatioUpwardsMultiplier.Y > 0f)
		{
			float num = 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			num -= 100f;
			hacksilver.vLocation.Y -= num;
		}
	}

	private void SetText(string[] strings)
	{
		List<SpecialString> list = new List<SpecialString>();
		foreach (string formattedString in strings)
		{
			list.Add(new SpecialString(formattedString, "center", CommonData.FrameTextColor));
		}
		frameStrings = new FrameSpecialStringPlacementManager(list, this, FrameSpecialStringPlacementManager.ALIGNMENT.CENTER, 125f);
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		BUTTON_RESULT result = BUTTON_RESULT.NONE;
		hacksilver.UpdateHackSilver(DeltaTime);
		if (backButton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			StartedExit = true;
			SummaryHolder.PremiumCurrencyJustExited = true;
			result = BUTTON_RESULT.BACK;
		}
		else if (yesButton.IsClicked(player.player.touchinput, Vector2.Zero))
		{
			int currentStamina = player.stam.GetCurrentStamina(QuickGet: false);
			if (currentStamina >= refillTarget)
			{
				// The bar refilled while the panel was open: nothing left to buy.
				StartedExit = true;
				SummaryHolder.PremiumCurrencyJustExited = true;
				result = BUTTON_RESULT.BACK;
			}
			else if (player.inventory.Spc(STCost, PcLoc.HackSilverForStamina))
			{
				SummaryHolder.PremiumCurrencyJustExited = true;
				result = BUTTON_RESULT.BACK;
				StartedExit = true;
				player.stam.GiveStamina(refillTarget - currentStamina);
			}
			else
			{
				result = BUTTON_RESULT.NotenoughSilverForStamina;
			}
		}
		return result;
	}

	internal static int GetCostForGain(int staminaGain)
	{
		return Math.Max(MinimumCost, staminaGain * HacksilverPerStaminaPoint);
	}

	internal static int GetRefillTarget(Player player)
	{
		int currentStamina = player.stam.GetCurrentStamina(QuickGet: false);
		return Math.Max(Math.Max(player.stam.GetStamcap(QuickGet: false), MinimumStaminaGiven), currentStamina + MinimumStaminaGiven);
	}

	internal static int GetCost(Player player)
	{
		return GetCostForGain(Math.Max(0, GetRefillTarget(player) - player.stam.GetCurrentStamina(QuickGet: false)));
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		if (frameStrings != null)
		{
			frameStrings.DrawStrings(pointspritebatch);
		}
		hacksilver.DrawHackSilver(pointspritebatch, frameBox.vLocation);
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.BACK_AND_YES, buttons);
	}
}
