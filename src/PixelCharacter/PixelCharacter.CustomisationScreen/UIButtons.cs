using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class UIButtons
{
	private SubPieceButton cancelOutfitChangesButton;

	private SubPieceButton confirmCurrentOutfitButton;

	private LerpHandler_Float backButtonLerper;

	private LerpHandler_Float cancelButtonLerper;

	private LerpHandler_Float confirmButtonLerper;

	private float yPositionForButton = 490f;

	private bool isPlayerOnFirstPlaythrough;

	public Vector2 vLocation;

	public UIButtons(SpriteFont spriteFont, SpringFont springFont)
	{
		string text = "";
		if (isPlayerOnFirstPlaythrough)
		{
			text = "NEXT";
		}
		else
		{
			text = "BACK";
		}
		if (spriteFont != null)
		{
			confirmCurrentOutfitButton = new SubPieceButton(null, spriteFont, springFont, "DONE", 4f, CustomisationDrawRectData.confirmCancelButtonsMiddleScale, new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + 100f, yPositionForButton), CustomisationScreenMasterManager.buttonBorderThickness, CustomisationScreenMasterManager.mainColour, CustomisationScreenMasterManager.frameColour, CustomisationScreenMasterManager.textColour);
			cancelOutfitChangesButton = new SubPieceButton(null, spriteFont, springFont, "CANCEL", 4f, CustomisationDrawRectData.confirmCancelButtonsMiddleScale, new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - 100f, yPositionForButton), CustomisationScreenMasterManager.buttonBorderThickness, CustomisationScreenMasterManager.mainColour, CustomisationScreenMasterManager.frameColour, CustomisationScreenMasterManager.textColour);
		}
		else
		{
			confirmCurrentOutfitButton = new SubPieceButton(null, spriteFont, springFont, "DONE", 4f, CustomisationDrawRectData.confirmCancelButtonsMiddleScale, new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + 100f, yPositionForButton), CustomisationScreenMasterManager.buttonBorderThickness, CustomisationScreenMasterManager.mainColour, CustomisationScreenMasterManager.frameColour, CustomisationScreenMasterManager.textColour);
			cancelOutfitChangesButton = new SubPieceButton(null, spriteFont, springFont, "CANCEL", 4f, CustomisationDrawRectData.confirmCancelButtonsMiddleScale, new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - 100f, yPositionForButton), CustomisationScreenMasterManager.buttonBorderThickness, CustomisationScreenMasterManager.mainColour, CustomisationScreenMasterManager.frameColour, CustomisationScreenMasterManager.textColour);
		}
		CreateLerpers();
		DoInitialLerpOnScreenEnter();
		CustomisationScreenMasterManager.eventManager.RegisterSubscriber(OnNewEvent);
	}

	private void CreateLerpers()
	{
		backButtonLerper = new LerpHandler_Float();
		backButtonLerper.Value = (backButtonLerper.TargetValue = 2000f);
		cancelButtonLerper = new LerpHandler_Float();
		cancelButtonLerper.Value = (backButtonLerper.TargetValue = 2000f);
		confirmButtonLerper = new LerpHandler_Float();
		confirmButtonLerper.Value = (backButtonLerper.TargetValue = 2000f);
	}

	private void DoInitialLerpOnScreenEnter()
	{
		backButtonLerper.SetLerp(SetStartingSize: true, backButtonLerper.Value, 0f, 3f);
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		if (eventType == EventType.OUTFIT_CHANGED)
		{
			BringOnCancelConfirmButtons();
		}
	}

	private void BringOnCancelConfirmButtons()
	{
		backButtonLerper.SetLerp(SetStartingSize: true, backButtonLerper.Value, 2000f, 3f);
		cancelButtonLerper.SetLerp(SetStartingSize: true, cancelButtonLerper.Value, 0f, 3f);
		confirmButtonLerper.SetLerp(SetStartingSize: true, confirmButtonLerper.Value, 0f, 3f);
	}

	private void BringOnBackButton()
	{
		backButtonLerper.SetLerp(SetStartingSize: true, backButtonLerper.Value, 0f, 3f);
		cancelButtonLerper.SetLerp(SetStartingSize: true, cancelButtonLerper.Value, 2000f, 3f);
		confirmButtonLerper.SetLerp(SetStartingSize: true, confirmButtonLerper.Value, 2000f, 3f);
	}

	private void RestoreOutfitTapped()
	{
		CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.RESTORE_OUTFIT_TAPPED, null);
		BringOnBackButton();
	}

	private void ConfirmOutfitTapped()
	{
		CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.CONFIRM_OUTFIT_TAPPED, null);
		BringOnBackButton();
	}

	private void PressedBackTapped()
	{
		if (isPlayerOnFirstPlaythrough)
		{
			Console.WriteLine("EDITING COMPLETE CALLED");
			CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.EDITING_COMPLETE, isPlayerOnFirstPlaythrough);
		}
		else
		{
			CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.BACK_TAPPED, isPlayerOnFirstPlaythrough);
		}
	}

	public void UpdateEditorButtons(float deltaTime, TouchInput touchInput)
	{
		backButtonLerper.UpdateLerpHandler(deltaTime);
		cancelButtonLerper.UpdateLerpHandler(deltaTime);
		confirmButtonLerper.UpdateLerpHandler(deltaTime);
		bool flag = false;
		cancelOutfitChangesButton.buttonFrame.middlePiece.vLocation = vLocation + new Vector2(-100f, 70f);
		confirmCurrentOutfitButton.buttonFrame.middlePiece.vLocation = vLocation + new Vector2(100f, 70f);
		cancelOutfitChangesButton.OnUpdate(touchInput, deltaTime, out var _didPlayerPressButtonThisFrame, new Vector2(0f, cancelButtonLerper.Value));
		confirmCurrentOutfitButton.OnUpdate(touchInput, deltaTime, out var _didPlayerPressButtonThisFrame2, new Vector2(0f, confirmButtonLerper.Value));
		if (cancelButtonLerper.Value != cancelButtonLerper.TargetValue)
		{
			_didPlayerPressButtonThisFrame = false;
		}
		if (confirmButtonLerper.Value != confirmButtonLerper.TargetValue)
		{
			_didPlayerPressButtonThisFrame2 = false;
		}
		if (_didPlayerPressButtonThisFrame)
		{
			RestoreOutfitTapped();
		}
		else if (_didPlayerPressButtonThisFrame2)
		{
			ConfirmOutfitTapped();
		}
	}

	public void DrawEditorButtons(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, SpringFont springFont = null)
	{
		cancelOutfitChangesButton.OnDraw(pointspritebatch, SpriteSheet, HUDCommon, GameFont, new Vector2(0f, cancelButtonLerper.Value), springFont);
		confirmCurrentOutfitButton.OnDraw(pointspritebatch, SpriteSheet, HUDCommon, GameFont, new Vector2(0f, confirmButtonLerper.Value), springFont);
	}
}
