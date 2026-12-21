using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailTab;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes;

internal class HeroViewManager
{
	private SwapButton swapToWeaponsButton;

	private SwapButton SwapToRecruitButton;

	private LerpHandler_Float lerper;

	private Vector2 CurrentOffset;

	private Vector2 FramePosition;

	private HeroViewFrame heroviewframe;

	private Vector2 ExtraOffset;

	private bool ExtraOffsetHasBeenSet;

	private HeroIconManager heroiconmanager;

	public bool IsExiting;

	private HeroWeaponDragController dragcontroller;

	private HeroSelectButtonManager herobuttons;

	private HeroDetailViewManager herodetailviewmanager;

	private SouldStoneHUDManager soulstonedisplay;

	private HeroDetailTabManager herotab;

	private bool TabIsActive;

	private Vector2 WideScrrenOffsetForIcons;

	private HEROTYPE LastSelectedherotype;

	private TutorialPointers tutorialpointers;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	public HeroViewManager(float ParentScale, Player player, bool IsFirstRun, ref HSData hsdata)
	{
		heroviewframe = new HeroViewFrame(ParentScale);
		herodetailviewmanager = new HeroDetailViewManager(ParentScale, player);
		FramePosition = new Vector2(83f, 237f) * ParentScale;
		FramePosition.Y = Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight;
		FramePosition.Y -= 170f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		swapToWeaponsButton = new SwapButton(ParentScale, IsForWeaponShortcut: true);
		SwapToRecruitButton = new SwapButton(ParentScale);
		lerper = new LerpHandler_Float();
		CurrentOffset = new Vector2(1024f, 0f);
		heroiconmanager = new HeroIconManager(player, ParentScale, _IsForReveal: false, ref hsdata, out var HeightOfFirstNew, out var HeightOfFirstUpgrade, _IsForHeroPartyPVPAssignment: false, IsForLandBattleSiegeTower: false);
		float num = Math.Max(HeightOfFirstNew, HeightOfFirstUpgrade);
		dragcontroller = new HeroWeaponDragController(_TargetY: (!(num > -1f)) ? 0f : (num - Sengine.ReferenceScreenRes.Y * 0.45f), HeightOfBox: (float)heroviewframe.DrawRect.Height * heroviewframe.scale, EntireHeightOfIcons: heroiconmanager.FullheightOfAllIcons - 350f, _TopLeft: heroviewframe.vLocation, _SizeOfZone: new Vector2(heroviewframe.DrawRect.Width, heroviewframe.DrawRect.Height) * heroviewframe.scale);
		if (IsFirstRun)
		{
			SetUpForFirstScreenAccess();
		}
		else
		{
			BringBackOn(ForceReset: true);
		}
		herobuttons = new HeroSelectButtonManager(FramePosition.Y);
		float num2 = heroiconmanager.AutoSelectActiveHero(player);
		num2 = ((!(num2 > 140f)) ? 0f : (num2 - 140f));
		dragcontroller.ExtraForScreenRatio = 0f;
		dragcontroller.SetNewDrag(0f - num2 + dragcontroller.ExtraForScreenRatio);
		soulstonedisplay = new SouldStoneHUDManager(player);
		TabIsActive = false;
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.None)
		{
			tutorialpointers = new TutorialPointers();
		}
		WideScrrenOffsetForIcons = Vector2.Zero;
		WideScrrenOffsetForIcons.Y += 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		WideScrrenOffsetForIcons.Y -= 100f;
		dragcontroller.EnsureScrollDragLimit(heroiconmanager.GetNeededScrollDrag(WideScrrenOffsetForIcons + FramePosition, heroviewframe.vLocation + FramePosition, heroviewframe));
	}

	public void SetUpForFirstScreenAccess()
	{
		swapToWeaponsButton.initializeonNewScreen();
		SwapToRecruitButton.initializeonNewScreen();
	}

	public void BringBackOn(bool ForceReset)
	{
		lerper.SetLerp(ForceReset, 1024f, 0f, 3f, ForceResetSpeed: true);
	}

	public bool UpdateHeroViewManager(float DeltaTime, Player player, out bool ActivateTipText, HSData hsdata)
	{
		if (HeroSelectButtonManager.BlockAllInput)
		{
			player.player.touchinput.EmptyTouchInput();
		}
		bool result = false;
		ActivateTipText = false;
		if (TabIsActive)
		{
			RegisterTabKeyboardFocus(player);
			if (herotab.UpdateHeroDetailTabManager(player, DeltaTime))
			{
				TabIsActive = false;
			}
		}
		if (!TabIsActive)
		{
			bool forceDragStartedInFrame = heroviewframe.UpdateHeroViewFrame(player.player.touchinput, ExtraOffset, CheckDrag: true);
			dragcontroller.UpdateHeroWeaponDragController(player.player.touchinput, ExtraOffset, OverrideDragStart: true, forceDragStartedInFrame);
			ExtraOffsetHasBeenSet = false;
			lerper.UpdateLerpHandler(DeltaTime);
			CurrentOffset = new Vector2(lerper.Value, 0f);
			RegisterKeyboardFocus(player);
			bool flag = heroviewframe.UpdateHeroViewFrame(player.player.touchinput, ExtraOffset);
			bool flag2 = swapToWeaponsButton.UpdateSwapButton(Vector2.Zero, player, DeltaTime);
			bool flag3 = SwapToRecruitButton.UpdateSwapButton(Vector2.Zero, player, DeltaTime);
			heroiconmanager.UpdateHeroIconManager(player.player.touchinput, WideScrrenOffsetForIcons + ExtraOffset + dragcontroller.CurrentOffset, DeltaTime, flag, hsdata, out var PressedThisHeroType, player);
			if (PressedThisHeroType != HEROTYPE.None)
			{
				LastSelectedherotype = PressedThisHeroType;
				if (player.herostatusinfo.TryToCancelNewStatus((int)PressedThisHeroType))
				{
					heroiconmanager.CancelNewStatus((int)PressedThisHeroType);
				}
				herobuttons.PlayerTappedThisHero((int)PressedThisHeroType, player, hsdata);
				if (FlagSettings.UseNewHeroTabInHeroView)
				{
					herotab = new HeroDetailTabManager(PressedThisHeroType, player);
					TabIsActive = true;
				}
			}
			herobuttons.UpdateHeroButtonManager(player, DeltaTime, herodetailviewmanager.detailviewframe.herotextmangr.herotextdragcontroller.CurrentOffset.Y, out var SelectedThisHeroIndex);
			if (SelectedThisHeroIndex > -1)
			{
				heroiconmanager.SetUpSelectedTick(SelectedThisHeroIndex);
				player.SaveThisPlayer();
			}
			if (LevelUpViewManager.CheckEvolution_HackOnReturnToPreviousView)
			{
				LevelUpViewManager.CheckEvolution_HackOnReturnToPreviousView = false;
				PressedThisHeroType = LastSelectedherotype;
				heroiconmanager.CheckEvolutionIcons(player, hsdata);
				herobuttons.PlayerTappedThisHero((int)PressedThisHeroType, player, hsdata);
			}
			ActivateTipText = herodetailviewmanager.UpdateDetailViewManager(DeltaTime, PressedThisHeroType, player, ExtraOffset, herobuttons.ExtraForDetailView);
			if (flag)
			{
				player.player.touchinput.EmptyTouchInput();
			}
			if ((flag2 || flag3) && !IsExiting)
			{
				if (flag2)
				{
					RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Weapons;
				}
				else
				{
					RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Recruit;
				}
				player.annalyicsSaveFlags.ExitedHeroShopAfterUse();
				IsExiting = true;
				herodetailviewmanager.LerpOn(LerpOff: true);
				lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
				soulstonedisplay.Exit();
			}
			if (IsExiting && lerper.Value >= 1000f)
			{
				result = true;
			}
			soulstonedisplay.UpdateSouldStoneHUDManager(DeltaTime, player);
			if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.None)
			{
				tutorialpointers.UpdateTutorialPointers(heroiconmanager, DeltaTime);
			}
		}
		return result;
	}

	private void RegisterTabKeyboardFocus(Player player)
	{
		focusTargets.Clear();
		Vector2 center = Sengine.ReferenceScreenRes * 0.5f;
		focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, Sengine.ReferenceScreenRes), center, useReleaseTap: false, useMultiTouchTap: true));
		KeyboardFocusManager.UpdatePanel("HeroViewTab", player, focusTargets);
	}

	private void RegisterKeyboardFocus(Player player)
	{
		focusTargets.Clear();
		bool isCentered = Math.Abs(ExtraOffset.X - FramePosition.X) < 0.5f && Math.Abs(ExtraOffset.Y - FramePosition.Y) < 0.5f;
		if (IsExiting || HeroSelectButtonManager.BlockAllInput || lerper.Value != 0f || dragcontroller.DragIconsIsActive || !isCentered)
		{
			KeyboardFocusManager.UpdatePanel("HeroView", player, focusTargets);
			return;
		}
		heroiconmanager.AddKeyboardFocusTargets(WideScrrenOffsetForIcons + ExtraOffset, heroviewframe.vLocation + ExtraOffset, heroviewframe, dragcontroller, focusTargets);
		float detailViewDrag = herodetailviewmanager.DetailViewDrag;
		herobuttons.AddKeyboardFocusTargets(detailViewDrag, focusTargets);
		herodetailviewmanager.AddKeyboardFocusTargets(focusTargets);
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipWeapon && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			swapToWeaponsButton.AddKeyboardFocusTargets(focusTargets);
			SwapToRecruitButton.AddKeyboardFocusTargets(focusTargets);
		}
		KeyboardFocusManager.UpdatePanel("HeroView", player, focusTargets);
	}

	public void PlayerIniatedExitBackToTown()
	{
		swapToWeaponsButton.LerpOffFinalExit();
		SwapToRecruitButton.LerpOffFinalExit();
		soulstonedisplay.Exit();
	}

	private void SetUpOffset(Vector2 MainOffset)
	{
		if (!ExtraOffsetHasBeenSet)
		{
			ExtraOffsetHasBeenSet = true;
			ExtraOffset = MainOffset + CurrentOffset + FramePosition;
			if (heroviewframe.vLocation.X + ExtraOffset.X > swapToWeaponsButton.vLocation.X)
			{
				ExtraOffset.X -= heroviewframe.vLocation.X + ExtraOffset.X - swapToWeaponsButton.vLocation.X;
			}
		}
	}

	public void PreDrawHeroViewManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		SetUpOffset(MainOffset);
		heroviewframe.PreDrawHeroViewFrame(pointspritebatch, ExtraOffset);
		heroiconmanager.DrawHeroIconManager(pointspritebatch, ExtraOffset + dragcontroller.CurrentOffset + WideScrrenOffsetForIcons);
		herodetailviewmanager.PreDrawDetailViewManager(pointspritebatch, MainOffset, herobuttons);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			tutorialpointers.DrawTutorialPointerOnSewyn(pointspritebatch, ExtraOffset + dragcontroller.CurrentOffset, MainOffset, BostDraw: false);
		}
	}

	public void DrawHeroViewManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		SetUpOffset(MainOffset);
		heroviewframe.DrawHeroViewFrame(pointspritebatch, ExtraOffset);
		herodetailviewmanager.DrawDetailViewManager(pointspritebatch, MainOffset);
		swapToWeaponsButton.DrawSwapButton(pointspritebatch);
		SwapToRecruitButton.DrawSwapButton(pointspritebatch);
		soulstonedisplay.DrawSouldStoneHUDManager(pointspritebatch, MainOffset);
		if (TabIsActive)
		{
			herotab.DrawHeroDetailTabManager(pointspritebatch);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			tutorialpointers.DrawTutorialPointerOnSewyn(pointspritebatch, ExtraOffset + dragcontroller.CurrentOffset, MainOffset, BostDraw: true);
		}
	}
}
