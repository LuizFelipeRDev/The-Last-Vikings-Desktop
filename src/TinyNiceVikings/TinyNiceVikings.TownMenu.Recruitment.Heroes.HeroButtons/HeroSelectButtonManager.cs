using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

internal class HeroSelectButtonManager
{
	internal static Vector2 LocationForrSelectButton;

	private UITextButton SelectButton;

	private UITextButton LevelUpButton;

	private UITextButton EvolveButton;

	private LerpHandler_Float lerperTopButton;

	private LerpHandler_Float lerperBottomButton;

	private static float LerpTarget = 300f;

	public float ExtraForDetailView;

	private bool CurrentlySelectedHeroIsShowing;

	private static float ButtonSize = 70f;

	private static SelectedText selectedText;

	private int SelectedHeroIndex;

	private int HSCost;

	internal static bool BlockAllInput;

	internal static int SelectedJeroForLevellingUp;

	private float YHeightForText;

	private static Vector2 YPointButtonOne;

	private static Vector2 YPointButtonTwo;

	private bool UsingLevelUpButton;

	private bool UsingEvolveButton;

	private HeroSoulsTGT evolvetarget;

	public float ExtraDrawHeight;

	public bool UsingSoulTarget;

	private float HeightOfFrameTop;

	private float SelectedTextHeight;

	private float OneButtonHeight;

	public static float ExtraYForText;

	public static float YForInUseText;

	public HeroSelectButtonManager(float FramePositionY)
	{
		ExtraDrawHeight = 0f;
		string title = "EVOLVE ";
		LevelUpButton = new UITextButton(title, Sengine.UltraWideSreenDownardsMultiplier);
		LevelUpButton.SetText("LEVEL+");
		EvolveButton = new UITextButton(title, Sengine.UltraWideSreenDownardsMultiplier);
		EvolveButton.SetText("EVOLVE");
		YHeightForText = 280f;
		YHeightForText = HeroTextManager.TopOfTextPosition - 0f;
		YHeightForText -= 200f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		YHeightForText += 200f;
		YHeightForText += 600f * Sengine.UltraWideSreenUpwardsMultiplier;
		YHeightForText -= 600f;
		float num = 405f;
		num = HeroTextManager.TopOfTextPosition + 94f;
		float num2 = 100f;
		LevelUpButton.vLocation = new Vector2(93f * Sengine.UltraWideSreenDownardsMultiplier, 0f);
		EvolveButton.vLocation.X = LevelUpButton.vLocation.X * Sengine.UltraWideSreenDownardsMultiplier;
		SelectButton = new UITextButton(title);
		SelectButton.SetText(Localization.GetText(1583));
		num2 = 100f;
		num = HeroTextManager.TopOfTextPosition + 19f;
		SelectButton.vLocation = new Vector2(93f, num - (num2 + num2 * Sengine.ScreenRatioUpwardsMultiplier.Y));
		SelectButton.vLocation.Y = FramePositionY + 130f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		YPointButtonOne.Y = SelectButton.vLocation.Y + 60f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		YPointButtonTwo.Y = YPointButtonOne.Y + 60f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		OneButtonHeight = 60f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		SelectButton.vLocation.X *= Sengine.UltraWideSreenDownardsMultiplier;
		lerperTopButton = new LerpHandler_Float();
		lerperBottomButton = new LerpHandler_Float();
		lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
		lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
		ExtraForDetailView = 0f;
		BlockAllInput = false;
		selectedText = new SelectedText();
		SelectedTextHeight = selectedText.GetHeight();
		HeightOfFrameTop = 250f;
		HeightOfFrameTop = HeroTextManager.TopOfTextPosition - 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		HeightOfFrameTop += 550f * Sengine.UltraWideSreenUpwardsMultiplier;
		HeightOfFrameTop -= 550f;
	}

	public void PlayerTappedThisHero(int HeroIndex, Player player, HSData hsdata)
	{
		SelectedJeroForLevellingUp = HeroIndex;
		ExtraForDetailView = 0f;
		SelectedHeroIndex = HeroIndex;
		CurrentlySelectedHeroIsShowing = false;
		UsingLevelUpButton = false;
		UsingEvolveButton = false;
		ExtraYForText = 0f;
		YForInUseText = 0f;
		if (player.herostatusinfo.herostatuses[HeroIndex].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound)
		{
			lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
			lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
		}
		else if (player.herostatusinfo.herostatuses[HeroIndex].Getherocollectedstatus() == HeroCollectedState.FoundAndDead)
		{
			lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, 0f, 3f);
			SelectButton.SetText(Localization.GetText(1584));
			SelectButton.SetToGreen();
			lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
			ExtraForDetailView = ButtonSize * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else
		{
			if (player.herostatusinfo.IsThisHeroReadyToLevelUp(HeroIndex) && player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel() < HeroData.MaximumHeroLevel_StartsAtZero)
			{
				ExtraForDetailView = ButtonSize * Sengine.ScreenRatioUpwardsMultiplier.Y;
				UsingLevelUpButton = true;
				ExtraYForText += OneButtonHeight;
			}
			else
			{
				lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f, ForceResetSpeed: true);
			}
			if (HeroIndex == player.herostatusinfo.PrimarySelectedHeroID)
			{
				CurrentlySelectedHeroIsShowing = true;
				lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, 0f, 3f, ForceResetSpeed: true);
			}
			else
			{
				lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, 0f, 3f, ForceResetSpeed: true);
				SelectButton.SetText(Localization.GetText(1399));
				SelectButton.SetToGreen(toGreen: false);
			}
			HSCost = hsdata.GetSSForEvolution((HEROTYPE)HeroIndex);
			if (HSCost <= player.inventory.GetHeroSouls(QuickGet: true) && player.herostatusinfo.herostatuses[HeroIndex].GetEvolutionLevel() == 0)
			{
				UsingEvolveButton = true;
				ExtraYForText += OneButtonHeight;
			}
			UsingSoulTarget = false;
			if (!UsingEvolveButton && player.herostatusinfo.herostatuses[HeroIndex].GetEvolutionLevel() == 0)
			{
				int sSForEvolution = hsdata.GetSSForEvolution((HEROTYPE)HeroIndex);
				evolvetarget = new HeroSoulsTGT(sSForEvolution);
				UsingSoulTarget = true;
			}
			if (UsingEvolveButton || UsingLevelUpButton || UsingSoulTarget)
			{
				lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, 0f, 3f, ForceResetSpeed: true);
				if (UsingLevelUpButton)
				{
					LevelUpButton.vLocation.Y = YPointButtonOne.Y;
				}
				if (UsingEvolveButton || UsingSoulTarget)
				{
					EvolveButton.vLocation.Y = YPointButtonOne.Y;
					if (UsingLevelUpButton)
					{
						EvolveButton.vLocation.Y = YPointButtonTwo.Y;
					}
					if (evolvetarget != null)
					{
						evolvetarget.vLocation.Y = EvolveButton.vLocation.Y;
					}
				}
			}
			ExtraForDetailView += ButtonSize * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		ExtraDrawHeight = HeightOfFrameTop;
		ExtraDrawHeight += SelectedTextHeight;
		if (UsingSoulTarget)
		{
			ExtraDrawHeight += 60f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}

	internal void AddKeyboardFocusTargets(float detailViewDrag, System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		if (lerperTopButton.Value == 0f && !CurrentlySelectedHeroIsShowing && detailViewDrag > -50f)
		{
			AddKeyboardFocusTarget(SelectButton, detailViewDrag, targets);
		}
		if (lerperBottomButton.Value == 0f)
		{
			if (UsingLevelUpButton && detailViewDrag > -100f)
			{
				AddKeyboardFocusTarget(LevelUpButton, detailViewDrag, targets);
			}
			if (UsingEvolveButton && detailViewDrag + ExtraDrawHeight > -100f)
			{
				AddKeyboardFocusTarget(EvolveButton, detailViewDrag, targets);
			}
		}
	}

	private static void AddKeyboardFocusTarget(UIButton button, float detailViewDrag, System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		if (!button.bActive)
		{
			return;
		}
		Vector2 center = button.vLocation + new Vector2(0f, detailViewDrag);
		Vector2 size = new Vector2((float)button.DrawRect.Width * button.scale, (float)button.DrawRect.Height * button.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.ScreenRatioUpwardsMultiplier.Y);
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false));
	}

	public void UpdateHeroButtonManager(Player player, float DeltaTime, float DetailViewDrag, out int SelectedThisHeroIndex)
	{
		SelectedThisHeroIndex = -1;
		if (LevelUpViewManager.HackTacularBoolForPostLevelUp)
		{
			lerperBottomButton.SetLerp(SetStartingSize: true, LerpTarget, LerpTarget, 3f);
			LevelUpViewManager.HackTacularBoolForPostLevelUp = false;
		}
		lerperTopButton.UpdateLerpHandler(DeltaTime);
		lerperBottomButton.UpdateLerpHandler(DeltaTime);
		if (lerperTopButton.Value == 0f && DetailViewDrag > -50f)
		{
			bool flag = SelectButton.IsClicked(player.player.touchinput, new Vector2(0f, DetailViewDrag));
			if (!CurrentlySelectedHeroIsShowing && flag)
			{
				player.herostatusinfo.SelectThisHeroForSinglePlayerBattle(SelectedHeroIndex);
				player.annalyicsSaveFlags.ClickedUseButtonOnHero();
				SelectedThisHeroIndex = SelectedHeroIndex;
				CurrentlySelectedHeroIsShowing = true;
				lerperTopButton.SetLerp(SetStartingSize: true, LerpTarget, 0f, 3f, ForceResetSpeed: true);
			}
		}
		if (lerperBottomButton.Value == 0f)
		{
			if (DetailViewDrag > -100f && UsingLevelUpButton && LevelUpButton.IsClicked(player.player.touchinput, new Vector2(0f, DetailViewDrag)))
			{
				BlockAllInput = true;
				LevelUpViewManager.GoldCostForLevelUp = Game1.levelupcosts.GetHeroLevelUpCostAsLootList(player, SelectedHeroIndex);
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.HeroLevelUp, Game1.levelupcosts.GetHeroLevelUpCostAsLootList(player, SelectedHeroIndex));
			}
			if (UsingEvolveButton && DetailViewDrag + ExtraDrawHeight > -100f && EvolveButton.IsClicked(player.player.touchinput, new Vector2(0f, DetailViewDrag)))
			{
				BlockAllInput = true;
				LevelUpViewManager.HeroIDForEvolve = SelectedHeroIndex;
				LevelUpViewManager.CostInHSForEvolve = HSCost;
				LootList lootList = new LootList(UseCon: true);
				lootList.AddLootEntry(LootType.heroSoul, HSCost);
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.HeroEvolve, lootList);
			}
		}
	}

	public void DrawHeroButtonManager(SpriteBatch pointspritebatch, Vector2 Offset, float DetailViewDrag = 0f)
	{
		Offset.Y += DetailViewDrag;
		if (lerperTopButton.Value < 200f && !CurrentlySelectedHeroIsShowing)
		{
			SelectButton.DrawButton(pointspritebatch, Offset + new Vector2(0f - lerperTopButton.Value, 0f));
			if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.None)
			{
				LocationForrSelectButton = SelectButton.vLocation + Offset + new Vector2(0f - lerperTopButton.Value);
			}
		}
		if (lerperBottomButton.Value < 200f && UsingLevelUpButton)
		{
			LevelUpButton.DrawButton(pointspritebatch, Offset + new Vector2(0f - lerperBottomButton.Value, YForInUseText));
		}
		if (CurrentlySelectedHeroIsShowing)
		{
			selectedText.DrawSelectedText(pointspritebatch, Offset + new Vector2(0f - lerperTopButton.Value, HeightOfFrameTop));
		}
		if (lerperBottomButton.Value < 200f && UsingEvolveButton)
		{
			EvolveButton.DrawButton(pointspritebatch, Offset + new Vector2(0f - lerperBottomButton.Value, YForInUseText));
		}
		else if (lerperBottomButton.Value < 200f && UsingSoulTarget)
		{
			evolvetarget.vLocation.Y = 0f;
			evolvetarget.DrawHeroSoulsTGT(pointspritebatch, Offset + new Vector2(0f - lerperBottomButton.Value, HeightOfFrameTop + SelectedTextHeight + YForInUseText));
		}
	}
}
