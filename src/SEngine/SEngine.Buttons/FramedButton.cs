using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Lerp;

namespace SEngine.Buttons;

public class FramedButton : GameObject
{
	public static Vector3 ButtonPrimaryColour;

	public static Vector3 ButtonFrameColour;

	public static Vector3 ButtonPrimaryErrorColour;

	public static Vector3 ButtonFrameErrorColour;

	public static Vector3 ButtonPrimaryConfirmColour;

	public static Vector3 ButtonFrameConfirmColour;

	public static float ButtonTextSize;

	private static Vector2 DefaultButtonSize;

	private static float Static_BorderWidth;

	private static Rectangle PixelRect;

	private ScreenTransitionLerper screentransitionlerper;

	private string TextString01;

	private string TextString02;

	private bool usingTwoStrings;

	private Vector2 ButtonSize;

	private float bordersize;

	private Vector3 FrameClr;

	private Vector3 MainClr;

	public ButtonResultBaseClass buttonresultClass;

	private static float TextOffset;

	private GameObject StringColour;

	private static Vector3 TextColourNormal;

	private static Vector3 TextColourError;

	private static Vector3 TextColourConfirm;

	public FramedButton(Vector2 LocationOfButton, ScreenTransitionLerpType lerptype, string StringOne, ButtonResultBaseClass _buttonresult, float Width = -1f, string stringTwo = "null")
	{
		buttonresultClass = _buttonresult;
		DrawRect = PixelRect;
		DrawOrigin = new Vector2(0.5f, 0.5f);
		screentransitionlerper = new ScreenTransitionLerper(lerptype, Vector2.Zero);
		vLocation = LocationOfButton;
		TextString01 = StringOne;
		TextString02 = stringTwo;
		if (stringTwo != "null")
		{
			usingTwoStrings = true;
		}
		bordersize = Static_BorderWidth;
		ButtonSize = DefaultButtonSize;
		if (Width != -1f)
		{
			ButtonSize.X = Width;
		}
		MainClr = ButtonPrimaryColour;
		FrameClr = ButtonFrameColour;
		StringColour = new GameObject();
		StringColour.SetAllColours(TextColourNormal.X, TextColourNormal.Y, TextColourNormal.Z);
		StringColour.scale = ButtonTextSize;
	}

	public void SetToError()
	{
		StringColour.SetAllColours(TextColourError.X, TextColourError.Y, TextColourError.Z);
		MainClr = ButtonPrimaryErrorColour;
		FrameClr = ButtonFrameErrorColour;
	}

	public void SetToImportant()
	{
		StringColour.SetAllColours(TextColourConfirm.X, TextColourConfirm.Y, TextColourConfirm.Z);
		MainClr = ButtonPrimaryConfirmColour;
		FrameClr = ButtonFrameConfirmColour;
	}

	public void SetButtonString(string FirstString, string SecondString = null)
	{
		TextString01 = FirstString;
		if (SecondString != null)
		{
			TextString02 = SecondString;
			usingTwoStrings = true;
		}
		else
		{
			usingTwoStrings = false;
		}
	}

	public static void SetButtonDefaults(Vector3 BtnMainClr, Vector3 BtnFrameClr, Vector3 BtnErrorClr, Vector3 BtnFrameErrorClr, Vector3 BtnConfirmClr, Vector3 BtnConfirmFrameClr, Rectangle WhitepixelRect, Vector2 _DefaultButtonSize, SpriteFont GameFont, float BorderWidth, Vector3 _TextColourNormal, Vector3 _TextColourError, Vector3 _TextColourConfirm, float _TextOffset)
	{
		SetButtonDefaults(BtnMainClr, BtnFrameClr, BtnErrorClr, BtnFrameErrorClr, BtnConfirmClr, BtnConfirmFrameClr, WhitepixelRect, _DefaultButtonSize, BorderWidth, _TextColourConfirm, _TextColourError, _TextColourConfirm, _TextOffset, GameFont);
	}

	public static void SetButtonDefaults(Vector3 BtnMainClr, Vector3 BtnFrameClr, Vector3 BtnErrorClr, Vector3 BtnFrameErrorClr, Vector3 BtnConfirmClr, Vector3 BtnConfirmFrameClr, Rectangle WhitepixelRect, Vector2 _DefaultButtonSize, SpringFont springFont, float BorderWidth, Vector3 _TextColourNormal, Vector3 _TextColourError, Vector3 _TextColourConfirm, float _TextOffset)
	{
		SetButtonDefaults(BtnMainClr, BtnFrameClr, BtnErrorClr, BtnFrameErrorClr, BtnConfirmClr, BtnConfirmFrameClr, WhitepixelRect, _DefaultButtonSize, BorderWidth, _TextColourConfirm, _TextColourError, _TextColourConfirm, _TextOffset, null, springFont);
	}

	private static void SetButtonDefaults(Vector3 BtnMainClr, Vector3 BtnFrameClr, Vector3 BtnErrorClr, Vector3 BtnFrameErrorClr, Vector3 BtnConfirmClr, Vector3 BtnConfirmFrameClr, Rectangle WhitepixelRect, Vector2 _DefaultButtonSize, float BorderWidth, Vector3 _TextColourNormal, Vector3 _TextColourError, Vector3 _TextColourConfirm, float _TextOffset, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		PixelRect = WhitepixelRect;
		DefaultButtonSize = _DefaultButtonSize;
		Vector2 vector = Vector2.Zero;
		if (GameFont != null)
		{
			vector = GameFont.MeasureString("QWQWERTYUIOASDFKZXCBN");
		}
		else if (springFont != null)
		{
			vector = SpringFontUtil.MeasureString("QWQWERTYUIOASDFKZXCBN", springFont);
		}
		ButtonTextSize = DefaultButtonSize.Y / vector.Y;
		ButtonTextSize *= 0.85f;
		ButtonPrimaryColour = BtnMainClr;
		ButtonFrameColour = BtnFrameClr;
		ButtonPrimaryErrorColour = BtnErrorClr;
		ButtonFrameErrorColour = BtnFrameErrorClr;
		ButtonPrimaryConfirmColour = BtnConfirmClr;
		ButtonFrameConfirmColour = BtnConfirmFrameClr;
		Static_BorderWidth = BorderWidth;
		TextColourNormal = _TextColourNormal;
		TextColourConfirm = _TextColourConfirm;
		TextColourError = _TextColourError;
		TextOffset = _TextOffset;
	}

	public void SetNewButtonWidth(float Width, bool AddToExistingWidth = false)
	{
		if (AddToExistingWidth)
		{
			ButtonSize.X += Width;
		}
		else
		{
			ButtonSize.X = Width;
		}
	}

	public void SetNewScale(float Multiplier)
	{
		ButtonSize = DefaultButtonSize * Multiplier;
		StringColour.scale = ButtonTextSize * Multiplier;
	}

	public ButtonResultBaseClass UpdateFramedButton(Vector2[] MultiTouchTapArray, float DeltaTime, out bool PlayerPressedButton, Vector2 Offset)
	{
		PlayerPressedButton = false;
		ButtonResultBaseClass result = buttonresultClass;
		screentransitionlerper.UpdateScreenTransitionlerper(DeltaTime);
		if (screentransitionlerper.CloseEnoughForButtonPress)
		{
			for (int i = 0; i < MultiTouchTapArray.Length; i++)
			{
				if (MultiTouchTapArray[i].X >= 0f && !PlayerPressedButton)
				{
					PlayerPressedButton = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + screentransitionlerper.CurrentLerperOffset + Offset, 1f, ButtonSize.X + bordersize, (ButtonSize.Y + bordersize) * Sengine.ScreenRatioUpwardsMultiplier.Y, MultiTouchTapArray[i]);
					if (PlayerPressedButton)
					{
						MultiTouchTapArray[i] = new Vector2(-10000f, -10000f);
					}
				}
			}
		}
		return result;
	}

	public void DrawFramedButton(SpriteBatch pointspritebatch, SpriteFont GameFont, Texture2D SpriteSheet, Vector2 Offset)
	{
		DrawFramedButton(pointspritebatch, SpriteSheet, Offset, GameFont);
	}

	public void DrawFramedButton(SpriteBatch pointspritebatch, SpringFont springFont, Texture2D SpriteSheet, Vector2 Offset)
	{
		DrawFramedButton(pointspritebatch, SpriteSheet, Offset, null, springFont);
	}

	private void DrawFramedButton(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Vector2 Offset, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		Draw(pointspritebatch, SpriteSheet, vLocation + Offset + screentransitionlerper.CurrentLerperOffset, (ButtonSize + new Vector2(bordersize, bordersize)) * Sengine.ScreenRatioUpwardsMultiplier, 0f, DrawInToRectangle: true, DrawRect, fAlpha, new Color(FrameClr.X, FrameClr.Y, FrameClr.Z), DrawOrigin);
		Draw(pointspritebatch, SpriteSheet, vLocation + Offset + screentransitionlerper.CurrentLerperOffset, ButtonSize * Sengine.ScreenRatioUpwardsMultiplier, 0f, DrawInToRectangle: true, DrawRect, fAlpha, new Color(MainClr.X, MainClr.Y, MainClr.Z), DrawOrigin);
		if (!usingTwoStrings)
		{
			if (GameFont != null)
			{
				TextFunctions.DrawJustifiedText(TextString01, StringColour.scale, vLocation + Offset + screentransitionlerper.CurrentLerperOffset + new Vector2(0f, StringColour.scale * TextOffset), StringColour.GetColour(), StringColour.fAlpha, GameFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
			}
			else if (springFont != null)
			{
				TextFunctions.DrawJustifiedText(TextString01, StringColour.scale, vLocation + Offset + screentransitionlerper.CurrentLerperOffset + new Vector2(0f, StringColour.scale * TextOffset), StringColour.GetColour(), StringColour.fAlpha, springFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
			}
		}
	}
}
