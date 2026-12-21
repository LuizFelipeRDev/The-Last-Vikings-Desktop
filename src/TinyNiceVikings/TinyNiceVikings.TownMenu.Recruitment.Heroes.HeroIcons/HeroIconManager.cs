using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.ReservedWepaonsGrid;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroIconManager
{
	public List<HeroIcon> heroicons;

	private static Vector2 TopLeftOffset;

	public float FullheightOfAllIcons;

	private bool IsForReveal;

	private int AutoSelectThisHero;

	private float ParentScale;

	private bool IsForHeroPartyPVPAssignment;

	private const float HeroScrollPadding = 4f;

	// HeroViewFrame draws the base bar's rows 0-2 and 97-101 over the
	// hero icons; only rows 3-96 are the transparent opening.
	private const float HeroApertureTopSourceY = 3f;

	private const float HeroApertureBottomSourceY = 97f;

	private const float HeroBaseBarOffsetY = 18f;

	public HeroIconManager(Player player, float _ParentScale, bool _IsForReveal, ref HSData hsdata, out float HeightOfFirstNew, out float HeightOfFirstUpgrade, bool _IsForHeroPartyPVPAssignment, bool IsForLandBattleSiegeTower)
	{
		AutoSelectThisHero = -1;
		IsForHeroPartyPVPAssignment = _IsForHeroPartyPVPAssignment;
		ParentScale = _ParentScale;
		HeightOfFirstUpgrade = -1f;
		HeightOfFirstNew = -1f;
		TopLeftOffset = new Vector2(60f, 64f);
		TopLeftOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		IsForReveal = _IsForReveal;
		heroicons = new List<HeroIcon>();
		int num = 0;
		int num2 = 5;
		int num3 = 0;
		float num4 = -1f;
		float num5 = -1f;
		float num6 = 12f;
		float num7 = WeaponsInReserveManager.WidthOfZone * ParentScale / (float)(num2 + 1);
		if (hsdata == null)
		{
			hsdata = new HSData();
		}
		List<int> heroDisplayIndexesForStore = HeroData.GetHeroDisplayIndexesForStore(player);
		for (int i = 0; i < heroDisplayIndexesForStore.Count; i++)
		{
			EVOLUTIONTYPE evoType = GetEvoType(player, heroDisplayIndexesForStore[i], hsdata);
			HeroIcon heroIcon = new HeroIcon((HEROTYPE)heroDisplayIndexesForStore[i], player, _IsForBeachBattle: false, IsForReveal, player.herostatusinfo.herostatuses[i].CheckIsreadyToLevelUp(i), evoType);
			if (IsForLandBattleSiegeTower)
			{
				heroIcon.SetUpForSiegeTowerView();
			}
			if (num4 < 0f)
			{
				num4 = WeaponsInReserveManager.WidthOfZone * ParentScale / (float)num2;
				num5 = (float)heroIcon.iconframe.DrawRect.Height * heroIcon.iconframe.scale;
			}
			heroIcon.vLocation = TopLeftOffset + new Vector2(num4 * 0.5f + (float)num * num4, num6 + num5 * 0.5f + (float)num3 * (num6 + num5) * Sengine.ScreenRatioUpwardsMultiplier.Y);
			if (HeightOfFirstUpgrade == -1f && heroIcon.ShowingLevelUp)
			{
				HeightOfFirstUpgrade = heroIcon.vLocation.Y;
			}
			if (HeightOfFirstNew == -1f && player.herostatusinfo.herostatuses[i].IsNew)
			{
				HeightOfFirstNew = heroIcon.vLocation.Y;
			}
			num++;
			if (num == num2)
			{
				num = 0;
				num3++;
			}
			if (IsForHeroPartyPVPAssignment)
			{
				heroIcon.DeactivateFloatingOverlays();
			}
			heroicons.Add(heroIcon);
		}
		FullheightOfAllIcons = (float)(num3 + 2) * (num6 + num5) * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	private EVOLUTIONTYPE GetEvoType(Player player, int HeroIndex, HSData hsdata)
	{
		EVOLUTIONTYPE result = EVOLUTIONTYPE.None;
		try
		{
			if (HeroIndex >= 0 && player.herostatusinfo.herostatuses[HeroIndex].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
			{
				if (player.herostatusinfo.herostatuses[HeroIndex].GetEvolutionLevel() == 0)
				{
					if (player.inventory.GetHeroSouls(QuickGet: true) >= hsdata.GetSSForEvolution((HEROTYPE)HeroIndex))
					{
						result = EVOLUTIONTYPE.CanEvolveToLevelone;
					}
				}
				else
				{
					result = EVOLUTIONTYPE.IsLevelOne;
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public float AutoSelectActiveHero(Player player)
	{
		float result = 0f;
		for (int i = 0; i < heroicons.Count; i++)
		{
			if (heroicons[i].SHowingSelectedStatus && heroicons[i].selectedstatusicon.ShowingSinglePlayer)
			{
				AutoSelectThisHero = i;
				result = heroicons[i].vLocation.Y;
			}
		}
		return result;
	}

	public void ResetHeroIcons(Player player, bool ResetForPVPArmyAssignment = false)
	{
		for (int i = 0; i < heroicons.Count; i++)
		{
			heroicons[i].SetUp((HEROTYPE)i, player, _IsForBeachBattle: false, IsForReveal, player.herostatusinfo.herostatuses[i].CheckIsreadyToLevelUp(i));
			if (ResetForPVPArmyAssignment)
			{
				heroicons[i].AdditionSetUpForPVPArmyAssignmentScreen();
			}
		}
	}

	public void CheckEvolutionIcons(Player player, HSData hsdata)
	{
		if (hsdata == null)
		{
			hsdata = new HSData();
		}
		for (int i = 0; i < heroicons.Count; i++)
		{
			EVOLUTIONTYPE evoType = GetEvoType(player, (int)heroicons[i].herotype, hsdata);
			heroicons[i].CheckEvolutionStatus(evoType);
		}
	}

	internal void AddKeyboardFocusTargets(Vector2 iconBaseOffset, Vector2 frameTopLeft, HeroViewFrame frame, HeroWeaponDragController dragController, List<KeyboardFocusTarget> targets)
	{
		Vector2 frameSize = new Vector2((float)frame.DrawRect.Width * frame.scale, 120f * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		GetHeroAperture(frameTopLeft, frame, out float apertureTop, out float apertureBottom);
		for (int i = 0; i < heroicons.Count; i++)
		{
			HeroIcon heroicon = heroicons[i];
			Vector2 center = iconBaseOffset + dragController.CurrentOffset + heroicon.vLocation;
			Vector2 size = GetHeroIconSize(heroicon);
			int iconIndex = i;
			KeyboardFocusTarget target = KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false);
			target.IsVisible = IsHeroIconInFrame(center, size.Y, frameTopLeft, frameSize, apertureTop, apertureBottom);
			target.OnFocused = delegate
			{
				EnsureHeroIconVisible(iconIndex, iconBaseOffset, frameTopLeft, frame, dragController);
				RefreshHeroTarget(iconIndex, iconBaseOffset, dragController, target);
			};
			targets.Add(target);
		}
	}

	internal float GetNeededScrollDrag(Vector2 iconBaseOffset, Vector2 frameTopLeft, HeroViewFrame frame)
	{
		if (heroicons.Count == 0)
		{
			return 0f;
		}
		HeroIcon lastIcon = heroicons[0];
		for (int i = 1; i < heroicons.Count; i++)
		{
			if (heroicons[i].vLocation.Y > lastIcon.vLocation.Y)
			{
				lastIcon = heroicons[i];
			}
		}
		GetHeroAperture(frameTopLeft, frame, out _, out float apertureBottom);
		float iconHeight = GetHeroIconSize(lastIcon).Y;
		float maxCenterY = apertureBottom - iconHeight * 0.5f - HeroScrollPadding;
		float lastCenterY = iconBaseOffset.Y + lastIcon.vLocation.Y;
		return System.Math.Max(0f, lastCenterY - maxCenterY);
	}

	private static Vector2 GetHeroIconSize(HeroIcon heroicon)
	{
		return new Vector2((float)heroicon.iconframe.DrawRect.Width * heroicon.iconframe.scale, (float)heroicon.iconframe.DrawRect.Height * heroicon.iconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	private static void GetHeroAperture(Vector2 frameTopLeft, HeroViewFrame frame, out float apertureTop, out float apertureBottom)
	{
		float baseBarTop = frameTopLeft.Y + HeroBaseBarOffsetY * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		float sourcePixelHeight = frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		apertureTop = baseBarTop + HeroApertureTopSourceY * sourcePixelHeight;
		apertureBottom = baseBarTop + HeroApertureBottomSourceY * sourcePixelHeight;
	}

	private static bool IsHeroIconInFrame(Vector2 center, float iconHeight, Vector2 frameTopLeft, Vector2 frameSize, float apertureTop, float apertureBottom)
	{
		if (center.Y < 0f || center.Y > Sengine.ReferenceScreenRes.Y)
		{
			return false;
		}
		float iconTop = center.Y - iconHeight * 0.5f;
		float iconBottom = center.Y + iconHeight * 0.5f;
		return center.X > frameTopLeft.X && center.X < frameTopLeft.X + frameSize.X && iconBottom > apertureTop && iconTop < apertureBottom;
	}

	private void EnsureHeroIconVisible(int iconIndex, Vector2 iconBaseOffset, Vector2 frameTopLeft, HeroViewFrame frame, HeroWeaponDragController dragController)
	{
		if (iconIndex < 0 || iconIndex >= heroicons.Count)
		{
			return;
		}
		GetHeroAperture(frameTopLeft, frame, out float apertureTop, out float apertureBottom);
		HeroIcon heroicon = heroicons[iconIndex];
		float iconHeight = GetHeroIconSize(heroicon).Y;
		float minCenterY = apertureTop + iconHeight * 0.5f + HeroScrollPadding;
		float maxCenterY = apertureBottom - iconHeight * 0.5f - HeroScrollPadding;
		if (maxCenterY < minCenterY)
		{
			float apertureCenterY = (apertureTop + apertureBottom) * 0.5f;
			minCenterY = apertureCenterY;
			maxCenterY = apertureCenterY;
		}
		float scrollY = dragController.CurrentOffset.Y;
		float centerY = iconBaseOffset.Y + scrollY + heroicon.vLocation.Y;
		float targetScrollY = scrollY;
		if (centerY < minCenterY)
		{
			targetScrollY += minCenterY - centerY;
		}
		else if (centerY > maxCenterY)
		{
			targetScrollY -= centerY - maxCenterY;
		}
		else
		{
			return;
		}
		dragController.SetScrollOffsetY(targetScrollY);
	}

	private void RefreshHeroTarget(int iconIndex, Vector2 iconBaseOffset, HeroWeaponDragController dragController, KeyboardFocusTarget target)
	{
		if (target == null || iconIndex < 0 || iconIndex >= heroicons.Count)
		{
			return;
		}
		HeroIcon heroicon = heroicons[iconIndex];
		Vector2 center = iconBaseOffset + dragController.CurrentOffset + heroicon.vLocation;
		target.Bounds = KeyboardFocusManager.MakeScreenRect(center, GetHeroIconSize(heroicon));
		target.TapPoint = center;
	}

	public void UpdateHeroIconManager(TouchInput touchinput, Vector2 ParentFramePosition, float DeltaTime, bool TouchIsInFrame, HSData hsdata, out HEROTYPE PressedThisHeroType, Player player)
	{
		if (LevelUpViewManager.HackTacularBoolForPostLevelUp)
		{
			CameraManager.HardSetCameraPosition(LevelUpViewManager.WorldPositionBeforeComingToLevelUp);
			ResetHeroIcons(player);
		}
		PressedThisHeroType = HEROTYPE.None;
		if (AutoSelectThisHero != -1)
		{
			PressedThisHeroType = (HEROTYPE)AutoSelectThisHero;
			heroicons[AutoSelectThisHero].SelectNow();
			AutoSelectThisHero = -1;
		}
		else
		{
			foreach (HeroIcon heroicon in heroicons)
			{
				if (!heroicon.UpdateHeroIcon(Vector2.Zero + ParentFramePosition, touchinput, DeltaTime, TouchIsInFrame))
				{
					continue;
				}
				PressedThisHeroType = heroicon.herotype;
				foreach (HeroIcon heroicon2 in heroicons)
				{
					if (heroicon2 != heroicon)
					{
						heroicon2.Deselect();
					}
				}
			}
		}
		if (PressedThisHeroType != HEROTYPE.None)
		{
			touchinput.EmptyTouchInput();
		}
	}

	public void CancelNewStatus(int HeroIndex)
	{
		if (HeroIndex < heroicons.Count)
		{
			heroicons[HeroIndex].CancelIsNew();
		}
	}

	public void SetUpSelectedTick(int HeroIndexSelectedToBecomePrimary)
	{
		foreach (HeroIcon heroicon in heroicons)
		{
			if (heroicon.herotype == (HEROTYPE)HeroIndexSelectedToBecomePrimary)
			{
				heroicon.SetAsSelectedPrimaryHero();
			}
			else
			{
				heroicon.SetAsSelectedPrimaryHero(IsSelect: false);
			}
		}
	}

	public void UpdateHeroIconManagerForReveal(float DeltaTime)
	{
		if (IsForReveal)
		{
			for (int i = 0; i < heroicons.Count; i++)
			{
				heroicons[i].UpdateForReveal(DeltaTime);
			}
		}
	}

	public void DrawHeroIconManager(SpriteBatch pointspritebatch, Vector2 ParentFramePosition)
	{
		for (int i = 0; i < heroicons.Count; i++)
		{
			if (heroicons[i].vLocation.Y + ParentFramePosition.Y < Sengine.ReferenceScreenRes.Y && heroicons[i].vLocation.Y + ParentFramePosition.Y > 0f)
			{
				heroicons[i].DrawHeroIcon(pointspritebatch, ParentFramePosition);
			}
		}
		if (!IsForReveal)
		{
			return;
		}
		for (int j = 0; j < heroicons.Count; j++)
		{
			if (heroicons[j].vLocation.Y + ParentFramePosition.Y < Sengine.ReferenceScreenRes.Y && heroicons[j].vLocation.Y + ParentFramePosition.Y > 0f)
			{
				heroicons[j].PostDrawHeroIconForReveal(pointspritebatch, ParentFramePosition);
			}
		}
	}
}
