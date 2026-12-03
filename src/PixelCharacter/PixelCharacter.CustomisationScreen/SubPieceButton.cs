using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

internal class SubPieceButton
{
	public NinePieceFrame buttonFrame;

	public GameObject optionalIcon;

	private TextObject m_textDisplay;

	private TextObject m_textDisplayShadow;

	public ButtonResultBaseClass buttonResultType;

	private float depressOffset;

	private bool colourCycling;

	public Vector3 MainColor
	{
		get
		{
			return new Vector3(buttonFrame.middlePiece.fRed, buttonFrame.middlePiece.fGreen, buttonFrame.middlePiece.fBlue);
		}
		set
		{
			buttonFrame.middlePiece.fRed = (buttonFrame.middlePiece.fTargetRed = value.X);
			buttonFrame.middlePiece.fGreen = (buttonFrame.middlePiece.fTargetGreen = value.Y);
			buttonFrame.middlePiece.fBlue = (buttonFrame.middlePiece.fTargetBlue = value.Z);
		}
	}

	public Vector3 BorderColor
	{
		get
		{
			return new Vector3(buttonFrame.rightPiece.fRed, buttonFrame.rightPiece.fGreen, buttonFrame.rightPiece.fBlue);
		}
		set
		{
			buttonFrame.rightPiece.fRed = (buttonFrame.rightPiece.fTargetRed = value.X);
			buttonFrame.rightPiece.fGreen = (buttonFrame.rightPiece.fTargetGreen = value.Y);
			buttonFrame.rightPiece.fBlue = (buttonFrame.rightPiece.fTargetBlue = value.Z);
		}
	}

	public void SetUpOptionalIcon(Rectangle _drawRect, float _scale, Vector3 _color)
	{
		optionalIcon = new GameObject();
		optionalIcon.DrawRect = _drawRect;
		optionalIcon.scale = _scale;
		optionalIcon.fRed = _color.X;
		optionalIcon.fGreen = _color.Y;
		optionalIcon.fBlue = _color.Z;
		optionalIcon.SetDrawOriginToCentre();
		optionalIcon.vLocation = buttonFrame.middlePiece.vLocation;
	}

	public SubPieceButton(ButtonResultBaseClass _resultType, SpriteFont _targetFont, SpringFont _springFont, string _textDisplay, float _textScale, Vector2 _frameScale, Vector2 _buttonPosition, float _borderScale, Vector3 _mainColor, Vector3 _borderColor, Vector3 _textColor, bool _applyUpwardsScaleMultiplierToBorder = true)
	{
		if (_applyUpwardsScaleMultiplierToBorder)
		{
			_borderScale *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		buttonResultType = _resultType;
		buttonFrame = NinePieceFrameGenerator.GetNinePieceFrameForSubPieceButton(_borderScale);
		buttonFrame.middlePiece.fTargetRed = (buttonFrame.middlePiece.fRed = _mainColor.X);
		buttonFrame.middlePiece.fTargetGreen = (buttonFrame.middlePiece.fGreen = _mainColor.Y);
		buttonFrame.middlePiece.fTargetBlue = (buttonFrame.middlePiece.fBlue = _mainColor.Z);
		buttonFrame.middlePiece.vLocation = _buttonPosition;
		buttonFrame.middleScale = _frameScale;
		buttonFrame.rightPiece.fTargetRed = (buttonFrame.rightPiece.fRed = _borderColor.X);
		buttonFrame.rightPiece.fTargetGreen = (buttonFrame.rightPiece.fGreen = _borderColor.Y);
		buttonFrame.rightPiece.fTargetBlue = (buttonFrame.rightPiece.fBlue = _borderColor.Z);
		SetText(_targetFont, _textDisplay, _textColor, _textScale, _springFont);
		buttonFrame.OnUpdate(0f);
	}

	public void SetText(SpriteFont GameFont, string StringToDraw, Vector3 _TextColor, float TextScale = -1f, SpringFont springFont = null)
	{
		if (m_textDisplay != null && TextScale == -1f)
		{
			TextScale = m_textDisplay.scale;
		}
		m_textDisplay = new TextObject();
		if (GameFont != null)
		{
			m_textDisplay.SetText(StringToDraw, GameFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, StringToDraw);
		}
		else if (springFont != null)
		{
			m_textDisplay.SetText(StringToDraw, springFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, StringToDraw);
		}
		m_textDisplay.vLocation = buttonFrame.middlePiece.vLocation;
		m_textDisplay.vLocation.X += 2f;
		m_textDisplay.fTargetRed = (m_textDisplay.fRed = _TextColor.X);
		m_textDisplay.fTargetGreen = (m_textDisplay.fGreen = _TextColor.Y);
		m_textDisplay.fTargetBlue = (m_textDisplay.fBlue = _TextColor.Z);
		m_textDisplay.SetVerticalAllignment(0.42f);
		m_textDisplay.scale = TextScale;
		m_textDisplayShadow = new TextObject();
		m_textDisplayShadow.scale = TextScale;
		if (GameFont != null)
		{
			m_textDisplayShadow.SetText(StringToDraw, GameFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, StringToDraw);
		}
		else if (springFont != null)
		{
			m_textDisplayShadow.SetText(StringToDraw, springFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, StringToDraw);
		}
		m_textDisplayShadow.vLocation = m_textDisplay.vLocation + new Vector2(-2.5f, 2.5f);
		m_textDisplayShadow.fTargetRed = (m_textDisplayShadow.fRed = 0f);
		m_textDisplayShadow.fTargetGreen = (m_textDisplayShadow.fGreen = 0f);
		m_textDisplayShadow.fTargetBlue = (m_textDisplayShadow.fBlue = 0f);
		m_textDisplayShadow.fTargetAlpha = (m_textDisplayShadow.fAlpha = 0.75f);
		m_textDisplayShadow.SetVerticalAllignment(0.42f);
	}

	public ButtonResultBaseClass OnUpdate(TouchInput touchInput, float _dt, out bool _didPlayerPressButtonThisFrame, Vector2 _offset)
	{
		buttonFrame.OnUpdate(_dt);
		if (optionalIcon != null)
		{
			optionalIcon.vLocation = buttonFrame.middlePiece.vLocation;
		}
		m_textDisplay.vLocation = buttonFrame.middlePiece.vLocation;
		m_textDisplay.vLocation.X += 2f;
		m_textDisplayShadow.vLocation = m_textDisplay.vLocation + new Vector2(-2.5f, 2.5f);
		_didPlayerPressButtonThisFrame = false;
		ButtonResultBaseClass result = buttonResultType;
		depressOffset = 0f;
		for (int i = 0; i < touchInput.MultiTouchTapArray.Length; i++)
		{
			if (touchInput.MultiTouchTapArray[i].X >= 0f)
			{
				_didPlayerPressButtonThisFrame = EditedCharacterUI.StolenPointVsAABB(touchInput.MultiTouchTapArray[i], buttonFrame.topLeftCornerPiece.vLocation + _offset, buttonFrame.bottomRightCornerPiece.vLocation + _offset);
				if (_didPlayerPressButtonThisFrame)
				{
					buttonFrame.OnUpdate(_dt);
					touchInput.MultiTouchTapArray[i] = new Vector2(-1f / 0f, -1f / 0f);
					break;
				}
			}
		}
		for (int j = 0; j < touchInput.MultiTouchTouchLocations.Length; j++)
		{
			if (touchInput.MultiTouchTouchLocations[j].X >= 0f && EditedCharacterUI.StolenPointVsAABB(touchInput.MultiTouchTouchLocations[j], buttonFrame.topLeftCornerPiece.vLocation + _offset, buttonFrame.bottomRightCornerPiece.vLocation + _offset))
			{
				depressOffset = 5f;
				break;
			}
		}
		if (colourCycling)
		{
			buttonFrame.middlePiece.ColourCycle(0.3f, CustomisationScreenMasterManager.mainColour.X, CustomisationScreenMasterManager.mainColour.Y, CustomisationScreenMasterManager.mainColour.Z, CustomisationScreenMasterManager.frameColour.X, CustomisationScreenMasterManager.frameColour.Y, CustomisationScreenMasterManager.frameColour.Z);
		}
		return result;
	}

	public void OnDraw(SpriteBatch _targetSpriteBatch, Texture2D _spriteSheet, Texture2D _hudCommon, SpriteFont _targetFont, Vector2 _offset, SpringFont _springFont)
	{
		buttonFrame.OnDraw(_targetSpriteBatch, _hudCommon, _offset + new Vector2(0f, depressOffset));
		if (optionalIcon != null)
		{
			optionalIcon.Draw(_targetSpriteBatch, _hudCommon, _offset + new Vector2(0f, depressOffset));
		}
		if (_targetFont != null)
		{
			m_textDisplayShadow.DrawText(_targetFont, _targetSpriteBatch, _offset + new Vector2(0f, depressOffset), DrawWithDropShadow: false);
			m_textDisplay.DrawText(_targetFont, _targetSpriteBatch, _offset + new Vector2(0f, depressOffset), DrawWithDropShadow: false);
		}
		else if (_springFont != null)
		{
			m_textDisplayShadow.DrawText(_springFont, _targetSpriteBatch, _offset + new Vector2(0f, depressOffset), DrawWithDropShadow: false);
			m_textDisplay.DrawText(_springFont, _targetSpriteBatch, _offset + new Vector2(0f, depressOffset), DrawWithDropShadow: false);
		}
	}
}
