using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class WeaponIconWithStats : GameObject
{
	private NewWeaponFoundIcon newweaponfoundicon;

	public bool UsingNewWeaponFoundIcon;

	private NewWeaponFoundIcon weaponAboutToBreakIcon;

	public bool UsingWeaponBrokenIcon;

	private NewWeaponFoundIcon weaponCanBeMergedIcon;

	public bool UsingWeaponCanBeMergedIcon;

	public WeaponIconStatus weaponstatus;

	private RemainingBattleWearDisplay remainingweaponstrength;

	public WeaponIconFrame weaponiconframe;

	public WeaponImage weaponimage;

	private NewWeaponRevealComponent revealcomponent;

	private bool revealcomponentActive;

	private bool Selected;

	private AssignText assigntext;

	private bool UsingAssign;

	public bool IsGreen;

	public WeaponIconWithStats(int WeaponIndex, ViewType viewtype, PlayerInventory playerinventory, Player player)
	{
		UsingNewWeaponFoundIcon = false;
		revealcomponentActive = false;
		WeaponFrameType frametype = WeaponFrameType.Full;
		if (WeaponIndex == -1)
		{
			frametype = WeaponFrameType.Empty;
		}
		weaponiconframe = new WeaponIconFrame(WeaponIndex, frametype, viewtype, playerinventory, player);
		SetUp(WeaponIndex, viewtype, playerinventory, player);
		vLocation.X += (float)weaponiconframe.DrawRect.Width * weaponiconframe.scale * 0.5f;
		if (WeaponIndex > -1 && WeaponIndex < player.inventory.weaponsInventory.WeaponInventoryStatus.Length && player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].BattlesRemainingUntilDestroyed < ActiveWeapon.NumberOfBattlesRemainingUntilShowAlert && (player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve > 0 || player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].IsCurrentlyInUse))
		{
			ICONTYPE icontype = ICONTYPE.BrokenWeapon;
			if (player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].BattlesRemainingUntilDestroyed <= 0)
			{
				icontype = ICONTYPE.WeaponAboutTobreak;
			}
			weaponAboutToBreakIcon = new NewWeaponFoundIcon(icontype);
			UsingWeaponBrokenIcon = true;
		}
		if (viewtype == ViewType.ActiveWeaponsGrid && player.inventory.weaponsInventory.CanThisWeaponBeUpgraded(WeaponIndex))
		{
			weaponCanBeMergedIcon = new NewWeaponFoundIcon(ICONTYPE.WeaponCanBeUpgraded);
			UsingWeaponCanBeMergedIcon = true;
		}
	}

	public void SetGreen(bool SetGreen = true)
	{
		weaponiconframe.SetGreen(SetGreen);
		IsGreen = SetGreen;
	}

	public void AddAssignmentMesage()
	{
		assigntext = new AssignText();
		UsingAssign = true;
	}

	public void AddRevealComponent(Player player, int WeaponIndex)
	{
		if (revealcomponent == null)
		{
			revealcomponent = new NewWeaponRevealComponent();
		}
		revealcomponent.AddWeapon(weaponimage);
		revealcomponentActive = true;
		ICONTYPE icontype = ICONTYPE.NewWeapon;
		if (WeaponIndex > -1 && WeaponIndex < player.inventory.weaponsInventory.WeaponInventoryStatus.Length && player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve > 0)
		{
			icontype = ICONTYPE.PlusOne;
		}
		newweaponfoundicon = new NewWeaponFoundIcon(icontype);
		UsingNewWeaponFoundIcon = true;
	}

	public void SelectOrDeselect(bool SelectThisIcon)
	{
		Selected = SelectThisIcon;
	}

	public void SetUp(int WeaponIndex, ViewType viewtype, PlayerInventory playerinventory, Player player)
	{
		weaponstatus = GetWeaponStatus(WeaponIndex, viewtype, playerinventory);
		weaponimage = new WeaponImage(WeaponIndex, weaponstatus);
		UsingNewWeaponFoundIcon = false;
		if (WeaponIndex > -1 && WeaponIndex < playerinventory.weaponsInventory.WeaponInventoryStatus.Length)
		{
			if (playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].IsNew && menuStateManager.menustate == MenuState.TownHub && viewtype != ViewType.ActiveWeaponsGrid)
			{
				newweaponfoundicon = new NewWeaponFoundIcon(ICONTYPE.NewWeapon);
				UsingNewWeaponFoundIcon = true;
			}
			if (UsingWeaponCanBeMergedIcon && ((playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve > 0 && playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].IsCurrentlyInUse) || playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve > 1))
			{
				UsingWeaponCanBeMergedIcon = false;
			}
		}
		remainingweaponstrength = new RemainingBattleWearDisplay(WeaponIndex, viewtype, playerinventory);
		weaponiconframe.SetSetup(player, WeaponIndex);
	}

	internal static WeaponIconStatus GetWeaponStatus(int WeaponIndex, ViewType viewtype, PlayerInventory playerinventory)
	{
		WeaponIconStatus result = WeaponIconStatus.Normal;
		if (WeaponIndex > -1 && WeaponIndex < playerinventory.weaponsInventory.WeaponInventoryStatus.Length)
		{
			result = ((playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve < 0) ? WeaponIconStatus.Undiscovered_Black : ((playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve == 0) ? WeaponIconStatus.PreviouslyDiscovered_HoldingNone : WeaponIconStatus.Normal));
			if (viewtype == ViewType.ActiveWeaponsGrid)
			{
				result = ((playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].BattlesRemainingUntilDestroyed <= 0) ? WeaponIconStatus.Broken : WeaponIconStatus.Normal);
			}
		}
		return result;
	}

	public bool UpdateWeaponIconWithStats(float DeltaTime, Vector2 Offset, TouchInput touchinput, ref bool IsHeld, Player player, int WeaponIndex)
	{
		bool flag = false;
		flag = weaponiconframe.UodateWeaponFrame(DeltaTime, touchinput, Offset + vLocation, ref IsHeld, player);
		if (revealcomponentActive && revealcomponent.UpdateNewWeaponRevealComponent(DeltaTime))
		{
			int num = player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve;
			if (num == -1)
			{
				num = 0;
			}
			weaponiconframe.reservecounter.SetNewCount(num + 1);
		}
		if (UsingNewWeaponFoundIcon)
		{
			newweaponfoundicon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (UsingAssign)
		{
			assigntext.UpdateAssignText(DeltaTime);
		}
		if (UsingWeaponBrokenIcon)
		{
			weaponAboutToBreakIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (UsingWeaponCanBeMergedIcon)
		{
			weaponCanBeMergedIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		return flag;
	}

	public void DrawWeaponIconWithStats(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged, bool IsDrawnByDragHandler = false)
	{
		if (IsGreen)
		{
			BlockingDragBecauseIconIsBeingDragged = false;
		}
		weaponiconframe.DrawWeaponFrame(pointspritebatch, Offset + vLocation, BlockingDragBecauseIconIsBeingDragged);
		if (UsingNewWeaponFoundIcon && ((!BlockingDragBecauseIconIsBeingDragged && !IsDrawnByDragHandler) || menuStateManager.menustate == MenuState.ReturnFromRaid))
		{
			newweaponfoundicon.DrawNewWeaponFoundIcon(pointspritebatch, Offset + vLocation);
		}
		if (UsingAssign)
		{
			assigntext.DrawAssignText(pointspritebatch, Offset + vLocation);
		}
		if (UsingWeaponBrokenIcon)
		{
			weaponAboutToBreakIcon.DrawNewWeaponFoundIcon(pointspritebatch, Offset + vLocation);
		}
		if (UsingWeaponCanBeMergedIcon)
		{
			weaponCanBeMergedIcon.DrawNewWeaponFoundIcon(pointspritebatch, Offset + vLocation);
		}
	}

	public void PostDrawWeaponIconWithStats(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (revealcomponentActive)
		{
			revealcomponent.DrawNewWeaponRevealComponent(pointspritebatch, weaponimage, Offset + vLocation, AssetContainer.SpriteSheet2, IsGreen);
		}
	}
}
