using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Player;

namespace SEngine.Text;

public class TextBox
{
	public static bool SetUpTutorialReady;

	public ParagraphTeletext paragraph;

	public bool ActiveForUpdate;

	public float VerticalScale;

	private bool Deactivating;

	private float timer;

	public static float tapDelay = 0.3f;

	private string debugString;

	public TextBox()
	{
		Deactivating = false;
	}

	public void ResetTutorial()
	{
		VerticalScale = 0f;
	}

	public void SetUpTextBox(string StringToDraw, SpriteFont GameFont, Vector2 Position, string stringLength, float tscale, float ForceWidthToThisValue = -1f, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, bool SetToUppere = true)
	{
		SetUpTextBox(StringToDraw, Position, stringLength, tscale, ForceWidthToThisValue, FlashingCursorAtEnd, FrameScale, LineHeightModifier, GameFont, null, SetToUppere);
	}

	public void SetUpTextBox(string StringToDraw, SpringFont springFont, Vector2 Position, string stringLength, float tscale, float ForceWidthToThisValue = -1f, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, bool SetToUppere = true)
	{
		SetUpTextBox(StringToDraw, Position, stringLength, tscale, ForceWidthToThisValue, FlashingCursorAtEnd, FrameScale, LineHeightModifier, null, springFont, SetToUppere);
	}

	private void SetUpTextBox(string StringToDraw, Vector2 Position, string stringLength, float tscale, float ForceWidthToThisValue = -1f, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, SpriteFont GameFont = null, SpringFont springFont = null, bool SetToUppere = true)
	{
		timer = 0f;
		VerticalScale = 0f;
		ActiveForUpdate = true;
		if (SetToUppere)
		{
			StringToDraw = StringToDraw.ToUpper();
		}
		paragraph = new ParagraphTeletext(DrawWithaFrame: true);
		debugString = StringToDraw;
		if (GameFont != null)
		{
			paragraph.SetUpParagraph(Position, 0f, GameFont, tscale, StringToDraw, stringLength, drawWithFrame: true, FlashingCursorAtEnd, FrameScale, LineHeightModifier);
		}
		else
		{
			paragraph.SetUpParagraph(Position, 0f, springFont, tscale, StringToDraw, stringLength, drawWithFrame: true, FlashingCursorAtEnd, FrameScale, LineHeightModifier);
		}
		paragraph.linemaker.scale = tscale;
		if (!SetToUppere)
		{
			paragraph.linemaker.UpperCase = false;
		}
	}

	public void SetToDrawFromBottomSpeechTag()
	{
		paragraph.linemaker.vLocation.Y -= paragraph.textframe.WidthAndHeight.Y + paragraph.textframe.SpechBubbleExtraHeightForTag;
	}

	public bool TryToCompleteParagraph()
	{
		if (paragraph.ParagraphIsComplete)
		{
			return true;
		}
		VerticalScale = 1f;
		paragraph.AutoCompleteParagraph();
		return false;
	}

	public void AutoCompleteParagraph()
	{
		VerticalScale = 1f;
		paragraph.AutoCompleteParagraph();
	}

	public void UpdateTextBox(float DeltaTime)
	{
		if (ActiveForUpdate)
		{
			if (Deactivating && VerticalScale > 0f)
			{
				VerticalScale -= DeltaTime * 8f;
				VerticalScale = Math.Max(0f, VerticalScale);
				if (VerticalScale < 0.01f)
				{
					VerticalScale = 0f;
				}
			}
			else if (VerticalScale < 1f && !Deactivating)
			{
				VerticalScale += DeltaTime * 8f;
				VerticalScale = Math.Min(1f, VerticalScale);
			}
			else
			{
				paragraph.UpdateParagraphTeleText(DeltaTime);
			}
		}
		timer += DeltaTime;
	}

	public void CheckForTapToSkipText(Vector2[] MultiTouchTapArray, bool clearInputs, PlayerInputState playerinputstate)
	{
		if (paragraph == null || paragraph.ParagraphIsComplete || !(timer >= tapDelay))
		{
			return;
		}
		if (playerinputstate.BackbuttonPressed)
		{
			UpdateTextBox(100f);
			timer = 0f;
			return;
		}
		for (int i = 0; i < MultiTouchTapArray.Length; i++)
		{
			if (MultiTouchTapArray[i].X > 0f && MultiTouchTapArray[i].Y > 0f)
			{
				UpdateTextBox(100f);
				timer = 0f;
				if (clearInputs)
				{
					MultiTouchTapArray[i] = new Vector2(-1000f, -1000f);
				}
			}
		}
	}

	public void DeactivateBox()
	{
		Deactivating = true;
	}

	public float GetTextBoxWidth()
	{
		if (paragraph.textframe != null)
		{
			return paragraph.textframe.WidthAndHeight.X;
		}
		return 0f;
	}

	public void DrawTutorialBox(SpriteFont GameFont, SpriteBatch pointspritebatch, Texture2D HUDSheet)
	{
		DrawTutorialBox(GameFont, pointspritebatch, HUDSheet, Vector2.Zero);
	}

	public void DrawTutorialBox(SpriteFont GameFont, SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset)
	{
		DrawTutorialBox(GameFont, pointspritebatch, HUDSheet, Offset, DrawFromCentre: false);
	}

	public void DrawTutorialBox(SpriteFont GameFont, SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset, bool DrawFromCentre)
	{
		DrawTutorialBox(pointspritebatch, HUDSheet, Offset, DrawFromCentre, GameFont);
	}

	public void DrawTutorialBox(SpringFont springFont, SpriteBatch pointspritebatch, Texture2D HUDSheet)
	{
		DrawTutorialBox(springFont, pointspritebatch, HUDSheet, Vector2.Zero);
	}

	public void DrawTutorialBox(SpringFont springFont, SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset)
	{
		DrawTutorialBox(springFont, pointspritebatch, HUDSheet, Offset, DrawFromCentre: false);
	}

	public void DrawTutorialBox(SpringFont springFont, SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset, bool DrawFromCentre)
	{
		DrawTutorialBox(pointspritebatch, HUDSheet, Offset, DrawFromCentre: false, null, springFont);
	}

	private void DrawTutorialBox(SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset, bool DrawFromCentre = false, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		if (VerticalScale > 0f)
		{
			if (DrawFromCentre)
			{
				Offset.X -= paragraph.textframe.WidthAndHeight.X * 0.5f;
			}
			if (GameFont != null)
			{
				paragraph.DrawParagraphTeletext(GameFont, pointspritebatch, HUDSheet, VerticalScale, Offset, !Deactivating);
			}
			else if (springFont != null)
			{
				paragraph.DrawParagraphTeletext(springFont, pointspritebatch, HUDSheet, VerticalScale, Offset, !Deactivating);
			}
		}
	}
}
