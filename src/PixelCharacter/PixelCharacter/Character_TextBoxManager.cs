using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Rendering;

namespace PixelCharacter;

public class Character_TextBoxManager
{
	private SpeechDirection speechdirection_base;

	private string textToSay_Base;

	private string stringLengthBase;

	private SpriteFont fonttexture_base_REF;

	private SpringFont springfonttexture_base_REF;

	private float textScale_Base;

	private Vector2 ExtraOffset_Base;

	public void SayThis(SpriteFont spriteFont, SpeechDirection _speechDirection, float _textScale_Base, string textToSay, Vector2 ExtraOffset, ref TextBoxWithAnchor personalTextBox, ref SpeechDirection currentBoxDirection, Character pixelcharacter, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f, SpringFont springFont = null)
	{
		speechdirection_base = _speechDirection;
		textToSay_Base = textToSay;
		stringLengthBase = stringLength;
		fonttexture_base_REF = spriteFont;
		springfonttexture_base_REF = springFont;
		textScale_Base = _textScale_Base;
		ExtraOffset_Base = ExtraOffset;
		SetUpText(ref personalTextBox, pixelcharacter, LineHeightModifier);
	}

	public void SetPositionsOnRotate(ref TextBoxWithAnchor personalTextBox, Character pixelcharacter)
	{
		SetUpText(ref personalTextBox, pixelcharacter);
	}

	private void SetUpText(ref TextBoxWithAnchor personalTextBox, Character pixelcharacter, float LineHeightModifier = 1f)
	{
		float resolutionSnappedScaleToMatchRotation = OrientationMath.GetResolutionSnappedScaleToMatchRotation(textScale_Base);
		if (fonttexture_base_REF != null)
		{
			personalTextBox = new TextBoxWithAnchor(fonttexture_base_REF, pixelcharacter.GetMouthPositionOfCharacter(), textToSay_Base, isSpeechBubble: true, stringLengthBase, _AtTop: false, resolutionSnappedScaleToMatchRotation, flashingCursor: false, LineHeightModifier);
		}
		else if (springfonttexture_base_REF != null)
		{
			personalTextBox = new TextBoxWithAnchor(springfonttexture_base_REF, pixelcharacter.GetMouthPositionOfCharacter(), textToSay_Base, isSpeechBubble: true, stringLengthBase, _AtTop: false, resolutionSnappedScaleToMatchRotation, flashingCursor: false, LineHeightModifier);
		}
		personalTextBox.SetSpeechBubbleDefaultParams(speechdirection_base, isSpeechBubble: true, 4f);
		personalTextBox.UseSpeechAnchorAsVLocation(ExtraOffset_Base);
	}

	public void UpdateCharacter_TextBoxManager(TextBoxWithAnchor personalTextBox, float DeltaTime, Character pixelcharacter)
	{
		if (speechdirection_base == SpeechDirection.RIGHT)
		{
			personalTextBox.textbox.paragraph.textframe.SpeechBubblePointsLeft = true;
		}
		else
		{
			personalTextBox.textbox.paragraph.textframe.SpeechBubblePointsLeft = false;
		}
		personalTextBox.UseSpeechAnchorAsVLocation();
		personalTextBox.Position = pixelcharacter.GetMouthPositionToFollowCurrentBoxDirection();
		personalTextBox.UpdateTextBoxWithAnchor(DeltaTime);
	}

	public void DrawCharacter_TextBoxManager(TextBoxWithAnchor personalTextBox, SpriteBatch pointspritebatch, Vector2 Offset_NoEffectOnWorldOffset)
	{
		personalTextBox.DrawTextBoxWithInternalSpriteFont(pointspritebatch, Offset_NoEffectOnWorldOffset);
	}
}
