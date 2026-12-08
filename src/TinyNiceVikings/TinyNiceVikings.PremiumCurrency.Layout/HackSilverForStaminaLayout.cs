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
	private int STCost = 20;

	internal static int Cost = 20;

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
			if (player.inventory.Spc(STCost, PcLoc.HackSilverForStamina))
			{
				SummaryHolder.PremiumCurrencyJustExited = true;
				result = BUTTON_RESULT.BACK;
				StartedExit = true;
				// Desktop: this replaced the rewarded-ad refill, so guarantee at
				// least 10 stamina even when the bar is already nearly full.
				int currentStamina = player.stam.GetCurrentStamina(QuickGet: false);
				int refillTarget = Math.Max(Math.Max(player.stam.GetStamcap(QuickGet: false), 20), currentStamina + 10);
				player.stam.GiveStamina(refillTarget - currentStamina);
			}
			else
			{
				result = BUTTON_RESULT.NotenoughSilverForStamina;
			}
		}
		return result;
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
