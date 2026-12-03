using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class HeroLevelUpLayout : BaseLayout
{
	private UITextButton backButton;

	private UITextButton yesButton;

	private FrameSpecialStringPlacementManager frameStrings;

	private GameObject heroImage;

	private Texture2D texturetodrawherowith;

	public HeroLevelUpLayout(Player player)
	{
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frameBox.vLocation.Y = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "LEVEL UP HERO";
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.BACK_AND_YES);
		backButton = buttons[0] as UITextButton;
		yesButton = buttons[1] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		LayoutSharedData.goldToSpend = LevelUpViewManager.GoldCostForLevelUp.GetItemCount(LootType.Gold);
		SetText(new string[4]
		{
			"Would you like to level up",
			CommonData.FrameTextOrangeColorTag + HeroNames.GetHeroTypeToString((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp),
			CommonData.FrameTextColorTag + "by paying tribute to Odin for",
			CommonData.FrameTextOrangeColorTag + LayoutSharedData.goldToSpend + " GOLD" + CommonData.FrameTextColorTag + "?"
		});
		heroImage = new GameObject();
		heroImage.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp, ref texturetodrawherowith, player.herostatusinfo.herostatuses[HeroSelectButtonManager.SelectedJeroForLevellingUp].GetEvolutionLevel() == 1);
		heroImage.SetDrawOriginToCentre();
		heroImage.vLocation.X = 0f;
		heroImage.vLocation.Y = -50f;
		heroImage.scale = SceneData.PixelScale;
		if (Sengine.ScreenRatioUpwardsMultiplier.Y > 0f)
		{
			float num = 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			num -= 100f;
			heroImage.vLocation.Y -= num;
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
		if (backButton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			result = BUTTON_RESULT.BACK;
			PremiumCurrencyManager.StartLerpingOffStatusBar = true;
		}
		else if (yesButton.IsClicked(player.player.touchinput, Vector2.Zero))
		{
			result = BUTTON_RESULT.SPEND_GOLD;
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
		heroImage.Draw(pointspritebatch, texturetodrawherowith, frameBox.vLocation);
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.BACK_AND_YES, buttons);
	}
}
