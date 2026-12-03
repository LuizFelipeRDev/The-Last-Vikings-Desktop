using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Input;
using SEngine.Rendering;

namespace PixelCharacter;

public class Character : AnimatedGameObject
{
	public List<CharacterPiece> CharacterPieces;

	private List<bool> animStates;

	public Vector2 TargetLocation;

	public float WalkSpeed;

	public bool WillWorldOffsetDraw;

	public bool WillWorldOffsetDistanceDraw;

	public float FacingRightMultiplier;

	public int numOfFrames;

	public float frameRateMultiplier;

	public float frameRate;

	public bool DoNotUpdateTextBox;

	private int characterPieceCount;

	public Texture2D texturePointer;

	public TextBoxWithAnchor personalTextBox;

	private SpeechDirection currentBoxDirection;

	private float xNudgeFactorForTextbox = 0.6f;

	private float yNudgeFactorForTextbox = 0.7f * Sengine.ScreenRatioUpwardsMultiplier.Y;

	public bool IsSpeaking;

	public bool forceAnimation;

	public bool skipDrawPersonalTextBoxInNormalDraw;

	public int SpecialUseInt;

	private bool ScaleUpForPortrait;

	private Vector2 CharacterSize;

	private Vector2 NudgeFactor;

	private float BaseScale_ForCharacter_Unnassigned;

	private Character_TextBoxManager textboxmanager;

	public Character(Rectangle baseRectangle, Random rnd, float _scale, float _WalkSpeed = 25f, float FrameRateMultiPlier = 1f, bool _WorldOffsetDraw = false, int Frames = 4, float FrameRate = 0.08f, CharacterPiecesBaseData[] characterbasearray = null)
	{
		BaseScale_ForCharacter_Unnassigned = _scale;
		CharacterSize = Vector2.Zero;
		FacingRightMultiplier = 1f;
		numOfFrames = Frames;
		frameRateMultiplier = FrameRateMultiPlier;
		frameRate = FrameRate;
		SetUpAnimation(baseRectangle, Frames, StartOnRandomFrame: false, FrameRate * FrameRateMultiPlier, FrameRate * FrameRateMultiPlier, rnd);
		scale = _scale;
		WalkSpeed = _WalkSpeed;
		WillWorldOffsetDraw = _WorldOffsetDraw;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		IsAnimating = false;
		if (characterbasearray != null)
		{
			SetUpCharacterPieces(characterbasearray, _scale, Frames, FrameRate, FrameRateMultiPlier, rnd);
		}
	}

	private void InitAnimStates(CharacterPiecesBaseData[] characterbasearray)
	{
		animStates = new List<bool>();
		for (int i = 0; i < characterbasearray.Length; i++)
		{
			animStates.Add(characterbasearray[i].isAnimated);
		}
	}

	public void SetAllPiecesToAnimate(bool _Want)
	{
		IsAnimating = _Want;
		if (CharacterPieces == null)
		{
			return;
		}
		if (!_Want)
		{
			for (int i = 0; i < CharacterPieces.Count; i++)
			{
				CharacterPieces[i].IsAnimating = false;
			}
		}
		else
		{
			for (int j = 0; j < CharacterPieces.Count; j++)
			{
				CharacterPieces[j].IsAnimating = animStates[j];
			}
		}
	}

	public virtual void SetTextureToUse(Texture2D textureToUse)
	{
		texturePointer = textureToUse;
	}

	public void SayThis(SpriteFont spriteFont, SpeechDirection speechDirection, float textScale, string textToSay, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f)
	{
		SayThis(spriteFont, speechDirection, textScale, textToSay, Vector2.Zero, stringLength, LineHeightModifier);
	}

	public void SayThis(SpriteFont spriteFont, SpeechDirection speechDirection, float textScale, string textToSay, Vector2 ExtraOffset, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f)
	{
		SayThis(spriteFont, speechDirection, textScale, textToSay, ExtraOffset, stringLength, LineHeightModifier, null);
	}

	public void SayThis(SpringFont springFont, SpeechDirection speechDirection, float textScale, string textToSay, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f)
	{
		SayThis(springFont, speechDirection, textScale, textToSay, Vector2.Zero, stringLength, LineHeightModifier);
	}

	public void SayThis(SpringFont springFont, SpeechDirection speechDirection, float textScale, string textToSay, Vector2 ExtraOffset, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f)
	{
		SayThis(null, speechDirection, textScale, textToSay, ExtraOffset, stringLength, LineHeightModifier, springFont);
	}

	private void SayThis(SpriteFont spriteFont, SpeechDirection speechDirection, float textScale, string textToSay, Vector2 ExtraOffset, string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", float LineHeightModifier = 1f, SpringFont springFont = null)
	{
		if (textboxmanager == null)
		{
			textboxmanager = new Character_TextBoxManager();
		}
		IsSpeaking = true;
		if (spriteFont != null)
		{
			textboxmanager.SayThis(spriteFont, speechDirection, textScale, textToSay, ExtraOffset, ref personalTextBox, ref currentBoxDirection, this, stringLength, LineHeightModifier);
		}
		else if (springFont != null)
		{
			textboxmanager.SayThis(null, speechDirection, textScale, textToSay, ExtraOffset, ref personalTextBox, ref currentBoxDirection, this, stringLength, LineHeightModifier, springFont);
		}
	}

	public void StopTalkingAndCloseTextBox(bool instantClose = false)
	{
		if (personalTextBox != null)
		{
			IsSpeaking = false;
			if (!instantClose)
			{
				personalTextBox.textbox.DeactivateBox();
				return;
			}
			personalTextBox.textbox.DeactivateBox();
			personalTextBox.textbox.UpdateTextBox(100f);
		}
	}

	public Vector2 GetMouthPositionToFollowCurrentBoxDirection()
	{
		Vector2 result = vLocation;
		if (WillWorldOffsetDraw)
		{
			result = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
		}
		else if (WillWorldOffsetDistanceDraw)
		{
			result = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this, XOnly: true);
		}
		if (CharacterSize == Vector2.Zero)
		{
			SetCharacterSize();
		}
		Vector2 characterSize = CharacterSize;
		if (!WillWorldOffsetDraw)
		{
			_ = WillWorldOffsetDistanceDraw;
		}
		characterSize.X *= FacingRightMultiplier;
		characterSize.X *= 0.5f;
		if (currentBoxDirection == SpeechDirection.RIGHT && FacingRightMultiplier < 0f && personalTextBox.textbox.paragraph.textframe.SpeechBubblePointsLeft)
		{
			if (characterSize.X < 0f)
			{
				characterSize.X *= -1f;
			}
		}
		else if (currentBoxDirection == SpeechDirection.RIGHT && FacingRightMultiplier > 0f && !personalTextBox.textbox.paragraph.textframe.SpeechBubblePointsLeft && characterSize.X > 0f)
		{
			characterSize.X *= -1f;
		}
		characterSize.Y -= NudgeFactor.Y;
		if (characterSize.X > 0f)
		{
			characterSize.X -= NudgeFactor.X;
		}
		else
		{
			characterSize.X += NudgeFactor.X;
		}
		result.X += characterSize.X;
		result.Y -= characterSize.Y;
		return result;
	}

	public Character(Character copyThisCharacter, Random rnd, CharacterPiecesBaseData[] characterbasearray = null)
	{
		FacingRightMultiplier = 1f;
		numOfFrames = copyThisCharacter.numOfFrames;
		frameRateMultiplier = copyThisCharacter.frameRateMultiplier;
		frameRate = copyThisCharacter.frameRate;
		vLocation = (TargetLocation = copyThisCharacter.vLocation);
		Rectangle rootAnimationRectangle = new Rectangle(copyThisCharacter.DrawRect.X - copyThisCharacter.Frame * (copyThisCharacter.DrawRect.Width + 1), copyThisCharacter.DrawRect.Y, copyThisCharacter.DrawRect.Width, copyThisCharacter.DrawRect.Height);
		SetUpAnimation(rootAnimationRectangle, numOfFrames, StartOnRandomFrame: false, frameRate * frameRateMultiplier, frameRate * frameRateMultiplier, rnd);
		scale = copyThisCharacter.scale;
		WalkSpeed = copyThisCharacter.WalkSpeed;
		WillWorldOffsetDraw = copyThisCharacter.WillWorldOffsetDraw;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		if (characterbasearray != null)
		{
			SetUpCharacterPieces(characterbasearray, scale, numOfFrames, frameRate, frameRateMultiplier, rnd);
		}
		else
		{
			if (copyThisCharacter.CharacterPieces == null)
			{
				return;
			}
			List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
			foreach (CharacterPiece characterPiece in copyThisCharacter.CharacterPieces)
			{
				list.Add(characterPiece.cosPiece);
			}
			SetUpCharacterPieces(list.ToArray(), scale, numOfFrames, frameRate, frameRateMultiplier, rnd);
		}
	}

	public void SetUpCharacterPieces(CharacterPiecesBaseData[] characterbasearray, float _scale, int Frames, float FrameRate, float FrameRateMultiPlier, Random rnd)
	{
		CharacterPieces = new List<CharacterPiece>();
		for (int i = 0; i < characterbasearray.Length; i++)
		{
			CharacterPiece characterPiece = new CharacterPiece(characterbasearray[i]);
			if (characterbasearray[i].AlternateCostumes != null && characterbasearray[i].AlternateCostumes.Length != 0)
			{
				characterPiece.DrawRect = characterbasearray[i].AlternateCostumes[0];
			}
			else
			{
				characterPiece.DrawRect = characterbasearray[i].Drawrectangle;
			}
			characterPiece.scale = _scale;
			characterPiece.DrawOrigin = characterbasearray[i].DrawOrigin;
			characterPiece.SetUpAnimation(characterPiece.DrawRect, characterbasearray[i].nodeData.animFrames, StartOnRandomFrame: false, FrameRate * FrameRateMultiPlier, FrameRate * FrameRateMultiPlier, rnd);
			characterPiece.IsAnimating = characterbasearray[i].isAnimated;
			CharacterPieces.Add(characterPiece);
		}
		characterPieceCount = CharacterPieces.Count();
		InitAnimStates(characterbasearray);
	}

	public float GetHeightOfCharacter()
	{
		float result = 0f;
		if (CharacterPieces != null)
		{
			for (int i = 0; i < CharacterPieces.Count; i++)
			{
				if (string.Equals(CharacterPieces[i].cosPiece.pieceType, "humanhead", StringComparison.OrdinalIgnoreCase))
				{
					result = CharacterPieces[i].DrawOrigin.Y * scale;
					break;
				}
			}
		}
		else
		{
			result = DrawRect.Height;
		}
		return result;
	}

	public float GetFullHeightOfCharacter(bool GetInPixelsNotSize = false)
	{
		float num = 0f;
		if (DrawRect.Height > 0)
		{
			num = DrawRect.Height;
		}
		if (CharacterPieces != null)
		{
			for (int i = 0; i < CharacterPieces.Count; i++)
			{
				float y = CharacterPieces[i].DrawOrigin.Y;
				if (y > num)
				{
					num = y;
				}
			}
		}
		if (!GetInPixelsNotSize)
		{
			num *= scale;
		}
		return num;
	}

	public Vector2 GetMouthPositionOfCharacter()
	{
		Vector2 zero = Vector2.Zero;
		Vector2 vector;
		if (CharacterPieces != null)
		{
			int num = 2;
			if (CharacterPieces.Count == 1)
			{
				num = 1;
			}
			vector = new Vector2((float)CharacterPieces[CharacterPieces.Count - num].DrawRect.Width * scale * (0f - FacingRightMultiplier) * Sengine.ScreenRationReductionMultiplier.Y, CharacterPieces[CharacterPieces.Count - num].DrawOrigin.Y * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			zero = ((!WillWorldOffsetDraw) ? vLocation : RenderMath.TranslateWorldSpaceToScreenSpace(vLocation));
		}
		else
		{
			vector = new Vector2((float)DrawRect.Width * scale * (0f - FacingRightMultiplier), (float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			zero = ((!WillWorldOffsetDraw) ? vLocation : RenderMath.TranslateWorldSpaceToScreenSpace(vLocation));
		}
		_ = Orientation.IsLandscape;
		return zero - vector;
	}

	public float GetMaxWidth(bool GetFullWidth_NotWidestRectangle = false, bool RetunSizeInPixels = false)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = scale;
		if (RetunSizeInPixels)
		{
			num4 = 1f;
		}
		if (CharacterPieces != null)
		{
			for (int i = 0; i < CharacterPieces.Count; i++)
			{
				if (GetFullWidth_NotWidestRectangle)
				{
					num2 = Math.Max(num2, CharacterPieces[i].DrawOrigin.X * num4);
					num3 = Math.Max(num3, ((float)CharacterPieces[i].DrawRect.Width - CharacterPieces[i].DrawOrigin.X) * num4);
				}
				else
				{
					num = Math.Max(num, (float)CharacterPieces[i].DrawRect.Width * num4);
				}
			}
		}
		if (DrawRect.Width > 0)
		{
			num2 = Math.Max(num2, DrawOrigin.X * num4);
			num3 = Math.Max(num3, ((float)DrawRect.Width - DrawOrigin.X) * num4);
		}
		if (GetFullWidth_NotWidestRectangle)
		{
			num = Math.Max(num, num2 + num3);
		}
		return num;
	}

	public float GetWidthOfPiece(string pieceType)
	{
		float result = 0f;
		if (CharacterPieces != null)
		{
			IEnumerable<CharacterPiece> enumerable = CharacterPieces.Where((CharacterPiece CharacterPiece) => CharacterPiece.cosPiece.pieceType == pieceType);
			if (enumerable != null)
			{
				if (enumerable.Count() > 1)
				{
					throw new Exception("this shouldnt happen - why are there 2 of the same piece on one guy? inform sam!");
				}
				foreach (CharacterPiece item in enumerable)
				{
					result = (float)item.DrawRect.Width * scale;
				}
			}
			else
			{
				Logger.Print("NO PIECE FOUND WHILE TRYING TO GET WIDTH");
			}
		}
		return result;
	}

	public void SetToGreySilhouetteWithColor(Color clr, bool useColourTint)
	{
		for (int i = 0; i < CharacterPieces.Count; i++)
		{
			if (CharacterPieces[i].cosPiece.pieceType != "humanhead" && CharacterPieces[i].cosPiece.pieceType != "humantorso" && CharacterPieces[i].cosPiece.pieceType != "humanfeet")
			{
				OffsetSinglePieceToGreyScaleWithColourTint(CharacterPieces[i].cosPiece.pieceType, clr, useColourTint);
			}
		}
	}

	public void OffsetSinglePieceToGreyScaleWithColourTint(string pieceType, Color tintForPiece, bool useColorTint)
	{
		IEnumerable<CharacterPiece> enumerable = CharacterPieces.Where((CharacterPiece CharacterPiece) => CharacterPiece.cosPiece.pieceType == pieceType);
		if (enumerable == null)
		{
			return;
		}
		foreach (CharacterPiece item in enumerable)
		{
			item.DrawRect.Y += item.DrawRect.Height;
			if (useColorTint)
			{
				item.SetAllColours((int)tintForPiece.R, (int)tintForPiece.G, (int)tintForPiece.B);
			}
			item.SetUpAnimation(item.DrawRect, 5, StartOnRandomFrame: false, 1f, 1f, new Random());
		}
	}

	public List<Rectangle> CurrentDrawRectsAccountingForAnimation()
	{
		List<Rectangle> list = new List<Rectangle>();
		if (CharacterPieces != null && CharacterPieces.Count > 0)
		{
			for (int i = 0; i < CharacterPieces.Count; i++)
			{
				if (CharacterPieces[i].DrawRect.Width != 0)
				{
					_ = CharacterPieces[i].DrawRect.Height;
				}
				list.Add(new Rectangle(CharacterPieces[i].DrawRect.X, CharacterPieces[i].DrawRect.Y, CharacterPieces[i].DrawRect.Width, CharacterPieces[i].DrawRect.Height));
				if (CharacterPieces[i].DrawRect.Width != 0)
				{
					_ = CharacterPieces[i].DrawRect.Height;
				}
			}
		}
		return list;
	}

	public void SetLocation(Vector2 position)
	{
		vLocation = position;
		TargetLocation = position;
	}

	public void SetSpeechBubbleColour(Color colour)
	{
		personalTextBox.textbox.paragraph.textframe.SetAllColours((float)(int)colour.R / 255f, (float)(int)colour.G / 255f, (float)(int)colour.B / 255f);
		personalTextBox.textbox.paragraph.textframe.SetGradientColour(colour);
	}

	public void SetSpeechBubbleColour(float r, float g, float b)
	{
		personalTextBox.textbox.paragraph.textframe.SetAllColours(r, g, b);
		personalTextBox.textbox.paragraph.textframe.SetGradientColour(r, g, b);
	}

	public bool WasSpeechBubbleTapped(TouchInput touchInput, float minimumWidthToCheckTap = 100f, float minimumHeightToCheckTap = 60f)
	{
		return personalTextBox.CheckTextBoxForTap(touchInput, minimumWidthToCheckTap, minimumHeightToCheckTap);
	}

	public virtual void UpdateCharacter(float DeltaTime)
	{
		if (vLocation != TargetLocation)
		{
			if (!IsAnimating)
			{
				IsAnimating = true;
				for (int i = 0; i < characterPieceCount; i++)
				{
					CharacterPieces[i].IsAnimating = animStates[i];
				}
			}
			if (vLocation.X < TargetLocation.X)
			{
				FacingRightMultiplier = 1f;
				vLocation.X += WalkSpeed * DeltaTime;
				if (vLocation.X > TargetLocation.X)
				{
					StopWalking();
				}
			}
			else
			{
				FacingRightMultiplier = -1f;
				vLocation.X -= WalkSpeed * DeltaTime;
				if (vLocation.X < TargetLocation.X)
				{
					StopWalking();
				}
			}
		}
		else
		{
			StopWalking();
		}
		UpdateAnimation(DeltaTime);
		if (CharacterPieces != null)
		{
			for (int j = 0; j < characterPieceCount; j++)
			{
				if (CharacterPieces[j].IsAnimating)
				{
					CharacterPieces[j].UpdateAnimation(DeltaTime);
				}
				CharacterPieces[j].UpdateColours(DeltaTime);
			}
		}
		UpdateText(DeltaTime);
	}

	public void UpdateText(float DeltaTime)
	{
		if (personalTextBox != null && textboxmanager != null)
		{
			textboxmanager.UpdateCharacter_TextBoxManager(personalTextBox, DeltaTime, this);
		}
	}

	private void StopWalking()
	{
		vLocation = TargetLocation;
		if (!forceAnimation)
		{
			IsAnimating = false;
			Frame = 0;
			ForceSTopAndResetToFrameZero();
			for (int i = 0; i < characterPieceCount; i++)
			{
				CharacterPieces[i].ForceSTopAndResetToFrameZero();
				CharacterPieces[i].IsAnimating = false;
			}
		}
		else
		{
			IsAnimating = true;
		}
	}

	public void SetCharacterToStanding()
	{
		if (CharacterPieces != null && CharacterPieces.Count > 0)
		{
			TargetLocation = CharacterPieces[0].vLocation;
			CharacterPieces[0].SetAnimationDrawRectangle();
		}
		else
		{
			TargetLocation = vLocation;
		}
	}

	public void SetCharacterZDepth(float Z_Distance)
	{
		SetZDepth(Z_Distance);
		if (CharacterPieces != null)
		{
			for (int i = 0; i < characterPieceCount; i++)
			{
				CharacterPieces[i].SetZDepth(Z_Distance);
			}
		}
	}

	public CharacterPiecesBaseData[] PiecesAsBaseDataArray()
	{
		CharacterPiecesBaseData[] array = new CharacterPiecesBaseData[CharacterPieces.Count];
		for (int i = 0; i < array.Length; i++)
		{
			int numOfAltCostumes = 0;
			if (CharacterPieces[i].cosPiece.AlternateCostumes != null)
			{
				numOfAltCostumes = CharacterPieces[i].cosPiece.AlternateCostumes.Length;
			}
			array[i] = new CharacterPiecesBaseData(CharacterPieces[i].cosPiece.nodeData, CharacterPieces[i].cosPiece.Drawrectangle, numOfAltCostumes, CharacterPieces[i].cosPiece.isAnimated, CharacterPieces[i].cosPiece.DrawOrigin, CharacterPieces[i].cosPiece.pieceType, CharacterPieces[i].cosPiece.index);
			array[i].DrawOrigin = CharacterPieces[i].DrawOrigin;
		}
		return array;
	}

	public void SetCharacterAlpha(float alpha)
	{
		if (CharacterPieces != null)
		{
			for (int i = 0; i < characterPieceCount; i++)
			{
				CharacterPieces[i].fAlpha = (CharacterPieces[i].fTargetAlpha = alpha);
			}
		}
	}

	public bool CheckForCharacterTap(Vector2 touchlocation, Vector2 Offset_NoEffectOnWorldOffset)
	{
		bool result = false;
		if (touchlocation.X >= 0f)
		{
			Vector2 vector = vLocation + Offset_NoEffectOnWorldOffset;
			float num = 1f;
			if (WillWorldOffsetDistanceDraw)
			{
				vector = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this, XOnly: false, YOnly: false, Offset_NoEffectOnWorldOffset.X, Offset_NoEffectOnWorldOffset.Y);
				num = Sengine.WorldOriginandScale.Z;
			}
			else if (WillWorldOffsetDraw)
			{
				vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation + Offset_NoEffectOnWorldOffset);
				num = Sengine.WorldOriginandScale.Z;
			}
			if (CharacterSize == Vector2.Zero)
			{
				SetCharacterSize();
			}
			Vector2 characterSize = CharacterSize;
			if (!Orientation.IsLandscape)
			{
				characterSize.X *= Sengine.ScreenRationReductionMultiplier.Y;
			}
			if (MathStuff.CheckPointCollision(CollisionFromCentre: true, vector + new Vector2(0f, characterSize.Y * -0.5f), scale * num, characterSize.X, characterSize.Y, touchlocation))
			{
				result = true;
			}
		}
		return result;
	}

	public virtual void DrawCharacter(SpriteBatch pointspritebatch, Texture2D CostumeSheet, Texture2D ExtraTexture, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		DrawCharacter(pointspritebatch, CostumeSheet, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public virtual void DrawCharacterWithInternalTexturePointer(SpriteBatch pointspritebatch, SpriteFont GameFont, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		DrawCharacter(pointspritebatch, texturePointer, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public virtual void DrawCharacterWithInternalTexturePointer(SpriteBatch pointspritebatch, SpringFont springFont, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		DrawCharacter(pointspritebatch, texturePointer, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public virtual void DrawCharacterWithInternalTexturePointer(SpriteBatch pointspritebatch, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		DrawCharacter(pointspritebatch, texturePointer, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public virtual void DrawCharacter(SpriteBatch pointspritebatch, Texture2D CostumeSheet, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true, bool WorldOffsetDistanceDrawXOnly = false, bool WorldOffsetDistanceDrawYOnly = true)
	{
		float num = 1f;
		if (_isDrawingBaseObject && DrawRect.Width > 0)
		{
			if (WillWorldOffsetDraw)
			{
				WorldOffsetDraw(pointspritebatch, CostumeSheet, vLocation + Offset_NoEffectOnWorldOffset, new Vector2(scale * FacingRightMultiplier, scale), 0f);
			}
			else if (WillWorldOffsetDistanceDraw)
			{
				if (Orientation.IsLandscape)
				{
					WorldOffsetDistanceDraw(pointspritebatch, CostumeSheet, UseVectorScale: true, new Vector2(scale * FacingRightMultiplier, scale * Sengine.ScreenRatioUpwardsMultiplier.Y), CheckCull: false, UseZDepthForScale: false, XOnly: true);
				}
				else
				{
					WorldOffsetDistanceDraw(pointspritebatch, CostumeSheet, UseVectorScale: true, new Vector2(scale * FacingRightMultiplier, scale * Sengine.ScreenRationReductionMultiplier.Y), CheckCull: false, UseZDepthForScale: false, XOnly: true);
				}
			}
			else if (Orientation.IsLandscape)
			{
				Draw(pointspritebatch, CostumeSheet, Offset_NoEffectOnWorldOffset, new Vector2(scale * FacingRightMultiplier, scale * Sengine.ScreenRatioUpwardsMultiplier.Y));
			}
			else
			{
				Draw(pointspritebatch, CostumeSheet, Offset_NoEffectOnWorldOffset, new Vector2(scale * FacingRightMultiplier, scale * Sengine.ScreenRationReductionMultiplier.Y));
			}
		}
		if (CharacterPieces != null)
		{
			for (int i = 0; i < characterPieceCount; i++)
			{
				if (CharacterPieces[i].DrawRect.Width <= 0)
				{
					continue;
				}
				CharacterPieces[i].fAlpha = (CharacterPieces[i].fTargetAlpha = fAlpha);
				CharacterPieces[i].SetAllColours(fRed, fGreen, fBlue);
				if (WillWorldOffsetDraw)
				{
					CharacterPieces[i].WorldOffsetDraw(pointspritebatch, CostumeSheet, vLocation + Offset_NoEffectOnWorldOffset, new Vector2(scale * FacingRightMultiplier, scale), 0f);
					continue;
				}
				if (WillWorldOffsetDistanceDraw)
				{
					WorldOffsetDistanceDraw(pointspritebatch, CostumeSheet, CheckCull: false, WorldOffsetDistanceDrawXOnly, WorldOffsetDistanceDrawYOnly);
					continue;
				}
				float y = Sengine.ScreenRatioUpwardsMultiplier.Y;
				if (!Orientation.IsLandscape)
				{
					y = Sengine.ScreenRationReductionMultiplier.Y;
				}
				CharacterPieces[i].Draw(pointspritebatch, CostumeSheet, vLocation + Offset_NoEffectOnWorldOffset, new Vector2(scale * FacingRightMultiplier, scale * y));
			}
		}
		if (!DoNotUpdateTextBox && !skipDrawPersonalTextBoxInNormalDraw)
		{
			DrawPersonalTextBox(pointspritebatch, Offset_NoEffectOnWorldOffset);
		}
	}

	public void DrawPersonalTextBox(SpriteBatch pointspritebatch, Vector2 Offset_NoEffectOnWorldOffset)
	{
		if (personalTextBox != null)
		{
			textboxmanager.DrawCharacter_TextBoxManager(personalTextBox, pointspritebatch, Offset_NoEffectOnWorldOffset);
		}
	}

	public void SetPositionOnRotate(float BaseScale_ForCharacter, bool _ScaleUpForPortrait = true)
	{
		BaseScale_ForCharacter_Unnassigned = BaseScale_ForCharacter;
		ScaleUpForPortrait = _ScaleUpForPortrait;
		scale = OrientationMath.GetScaleToMatchRotation(BaseScale_ForCharacter);
		if (CharacterPieces != null)
		{
			for (int i = 0; i < characterPieceCount; i++)
			{
				CharacterPieces[i].scale = scale;
			}
		}
		if (personalTextBox != null && textboxmanager != null)
		{
			textboxmanager.SetPositionsOnRotate(ref personalTextBox, this);
		}
		_ = Orientation.IsLandscape;
		SetCharacterSize();
	}

	public void SetCharacterSize()
	{
		NudgeFactor = new Vector2(3f, 4f) * BaseScale_ForCharacter_Unnassigned;
		CharacterSize.X = GetMaxWidth(GetFullWidth_NotWidestRectangle: true, RetunSizeInPixels: true);
		CharacterSize.Y = GetFullHeightOfCharacter(GetInPixelsNotSize: true);
		if (Orientation.IsLandscape)
		{
			CharacterSize *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else if (ScaleUpForPortrait)
		{
			CharacterSize = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(CharacterSize, RetainSquare: false);
			NudgeFactor = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(NudgeFactor, RetainSquare: false);
		}
		if (BaseScale_ForCharacter_Unnassigned == -1f)
		{
			BaseScale_ForCharacter_Unnassigned = 3f;
		}
		CharacterSize *= BaseScale_ForCharacter_Unnassigned;
	}
}
