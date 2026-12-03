using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

internal class WeaponIconPacementFrame : GameObject
{
	private bool IsGreen_FromSHowingMerge;

	private LerpHandler_Float lerper;

	private int PeviousIndex;

	private string TextToDraw;

	public WeaponIconPacementFrame(bool PlaceNotSwap)
	{
		scale = SceneData.PixelScale;
		lerper = new LerpHandler_Float();
		SetType(PlaceNotSwap);
		PeviousIndex = -1;
		TextToDraw = "";
	}

	public void SetType(bool PlaceNotSwap)
	{
		if (PlaceNotSwap)
		{
			DrawRect = new Rectangle(863, 609, 48, 32);
		}
		else
		{
			DrawRect = new Rectangle(863, 642, 48, 32);
		}
		SetDrawOriginToCentre();
	}

	public void UpdateWeaponIconPacementFrame(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void SetLocationAndType(Vector2 Location, WeaponIconWithStats icon, int Index, Player player)
	{
		if (PeviousIndex != Index)
		{
			PeviousIndex = Index;
			vLocation = Location;
			StartNew(icon, player);
		}
	}

	private void StartNew(WeaponIconWithStats icon, Player player)
	{
		int currentIndexForWeaponBeingDragged = SwapManagerForEquippingaWeapon.CurrentIndexForWeaponBeingDragged;
		IsGreen_FromSHowingMerge = false;
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f, ForceResetSpeed: true);
		SetAllColours(1f, 1f, 1f);
		if (icon.weaponimage.WeaponIndex == -1)
		{
			TextToDraw = Localization.GetText(2);
			for (int i = 0; i < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; i++)
			{
				if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X == icon.weaponimage.WeaponIndex)
				{
					TextToDraw = Localization.GetText(3);
				}
			}
			return;
		}
		if (SwapManagerForEquippingaWeapon.CurrentIndexForWeaponBeingDragged == icon.weaponimage.WeaponIndex)
		{
			if ((float)player.inventory.weaponsInventory.WeaponInventoryStatus[icon.weaponimage.WeaponIndex].CurrentUpgradeLevel >= WeaponData.MaxNumberOfLevelsForWeaponUpgrades)
			{
				TextToDraw = Localization.GetText(4);
				return;
			}
			SetAllColours(ColourData.WeaponPlacementGreenForWeaponsFrame);
			TextToDraw = Localization.GetText(1);
			IsGreen_FromSHowingMerge = true;
			return;
		}
		TextToDraw = Localization.GetText(5);
		for (int j = 0; j < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; j++)
		{
			if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X == icon.weaponimage.WeaponIndex)
			{
				TextToDraw = Localization.GetText(3);
			}
		}
	}

	public void DrawWeaponIconPacementFrame(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Vector2.Zero, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		TextFunctions.DrawJustifiedText(TextToDraw, 3f * lerper.Value, vLocation, Color.White, 0.5f * FlashingAlpha.Medium.fAlpha + 0.2f, AssetContainer.PixelFont, pointspritebatch);
	}
}
