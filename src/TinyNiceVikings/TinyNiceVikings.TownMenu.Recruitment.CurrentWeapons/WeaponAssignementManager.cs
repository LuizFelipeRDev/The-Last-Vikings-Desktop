using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.WeaponMergeReveal;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class WeaponAssignementManager
{
	private IconDragController icondragcontroller;

	private WeaponsRackManager inventory_weaponsrack;

	private CurrentWeaponsManager currentweaponsmanager;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private Vector2 FranePosition;

	private SwapButton swapbutton;

	private SwapButton swapToHeroesbutton;

	public bool SwitchingPage;

	internal static bool ResetIconsNow = false;

	public WeaponAssignementManager(Player player, float ParentScale, bool IsFirstRun)
	{
		icondragcontroller = new IconDragController();
		lerper = new LerpHandler_Float();
		FranePosition = new Vector2(83f, 237f) * ParentScale;
		currentweaponsmanager = new CurrentWeaponsManager(ParentScale, player);
		inventory_weaponsrack = new WeaponsRackManager(ParentScale, player, currentweaponsmanager.activeweaponsframe.vLocation, new Vector2(currentweaponsmanager.activeweaponsframe.DrawRect.Width, currentweaponsmanager.activeweaponsframe.DrawRect.Height) * currentweaponsmanager.activeweaponsframe.scale);
		swapbutton = new SwapButton(ParentScale);
		swapToHeroesbutton = new SwapButton(ParentScale, IsForWeaponShortcut: false, IsForHeroes: true);
		SwitchingPage = false;
		if (IsFirstRun)
		{
			SetUpForFirstScreenAccess();
		}
		else
		{
			BringBackOn(ForceReset: true);
		}
	}

	public void SetUpForFirstScreenAccess()
	{
		swapbutton.initializeonNewScreen();
		swapToHeroesbutton.initializeonNewScreen();
	}

	public void BringBackOn(bool ForceReset)
	{
		lerper.SetLerp(ForceReset, 1024f, 0f, 3f, ForceResetSpeed: true);
	}

	private void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
	}

	public bool UpdateWeaponAssignementManager(float DeltaTime, Player player, Vector2 MainOffset, out bool ActivateHint)
	{
		ActivateHint = false;
		if (WeaponMergeRevealManager.ResetCameraFromSHowingWeaponMergeNow)
		{
			WeaponMergeRevealManager.ResetCameraFromSHowingWeaponMergeNow = false;
			CameraManager.HardSetCameraPosition(WeaponMergeRevealManager.WorldPosition);
			inventory_weaponsrack.ResetIcons(player, Weapon.None, ResetAll: true);
		}
		if (ResetIconsNow)
		{
			inventory_weaponsrack.ResetIcons(player, Weapon.None, ResetAll: true);
		}
		if (!SwitchingPage)
		{
			icondragcontroller.UpdateIconDragController(player.player.touchinput, inventory_weaponsrack, currentweaponsmanager.activeweaponsframe.activeweaponmanager, MainOffset + inventory_weaponsrack.ExtraOffset + inventory_weaponsrack.dragcontroller.CurrentOffset, currentweaponsmanager.activeweaponsframe.activeweaponmanager.BaseOffsetForIconsOnEquippedMenu + (MainOffset - Offset), DeltaTime, player);
		}
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		inventory_weaponsrack.UpdateUnEquippedWeaponsManager(DeltaTime, Offset, swapbutton.vLocation.X, player.player.touchinput, icondragcontroller.IsDraggingIconHorizontally, MainOffset != Vector2.Zero, player);
		bool flag = swapbutton.UpdateSwapButton(Offset, player, DeltaTime);
		bool flag2 = swapToHeroesbutton.UpdateSwapButton(Offset, player, DeltaTime);
		currentweaponsmanager.UpdateWeaponsRackManager(DeltaTime, MainOffset - Offset, player.player.touchinput, icondragcontroller.IsDraggingIconHorizontally, out var tapweaponresult, player, inventory_weaponsrack, out ActivateHint);
		if (tapweaponresult != TryToAssignWeaponResult.None)
		{
			icondragcontroller.MakeNewPopUpMessage(tapweaponresult, player);
		}
		if ((flag || flag2) && !SwitchingPage)
		{
			if (flag)
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Recruit;
			}
			else
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Hero;
			}
			SwitchToOtherPage();
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
		}
		if (SwitchingPage && lerper.Value > 900f)
		{
			result = true;
			SwitchingPage = false;
		}
		return result;
	}

	private void SwitchToOtherPage()
	{
		if (!SwitchingPage)
		{
			SwitchingPage = true;
			LerpOff();
		}
	}

	public void PlayerIniatedExitBackToTown()
	{
		swapbutton.LerpOffFinalExit();
		swapToHeroesbutton.LerpOffFinalExit();
	}

	public void PreFrameDrawWeaponAssignmentManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		inventory_weaponsrack.PreDrawUnEquippedWeaponsManager(pointspritebatch, MainOffset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		currentweaponsmanager.PreDrawWeaponsRackManager(pointspritebatch, MainOffset - Offset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
	}

	public void DrawWeaponAssignementManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		inventory_weaponsrack.DrawUnEquippedWeaponsManager(pointspritebatch, MainOffset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		currentweaponsmanager.DrawWeaponsRackManager(pointspritebatch, MainOffset - Offset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		swapbutton.DrawSwapButton(pointspritebatch);
		swapToHeroesbutton.DrawSwapButton(pointspritebatch);
		icondragcontroller.DrawIconDragController(pointspritebatch);
	}
}
