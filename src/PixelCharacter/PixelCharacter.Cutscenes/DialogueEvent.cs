using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class DialogueEvent : BaseEvent
{
	private TextBoxWithAnchor speechBubble;

	private Character charToFollow;

	private Vector2 posOftextBox;

	private SpeechDirection directionOfThisSpeechBubble;

	private bool drawInWorldSpace = true;

	private Vector2 extraOffsetForSpeechBubble = Vector2.Zero;

	private string _dialogue;

	public DialogueEvent(SpriteFont GameFont, Vector2 vLocationOfSource, SpeechBubbleParams speechBubbleRects, string dialogue, bool _canInterrupt, float textBoxScale, SpeechDirection directionOfSpeech, bool isSpeechBubble = true, float _interruptDelay = 0f, string StringLength = "XXXXXXXXXXXXXX", float textScale = 4f, float LineHeightModifier = 1f)
	{
		eventData.interruptDelay = _interruptDelay;
		eventData.canInterrupt = _canInterrupt;
		_dialogue = dialogue;
		posOftextBox = vLocationOfSource;
		speechBubble = new TextBoxWithAnchor(GameFont, posOftextBox, dialogue, isSpeechBubble, StringLength, _AtTop: false, textScale, flashingCursor: true, LineHeightModifier);
		speechBubble.SetSpeechBubbleParameters(speechBubbleRects, directionOfSpeech, isSpeechBubble, textBoxScale);
		speechBubble.UseSpeechAnchorAsVLocation(Vector2.Zero);
		directionOfThisSpeechBubble = directionOfSpeech;
	}

	public DialogueEvent(SpriteFont spriteFont, Character characterToFollow, SpeechBubbleParams speechBubbleRects, string dialogue, bool _canInterrupt, float textBoxScale, SpeechDirection directionOfSpeech, bool isSpeechBubble = true, float _interruptDelay = 0f, string StringLength = "XXXXXXXXXXXXXX", float textScale = 4f, float LineHeightModifier = 1f)
		: this(spriteFont, null, characterToFollow, speechBubbleRects, dialogue, _canInterrupt, textBoxScale, directionOfSpeech, isSpeechBubble, _interruptDelay, StringLength, textScale, LineHeightModifier)
	{
	}

	public DialogueEvent(SpringFont springFont, Character characterToFollow, SpeechBubbleParams speechBubbleRects, string dialogue, bool _canInterrupt, float textBoxScale, SpeechDirection directionOfSpeech, bool isSpeechBubble = true, float _interruptDelay = 0f, string StringLength = "XXXXXXXXXXXXXX", float textScale = 4f, float LineHeightModifier = 1f)
		: this(null, springFont, characterToFollow, speechBubbleRects, dialogue, _canInterrupt, textBoxScale, directionOfSpeech, isSpeechBubble, _interruptDelay, StringLength, textScale, LineHeightModifier)
	{
	}

	private DialogueEvent(SpriteFont spriteFont, SpringFont springFont, Character characterToFollow, SpeechBubbleParams speechBubbleRects, string dialogue, bool _canInterrupt, float textBoxScale, SpeechDirection directionOfSpeech, bool isSpeechBubble = true, float _interruptDelay = 0f, string StringLength = "XXXXXXXXXXXXXX", float textScale = 4f, float LineHeightModifier = 1f)
	{
		eventData.interruptDelay = _interruptDelay;
		eventData.canInterrupt = _canInterrupt;
		charToFollow = characterToFollow;
		if (spriteFont != null)
		{
			speechBubble = new TextBoxWithAnchor(spriteFont, characterToFollow.GetMouthPositionOfCharacter(), dialogue, isSpeechBubble, StringLength, _AtTop: false, textScale, flashingCursor: true, LineHeightModifier);
		}
		else
		{
			speechBubble = new TextBoxWithAnchor(springFont, characterToFollow.GetMouthPositionOfCharacter(), dialogue, isSpeechBubble, StringLength, _AtTop: false, textScale, flashingCursor: true, LineHeightModifier);
		}
		speechBubble.SetSpeechBubbleParameters(speechBubbleRects, directionOfSpeech, isSpeechBubble, textBoxScale);
		speechBubble.UseSpeechAnchorAsVLocation(Vector2.Zero);
		directionOfThisSpeechBubble = directionOfSpeech;
	}

	public void SetExtraOffsetForSpeechBubble(Vector2 extraOffset)
	{
		extraOffsetForSpeechBubble = extraOffset;
	}

	public void SetToUseScreenSpace()
	{
		drawInWorldSpace = false;
	}

	public void SetAnchorToCentreOfTextBox()
	{
		speechBubble.SetAnchorToCentreOfTextBox(directionOfThisSpeechBubble);
	}

	public void NudgeBox(int valueToNudge)
	{
		speechBubble.ResizeTextbox(valueToNudge, speechBubble.textbox.paragraph.textframe.scale, directionOfThisSpeechBubble);
	}

	public override void EndEvent()
	{
		base.EndEvent();
		speechBubble.textbox.DeactivateBox();
	}

	public void CloseTextBox()
	{
		speechBubble.textbox.DeactivateBox();
	}

	private void InterruptText()
	{
		speechBubble.textbox.UpdateTextBox(100f);
	}

	public override void InterruptEvent()
	{
		base.InterruptEvent();
		speechBubble.textbox.DeactivateBox();
	}

	public override void UpdateEvent(float DeltaTime, TouchInput touchInput)
	{
		base.UpdateEvent(DeltaTime, touchInput);
		if (!eventData.startEvent)
		{
			return;
		}
		speechBubble.UpdateTextBoxWithAnchor(DeltaTime);
		if (eventData.eventFinished)
		{
			return;
		}
		if (charToFollow != null)
		{
			speechBubble.Position = charToFollow.GetMouthPositionOfCharacter() + extraOffsetForSpeechBubble;
		}
		if (!(touchInput.MultiTouchTapArray[0].X > 0f))
		{
			return;
		}
		if (speechBubble.textbox.paragraph.ParagraphIsComplete)
		{
			EndEvent();
			if (!eventData.isLastEvent)
			{
				touchInput.EmptyTouchInput();
			}
		}
		else if (eventData.canInterrupt && !eventData.eventInterrupted)
		{
			InterruptText();
		}
	}

	public override void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset)
	{
		DrawEvent(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, gameFont, offset);
	}

	public override void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpringFont springFont, Vector2 offset)
	{
		DrawEvent(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, null, offset, springFont);
	}

	private void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (gameFont != null)
		{
			if (!drawInWorldSpace)
			{
				offset *= Sengine.WorldOriginandScale.Z;
			}
			if (eventData.startEvent)
			{
				speechBubble.DrawTextBoxWithAnchor(gameFont, HUDSheet, spriteBatch, offset);
			}
		}
		else if (springFont != null)
		{
			if (!drawInWorldSpace)
			{
				offset *= Sengine.WorldOriginandScale.Z;
			}
			if (eventData.startEvent)
			{
				speechBubble.DrawTextBoxWithAnchor(springFont, HUDSheet, spriteBatch, offset);
			}
		}
	}

	public override void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		DrawEvent(spriteBatchList, textureList, spriteFontList, offset);
	}

	public override void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		DrawEvent(spriteBatchList, textureList, null, offset, springFontList);
	}

	private void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset, List<SpringFont> springFontList = null)
	{
		if (spriteFontList != null)
		{
			if (!drawInWorldSpace)
			{
				offset *= Sengine.WorldOriginandScale.Z;
			}
			if (eventData.startEvent)
			{
				speechBubble.DrawTextBoxWithAnchor(spriteFontList[fontToUse], textureList[textureToUse], spriteBatchList[spriteBatchToUse], offset);
			}
		}
		else if (springFontList != null)
		{
			if (!drawInWorldSpace)
			{
				offset *= Sengine.WorldOriginandScale.Z;
			}
			if (eventData.startEvent)
			{
				speechBubble.DrawTextBoxWithAnchor(springFontList[fontToUse], textureList[textureToUse], spriteBatchList[spriteBatchToUse], offset);
			}
		}
	}
}
