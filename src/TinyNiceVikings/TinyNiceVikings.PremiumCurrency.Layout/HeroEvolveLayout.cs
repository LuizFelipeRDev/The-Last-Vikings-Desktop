using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.HeroSouls;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class HeroEvolveLayout : BaseLayout
{
	private UITextButton backButton;

	private UITextButton yesButton;

	private FrameSpecialStringPlacementManager frameStrings;

	private GameObject heroImage;

	private GameObject heroImageEvolved;

	private HeroSoulObject herosoul;

	private Texture2D texturetodrawherowith;

	public HeroEvolveLayout()
	{
		texturetodrawherowith = AssetContainer.PeopleSheet;
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frameBox.vLocation.Y = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "EVOLVE HERO";
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.BACK_AND_YES);
		backButton = buttons[0] as UITextButton;
		yesButton = buttons[1] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		LayoutSharedData.goldToSpend = LevelUpViewManager.CostInHSForEvolve;
		SetText(new string[4]
		{
			"WOULD YOU LIKE TO EVOLVE",
			CommonData.FrameTextOrangeColorTag + HeroNames.GetHeroTypeToString((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp),
			CommonData.FrameTextColorTag + "BY PAYING TRIBUTE TO ODIN WITH ",
			CommonData.FrameTextOrangeColorTag + LevelUpViewManager.CostInHSForEvolve + " HERO SOULS" + CommonData.FrameTextColorTag + "?"
		});
		herosoul = new HeroSoulObject(IsSmallStone: false);
		heroImageEvolved = new GameObject();
		heroImageEvolved.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp, ref texturetodrawherowith, IsEvolved: true);
		heroImageEvolved.SetDrawOriginToCentre();
		heroImageEvolved.vLocation.X = 0f;
		heroImageEvolved.vLocation.Y = -50f;
		heroImageEvolved.scale = SceneData.PixelScale;
		heroImage = new GameObject();
		heroImage.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp, ref texturetodrawherowith);
		heroImage.SetDrawOriginToCentre();
		heroImage.vLocation.X = 0f;
		heroImage.vLocation.Y = -50f;
		heroImage.scale = SceneData.PixelScale;
		herosoul.vLocation = heroImage.vLocation;
		heroImage.vLocation.X -= 100f;
		heroImageEvolved.vLocation.X += 100f;
		if (Sengine.ScreenRatioUpwardsMultiplier.Y > 0f)
		{
			float num = 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			num -= 100f;
			heroImageEvolved.vLocation.Y -= num;
			heroImage.vLocation.Y -= num;
			herosoul.vLocation.Y -= num;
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
		herosoul.UpdateHeroSoulObject(DeltaTime);
		if (backButton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			PremiumCurrencyManager.StartLerpingOffStatusBar = true;
			result = BUTTON_RESULT.BACK;
		}
		else if (yesButton.IsClicked(player.player.touchinput, Vector2.Zero))
		{
			result = BUTTON_RESULT.SENDHSOUL;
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
		herosoul.DrawHeroSoulObject(pointspritebatch, frameBox.vLocation);
		heroImageEvolved.Draw(pointspritebatch, texturetodrawherowith, frameBox.vLocation);
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.BACK_AND_YES, buttons);
	}
}
