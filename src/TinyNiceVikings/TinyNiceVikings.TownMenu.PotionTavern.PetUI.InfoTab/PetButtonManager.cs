using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class PetButtonManager
{
	private UITextButton USeButton;

	public PetPanelStatues petPanelStatues;

	private bool PetIsActiveInArmy;

	private LerpHandler_Float lerper;

	private float Width;

	private GameObject TextClr;

	public bool DrawCapcityMessage;

	private string CapacityString;

	private LerpHandler_Float locallerper;

	private PETTYPE pettype;

	public PetButtonManager(float _Width, Player player, PETTYPE pettypeselected)
	{
		locallerper = new LerpHandler_Float();
		pettype = pettypeselected;
		TextClr = new GameObject();
		TextClr.vLocation = new Vector2(_Width * 0.5f, 100f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Width = _Width;
		TotalSetUp(player, pettypeselected, Reset: true);
		PetIsActiveInArmy = true;
		lerper = new LerpHandler_Float();
	}

	private void TotalSetUp(Player player, PETTYPE pettypeselected, bool Reset = false)
	{
		DrawCapcityMessage = false;
		petPanelStatues = PetPanelStatues.NothingSelected;
		if (pettypeselected == PETTYPE.None)
		{
			DrawCapcityMessage = true;
			TextClr.SetAllColours(ColourData.GreyBrownTextColour);
			CapacityString = Localization.GetText(1593);
		}
		else
		{
			if (!player.petinventory.petstatuses[(int)pettypeselected].GetUnlcoked())
			{
				DrawCapcityMessage = true;
				CapacityString = Localization.GetText(1520);
				petPanelStatues = PetPanelStatues.LockedPetSelected;
			}
			TextClr.SetAllColours(ColourData.MainRed);
		}
		if (!DrawCapcityMessage)
		{
			PetIsActiveInArmy = false;
			for (int i = 0; i < player.petinventory.EquipedPets.Count; i++)
			{
				if (player.petinventory.EquipedPets[i] == (int)pettypeselected)
				{
					PetIsActiveInArmy = true;
				}
			}
			int MaxPetSize;
			bool flag = player.petinventory.IsPetPartyFull(player, out MaxPetSize);
			DrawCapcityMessage = false;
			if (flag && !PetIsActiveInArmy)
			{
				DrawCapcityMessage = true;
				CapacityString = Localization.GetText(1594);
			}
			string text = Localization.GetText(1399);
			if (PetIsActiveInArmy)
			{
				text = Localization.GetText(1595);
			}
			USeButton = new UITextButton(text);
			USeButton.vLocation = TextClr.vLocation;
			petPanelStatues = PetPanelStatues.UnlockedPetSelected;
		}
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f, ForceResetSpeed: true);
	}

	internal void AddKeyboardFocusTargets(Vector2 offset, System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		if (DrawCapcityMessage || USeButton == null)
		{
			return;
		}
		if (offset.X != 0f || lerper.Value != 0f || locallerper.Value != 0f)
		{
			return;
		}
		Vector2 center = USeButton.vLocation;
		Vector2 size = new Vector2(USeButton.DrawRect.Width * USeButton.scale, USeButton.DrawRect.Height * USeButton.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false));
	}

	public bool UpdatePetButtonManager(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		locallerper.UpdateLerpHandler(DeltaTime);
		if (Offset.X == 0f && lerper.Value == 0f && locallerper.Value == 0f && !DrawCapcityMessage && USeButton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 5f))
		{
			result = true;
			if (player.petinventory.IsThisPetEquipped(pettype))
			{
				player.petinventory.UnEquipThisPet(pettype);
			}
			else
			{
				player.petinventory.EquipThisPet(pettype, player);
			}
			locallerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f, ForceResetSpeed: true);
			TotalSetUp(player, pettype);
		}
		return result;
	}

	public void DrawPetButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += lerper.Value;
		if (DrawCapcityMessage)
		{
			TextFunctions.DrawJustifiedText(CapacityString, AssetContainer.TextScaleFour, TextClr.vLocation + Offset, TextClr.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
			return;
		}
		Offset.X += locallerper.Value;
		USeButton.DrawButton(pointspritebatch, Offset);
	}
}
