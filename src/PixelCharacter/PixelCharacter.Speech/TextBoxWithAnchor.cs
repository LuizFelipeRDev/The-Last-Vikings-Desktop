using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Text;

namespace PixelCharacter.Speech;

public class TextBoxWithAnchor
{
	internal static string BalancedWidth = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

	internal static string FullWidth = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

	private static SpriteFont fontReference = null;

	private static SpringFont springfontReference = null;

	public static Texture2D textureReference;

	public TextBox textbox;

	public Vector2 Position;

	private Vector2 offsetToDrawFromAnchor = Vector2.Zero;

	private SpeechBubbleParams currentSBP;

	private static SpeechBubbleParams defaultSBP;

	private int defaultBottomLeftWidth;

	private int defaultBottomRightWidth;

	public TextBoxWithAnchor(SpringFont springFont, Vector2 vLocationOfSource, string StringToDraw, bool isSpeechBubble, string StringLength = "XXXXXXXXXXXXXXX", bool _AtTop = false, float textScale = 4f, bool flashingCursor = true, float LineHeightModifier = 1f)
		: this(null, springFont, vLocationOfSource, StringToDraw, isSpeechBubble, StringLength, _AtTop, textScale, flashingCursor, LineHeightModifier)
	{
	}

	public TextBoxWithAnchor(SpriteFont GameFont, Vector2 vLocationOfSource, string StringToDraw, bool isSpeechBubble, string StringLength = "XXXXXXXXXXXXXXX", bool _AtTop = false, float textScale = 4f, bool flashingCursor = true, float LineHeightModifier = 1f)
		: this(GameFont, null, vLocationOfSource, StringToDraw, isSpeechBubble, StringLength, _AtTop, textScale, flashingCursor, LineHeightModifier)
	{
	}

	private TextBoxWithAnchor(SpriteFont GameFont, SpringFont springFont, Vector2 vLocationOfSource, string StringToDraw, bool isSpeechBubble, string StringLength = "XXXXXXXXXXXXXXX", bool _AtTop = false, float textScale = 4f, bool flashingCursor = true, float LineHeightModifier = 1f)
	{
		Position = vLocationOfSource;
		if (GameFont != null)
		{
			fontReference = GameFont;
			MakeNewTextBox(GameFont, StringToDraw, isSpeechBubble, StringLength, textScale, flashingCursor, LineHeightModifier);
		}
		else if (springFont != null)
		{
			springfontReference = springFont;
			MakeNewTextBox(null, StringToDraw, isSpeechBubble, StringLength, textScale, flashingCursor, LineHeightModifier, springFont);
		}
	}

	public static void SetDefaultSpeechBubbleParams(SpeechBubbleParams sbp)
	{
		defaultSBP = sbp;
	}

	public static void SetSpriteFontToUse(SpriteFont fontToUse)
	{
		fontReference = fontToUse;
	}

	public static void SetSpringFontToUse(SpringFont fontToUse)
	{
		springfontReference = fontToUse;
	}

	public static void SetTextureToUse(Texture2D textureToUse)
	{
		textureReference = textureToUse;
	}

	public Vector2 GetTopRightLocationOfSpeechBubble()
	{
		return Position + textbox.paragraph.textframe.vLocation + new Vector2(textbox.paragraph.textframe.WidthAndHeight.X, 0f);
	}

	public Vector2 GetTopLeftLocationOfSpeechBubble()
	{
		return Position;
	}

	public Vector2 GetBottomRightLocationOfSpeechBubble()
	{
		return Position + textbox.paragraph.textframe.vLocation + new Vector2(textbox.paragraph.textframe.WidthAndHeight.X, textbox.paragraph.textframe.WidthAndHeight.Y * textbox.VerticalScale);
	}

	public Vector2 GetBottomLeftLocationOfSpeechBubble()
	{
		return Position + textbox.paragraph.textframe.vLocation + new Vector2(0f, textbox.paragraph.textframe.WidthAndHeight.Y * textbox.VerticalScale);
	}

	public void MakeNewTextBox(SpriteFont GameFont, string StringToDraw, bool isSpeechBubble, string StringLength = "XXXXXXXXXXXXXXX", float textScale = 4f, bool flashingCursor = true, float LineHeightModifier = 1f, SpringFont springFont = null)
	{
		if (defaultSBP != null)
		{
			currentSBP = defaultSBP;
		}
		textbox = new TextBox();
		if (GameFont != null)
		{
			SpriteFont spriteFont = fontReference;
			spriteFont = GameFont;
			textbox.SetUpTextBox(StringToDraw, spriteFont, new Vector2(0f, 0f), StringLength, textScale, -1f, flashingCursor, 2f, LineHeightModifier);
		}
		else if (springFont != null)
		{
			SpringFont springFont2 = springfontReference;
			springFont2 = springFont;
			textbox.SetUpTextBox(StringToDraw, springFont2, new Vector2(0f, 0f), StringLength, textScale, -1f, flashingCursor, 2f, LineHeightModifier);
		}
		textbox.paragraph.linemaker.SetAllColours(0f, 0f, 0f);
		textbox.paragraph.linemaker.DrawWithDropShadow = false;
		textbox.paragraph.textframe.IsSpeechBubble = isSpeechBubble;
		textbox.paragraph.linemaker.LocalLineHeightMult = Sengine.ScreenRationReductionMultiplier.Y;
	}

	public void UseSpeechAnchorAsVLocation()
	{
		UseSpeechAnchorAsVLocation(Vector2.Zero);
	}

	public void UseSpeechAnchorAsVLocation(Vector2 ExtraOffset)
	{
		if (textbox.paragraph.textframe.SpeechBubblePointsLeft)
		{
			offsetToDrawFromAnchor = new Vector2(0f - (float)currentSBP.bottomLeft.Width * textbox.paragraph.textframe.scale, 0f - (textbox.paragraph.textframe.WidthAndHeight.Y + (float)currentSBP.speechAnchorLeft.Height * textbox.paragraph.textframe.scale));
			offsetToDrawFromAnchor += ExtraOffset * -1f;
		}
		else
		{
			offsetToDrawFromAnchor = new Vector2(0f - textbox.paragraph.textframe.WidthAndHeight.X, 0f - (textbox.paragraph.textframe.WidthAndHeight.Y + (float)currentSBP.speechAnchorRight.Height * textbox.paragraph.textframe.scale));
			offsetToDrawFromAnchor += ExtraOffset;
		}
	}

	public void SetSpeechBubbleDefaultParams(SpeechDirection direction, bool isSpeechBubble, float frameScale)
	{
		if (defaultSBP != null)
		{
			SetSpeechBubbleParameters(defaultSBP, direction, isSpeechBubble, frameScale);
		}
	}

	public void SetDirection(SpeechDirection direction)
	{
		if (direction == SpeechDirection.RIGHT)
		{
			textbox.paragraph.textframe.SpeechBubblePointsLeft = true;
		}
		else
		{
			textbox.paragraph.textframe.SpeechBubblePointsLeft = false;
		}
	}

	public void ResetTextBoxDimensions()
	{
		currentSBP.bottomRight.Width = defaultBottomRightWidth;
		currentSBP.bottomLeft.Width = defaultBottomLeftWidth;
		SetSpeechBubbleParametersOnly(currentSBP, 6f);
	}

	public void SetAnchorToCentreOfTextBox(SpeechDirection direction)
	{
		float scale = textbox.paragraph.textframe.scale;
		float x = textbox.paragraph.textframe.WidthAndHeight.X;
		x -= textbox.paragraph.textframe.CornerSize.X * 2f * scale;
		if (direction == SpeechDirection.LEFT)
		{
			float num = x * 0.5f / scale;
			ResizeTextbox((int)num, scale, direction);
		}
		else
		{
			float num2 = x * 0.5f / scale;
			ResizeTextbox((int)num2, scale, direction);
		}
	}

	public void ResizeTextbox(int valueToNudgeAnchor, float frameScale, SpeechDirection direction)
	{
		if (direction == SpeechDirection.LEFT)
		{
			currentSBP.bottomRight.Width += valueToNudgeAnchor;
			currentSBP.bottomRight.X -= valueToNudgeAnchor;
		}
		else
		{
			currentSBP.bottomLeft.Width += valueToNudgeAnchor;
		}
		SetSpeechBubbleParametersOnly(currentSBP, frameScale);
		UseSpeechAnchorAsVLocation(Vector2.Zero);
	}

	private void SetSpeechBubbleParametersOnly(SpeechBubbleParams sbp, float frameScale)
	{
		textbox.paragraph.textframe.setNewRectangles(sbp.topLeft, sbp.topRight, sbp.bottomLeft, sbp.bottomRight, sbp.topBar, sbp.bottomBar, sbp.leftBar, sbp.rightBar, sbp.gradientRect, sbp.speechAnchorLeft, sbp.speechAnchorRight, sbp.frameWidth, sbp.cornerSize);
	}

	public void SetSpeechBubbleParameters(SpeechBubbleParams sbp, SpeechDirection direction, bool isSpeechBubble, float frameScale)
	{
		if (sbp != null)
		{
			currentSBP = sbp;
		}
		else
		{
			currentSBP = defaultSBP;
		}
		SetSpeechBubbleParametersOnly(currentSBP, frameScale);
		SetDirection(direction);
		textbox.paragraph.textframe.IsSpeechBubble = isSpeechBubble;
		textbox.paragraph.textframe.scale = frameScale;
		defaultBottomLeftWidth = currentSBP.bottomLeft.Width;
		defaultBottomRightWidth = currentSBP.bottomRight.Width;
	}

	public bool CheckTextBoxForTap(TouchInput touchInput, float minimumWidthToCheckTap = 60f, float minimumHeightToCheckTap = 30f)
	{
		return CheckTextBoxForTap(touchInput, minimumWidthToCheckTap, minimumHeightToCheckTap, Vector2.Zero, OnlyCheckIfTextBoxComplete: false);
	}

	public bool CheckTextBoxForTap(TouchInput touchInput, Vector2 Offset, bool OnlyCheckIfTextBoxComplete = true, float minimumWidthToCheckTap = 60f, float minimumHeightToCheckTap = 30f)
	{
		return CheckTextBoxForTap(touchInput, minimumWidthToCheckTap, minimumHeightToCheckTap, Offset, OnlyCheckIfTextBoxComplete);
	}

	public bool CheckTextBoxForTap(TouchInput touchInput, float minimumWidthToCheckTap, float minimumHeightToCheckTap, Vector2 Offset, bool OnlyCheckIfTextBoxComplete, bool UseReleaseTap = false)
	{
		if (OnlyCheckIfTextBoxComplete && !textbox.paragraph.ParagraphIsComplete)
		{
			return false;
		}
		float num = textbox.paragraph.textframe.WidthAndHeight.X;
		float num2 = textbox.paragraph.textframe.WidthAndHeight.Y;
		if (num < minimumWidthToCheckTap)
		{
			num = minimumWidthToCheckTap;
		}
		if (num2 < minimumHeightToCheckTap)
		{
			num2 = minimumHeightToCheckTap;
		}
		if (UseReleaseTap)
		{
			return MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + Position + new Vector2(textbox.paragraph.textframe.WidthAndHeight.X * 0.5f, textbox.paragraph.textframe.WidthAndHeight.Y * 0.5f) + offsetToDrawFromAnchor, 1f, num, num2, touchInput.ReleaseTapArray[0]);
		}
		return MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + Position + new Vector2(textbox.paragraph.textframe.WidthAndHeight.X * 0.5f, textbox.paragraph.textframe.WidthAndHeight.Y * 0.5f) + offsetToDrawFromAnchor, 1f, num, num2, touchInput.MultiTouchTapArray[0]);
	}

	public void UpdateTextBoxWithAnchor(float DeltaTime)
	{
		textbox.UpdateTextBox(DeltaTime);
		textbox.paragraph.textframe.UpdateColours(DeltaTime);
	}

	public void DrawTextBoxWithInternalSpriteFont(SpriteBatch pointspritebatch, Vector2 offset, bool drawWithFrame = true)
	{
		if (fontReference != null)
		{
			textbox.DrawTutorialBox(fontReference, pointspritebatch, textureReference, Position + offset + offsetToDrawFromAnchor);
		}
		else
		{
			textbox.DrawTutorialBox(springfontReference, pointspritebatch, textureReference, Position + offset + offsetToDrawFromAnchor);
		}
	}

	public void DrawTextBoxWithAnchor(SpriteFont GameFont, Texture2D HUDSheet, SpriteBatch pointspritebatch, Vector2 offset, bool DrawWithFrame = true)
	{
		DrawTextBoxWithAnchor(GameFont, HUDSheet, pointspritebatch, offset, DrawWithFrame, null);
	}

	public void DrawTextBoxWithAnchor(SpringFont springFont, Texture2D HUDSheet, SpriteBatch pointspritebatch, Vector2 offset, bool DrawWithFrame = true)
	{
		DrawTextBoxWithAnchor(null, HUDSheet, pointspritebatch, offset, DrawWithFrame, springFont);
	}

	private void DrawTextBoxWithAnchor(SpriteFont GameFont, Texture2D HUDSheet, SpriteBatch pointspritebatch, Vector2 offset, bool DrawWithFrame = true, SpringFont springFont = null)
	{
		if (GameFont != null)
		{
			textbox.DrawTutorialBox(GameFont, pointspritebatch, HUDSheet, Position + offset + offsetToDrawFromAnchor);
		}
		else if (springFont != null)
		{
			textbox.DrawTutorialBox(springFont, pointspritebatch, HUDSheet, Position + offset + offsetToDrawFromAnchor);
		}
	}
}
