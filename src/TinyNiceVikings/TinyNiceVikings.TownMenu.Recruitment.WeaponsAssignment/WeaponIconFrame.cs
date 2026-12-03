using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class WeaponIconFrame : GameObject
{
	private RemainingBattleWearDisplay weapondamagedisplay;

	private WeaponImage weaponimage;

	internal static Vector2 ExtraWidthOffset;

	private WeaponFrameType frametype;

	private DurabilityBar durabilitybar;

	public ReserveCounter reservecounter;

	private ViewType viewtype;

	private StatUIBars_Wpn statusbars;

	private WeaponsIconStarContainer weaponsiconstarcontainer;

	public WeaponIconFrame(int WeaponIndex, WeaponFrameType _frametype, ViewType _viewtype, PlayerInventory playerinventory, Player player)
	{
		viewtype = _viewtype;
		frametype = _frametype;
		weapondamagedisplay = new RemainingBattleWearDisplay(WeaponIndex, viewtype, playerinventory);
		scale = SceneData.PixelScale;
		DrawRect = new Rectangle(863, 675, 48, 32);
		if (frametype != WeaponFrameType.Blocked && frametype == WeaponFrameType.Full)
		{
			DrawRect = new Rectangle(863, 642, 48, 32);
		}
		DrawRect = new Rectangle(0, 774, 48, 32);
		SetDrawOriginToCentre();
		ExtraWidthOffset = new Vector2((float)DrawRect.Width * scale * 0.25f, 0f);
		if (viewtype != ViewType.ActiveWeaponsGrid)
		{
			reservecounter = new ReserveCounter(playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve);
		}
		SetSetup(player, WeaponIndex);
		if (viewtype == ViewType.ActiveWeaponsGrid)
		{
			durabilitybar = new DurabilityBar(WeaponIndex, playerinventory);
		}
		statusbars = new StatUIBars_Wpn((Weapon)WeaponIndex, player, _viewtype);
		weaponsiconstarcontainer = new WeaponsIconStarContainer(player.inventory, WeaponIndex);
	}

	public void SetGreen(bool SetGreen = true)
	{
		if (SetGreen)
		{
			SetAllColours(ColourData.WeaponPlacementGreenForWeaponsFrame);
		}
		else
		{
			SetAllColours(1f, 1f, 1f);
		}
	}

	public void SetSetup(Player player, int WeaponIndex)
	{
		weaponimage = new WeaponImage(WeaponIndex, WeaponIconWithStats.GetWeaponStatus(WeaponIndex, viewtype, player.inventory));
		if (viewtype != ViewType.ActiveWeaponsGrid)
		{
			reservecounter.SetNewCount(player.inventory.weaponsInventory.WeaponInventoryStatus[weaponimage.WeaponIndex].NumberHeldInReserve);
			if (WeaponIndex > -1 && statusbars != null)
			{
				statusbars = new StatUIBars_Wpn((Weapon)WeaponIndex, player, viewtype);
			}
		}
		else if (WeaponIndex > -1 && statusbars != null)
		{
			statusbars.SetUpColours(viewtype, player.inventory, WeaponIndex);
		}
		if (weaponsiconstarcontainer != null)
		{
			weaponsiconstarcontainer.SetCount(player.inventory, WeaponIndex);
		}
	}

	public bool UodateWeaponFrame(float DeltaTime, TouchInput touchinput, Vector2 Offset, ref bool IsHeld, Player player)
	{
		weaponsiconstarcontainer.UpdateWeaponsIconStarContainer();
		weapondamagedisplay.UpdateRemainingBattleWearDisplay(DeltaTime);
		bool result = false;
		if (touchinput.ReleaseTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.ReleaseTapArray[0]);
		}
		if (touchinput.TouchLocation.X >= 0f)
		{
			IsHeld = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.TouchLocation);
			if (IsHeld)
			{
				if (weaponimage.WeaponIndex > -1)
				{
					if (viewtype != ViewType.ActiveWeaponsGrid && player.inventory.weaponsInventory.WeaponInventoryStatus[weaponimage.WeaponIndex].NumberHeldInReserve <= 0)
					{
						IsHeld = false;
					}
				}
				else
				{
					IsHeld = false;
				}
			}
		}
		if (viewtype != ViewType.ActiveWeaponsGrid)
		{
			reservecounter.UpdateReserveCounter(DeltaTime);
		}
		return result;
	}

	public void DrawWeaponFrame(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		weaponimage.DrawWeaponImage(pointspritebatch, Offset - ExtraWidthOffset);
		if (viewtype == ViewType.ActiveWeaponsGrid)
		{
			durabilitybar.DrawDurabilityBar(pointspritebatch, Offset - ExtraWidthOffset, ExtraWidthOffset.X);
		}
		else
		{
			reservecounter.DrawReserveCounter(pointspritebatch, Offset);
		}
		if (BlockingDragBecauseIconIsBeingDragged)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset + vLocation, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier), 0f, DrawRect, 0.6f, Color.Black);
		}
		statusbars.DrawStatUIBars(pointspritebatch, Offset + vLocation);
		weaponsiconstarcontainer.DrawWeaponsIconStarContainer(pointspritebatch, Offset + vLocation + new Vector2(-15f * Sengine.UltraWideSreenUpwardsMultiplier));
	}
}
