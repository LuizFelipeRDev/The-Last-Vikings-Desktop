using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.Heroes;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.ReservedWepaonsGrid;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;

internal class WeaponsRackManager
{
	public HeroViewFrame weaponrackframe;

	private Vector2 FramePosition;

	public Vector2 ExtraOffset;

	private bool ExtraOffsetHasBeenSet;

	public Vector2 CurrentOffset;

	public WeaponsInReserveManager weaponsreserve;

	private float swapToWeaponsButtonX;

	public HeroWeaponDragController dragcontroller;

	public bool IsTryingToDrag;

	public int IndexOfDraggedIcon;

	internal bool IsOffsetSettled => Math.Abs(ExtraOffset.X - FramePosition.X) < 0.5f && Math.Abs(ExtraOffset.Y - FramePosition.Y) < 0.5f;

	private Vector2 IconPositionOrigin;

	public WeaponsRackManager(float ParentScale, Player player, Vector2 _TopLeft, Vector2 _SizeOfZone)
	{
		IsTryingToDrag = false;
		weaponrackframe = new HeroViewFrame(ParentScale, _IsForWeaponsRack: true);
		FramePosition = new Vector2(83f, 237f) * ParentScale;
		FramePosition.Y = Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight;
		FramePosition.Y -= 170f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		float StartYForFocusedIcon = 0f;
		weaponsreserve = new WeaponsInReserveManager(player, ParentScale, _IsForPostRaid: false, out StartYForFocusedIcon);
		if (StartYForFocusedIcon != 0f)
		{
			StartYForFocusedIcon = Math.Max(0f, StartYForFocusedIcon - Sengine.ReferenceScreenRes.Y * 0.45f);
		}
		dragcontroller = new HeroWeaponDragController((float)weaponrackframe.DrawRect.Height * weaponrackframe.scale * Sengine.ScreenRationReductionMultiplier.Y, weaponsreserve.FullheightOfAllIcons, weaponrackframe.vLocation, new Vector2(weaponrackframe.DrawRect.X, weaponrackframe.DrawRect.Y), StartYForFocusedIcon);
	}

	public void ResetIcons(Player player, Weapon weapon, bool ResetAll)
	{
		weaponsreserve.ResetIcons(weapon, player, ResetAll);
	}

	public void LerpOff()
	{
	}

	public void UpdateUnEquippedWeaponsManager(float DeltaTime, Vector2 _CurrentOffset, float _swapToWeaponsButtonX, TouchInput touchinput, bool BlockVerticalDrag_IconIsBeingDragged, bool FullScreenLerpIsActive, Player player)
	{
		SetUpOffset(CurrentOffset);
		bool flag = weaponrackframe.UpdateHeroViewFrame(touchinput, _CurrentOffset + ExtraOffset);
		swapToWeaponsButtonX = _swapToWeaponsButtonX;
		CurrentOffset = _CurrentOffset;
		ExtraOffsetHasBeenSet = false;
		weaponsreserve.UpdateWeaponsInReserveManager(DeltaTime, BlockVerticalDrag_IconIsBeingDragged, _CurrentOffset + ExtraOffset + dragcontroller.CurrentOffset, touchinput, ref IsTryingToDrag, ref IndexOfDraggedIcon, FullScreenLerpIsActive, player, out var ResetIconsNow_usedForCancellingNew, flag);
		if (ResetIconsNow_usedForCancellingNew)
		{
			ResetIcons(player, Weapon.None, ResetAll: true);
		}
		if (!BlockVerticalDrag_IconIsBeingDragged)
		{
			dragcontroller.UpdateHeroWeaponDragController(touchinput, _CurrentOffset + ExtraOffset);
		}
		if (flag)
		{
			touchinput.EmptyTouchInput();
		}
	}

	private void SetUpOffset(Vector2 MainOffset)
	{
		if (!ExtraOffsetHasBeenSet)
		{
			ExtraOffsetHasBeenSet = true;
			ExtraOffset = MainOffset + CurrentOffset + FramePosition;
			if (weaponrackframe.vLocation.X + ExtraOffset.X > swapToWeaponsButtonX)
			{
				ExtraOffset.X -= weaponrackframe.vLocation.X + ExtraOffset.X - swapToWeaponsButtonX;
			}
		}
	}

	public void PreDrawUnEquippedWeaponsManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		if (!ExtraOffsetHasBeenSet)
		{
			SetUpOffset(Offset);
		}
		weaponrackframe.PreDrawHeroViewFrame(pointspritebatch, Offset + ExtraOffset);
		weaponsreserve.DrawWeaponsInReserveManager(pointspritebatch, Offset + ExtraOffset + dragcontroller.CurrentOffset, BlockingDragBecauseIconIsBeingDragged);
	}

	public void DrawUnEquippedWeaponsManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockVerticalDrag_IconIsBeingDragged)
	{
		if (!ExtraOffsetHasBeenSet)
		{
			SetUpOffset(Offset);
		}
		weaponrackframe.DrawHeroViewFrame(pointspritebatch, Offset + ExtraOffset);
	}
}
