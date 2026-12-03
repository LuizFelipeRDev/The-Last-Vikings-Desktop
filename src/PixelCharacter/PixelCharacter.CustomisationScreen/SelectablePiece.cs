using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;
using SEngine.Lerp;

namespace PixelCharacter.CustomisationScreen;

internal class SelectablePiece : GameObject
{
	private GameObject middleFrame;

	private GameObject foreFrame;

	private GameObject piece;

	private PopLerper popper;

	private string pieceType;

	private int index;

	private float frameScale = 106f;

	private bool isUnlocked;

	public int Index => index;

	public string PieceType => pieceType;

	public SelectablePiece(CharacterPiecesBaseData pieceData, int _indexInList, CostumeData cosData)
	{
		index = _indexInList;
		pieceType = pieceData.pieceType;
		DrawRect = new Rectangle(1, 1, 1, 1);
		SetDrawOriginToCentre();
		middleFrame = new GameObject();
		middleFrame.DrawRect = new Rectangle(1, 1, 1, 1);
		middleFrame.SetDrawOriginToCentre();
		foreFrame = new GameObject();
		foreFrame.DrawRect = new Rectangle(1, 1, 1, 1);
		foreFrame.SetDrawOriginToCentre();
		scale = (middleFrame.scale = (foreFrame.scale = frameScale));
		piece = new GameObject();
		piece.DrawRect = pieceData.Drawrectangle;
		piece.SetDrawOriginToCentre();
		piece.scale = 3.5f;
		isUnlocked = cosData.GetPiecesFor(pieceData.pieceType)[_indexInList].isUnlocked;
		SetAllColours((float)(int)Color.DimGray.R / 255f, (float)(int)Color.DimGray.G / 255f, (float)(int)Color.DimGray.B / 255f);
		middleFrame.SetAllColours(1f, 1f, 1f);
		foreFrame.SetAllColours(1f, 1f, 1f);
		if (!isUnlocked)
		{
			piece.SetAllColours(0.1f, 0.1f, 0.1f);
			piece.fAlpha = (piece.fTargetAlpha = 0.3f);
		}
		popper = new PopLerper(1f, 1f, 1f, 1f, 1f);
	}

	public void SetAsCurrentlyUnselected()
	{
		if (isUnlocked)
		{
			middleFrame.SetAllColours(1f, 1f, 1f);
		}
	}

	public void SetAsCurrentlySelected()
	{
		if (isUnlocked)
		{
			middleFrame.SetAllColours(CustomisationScreenMasterManager.mainColour.X, CustomisationScreenMasterManager.mainColour.Y, CustomisationScreenMasterManager.mainColour.Z);
			popper = new PopLerper(1f, 1.1f);
		}
	}

	private void BoundsAlphaCheck(float leftBound, float rightBound)
	{
		if (vLocation.X < leftBound || vLocation.X > rightBound)
		{
			float num = 0f;
			if (vLocation.X < leftBound)
			{
				num = 1f - Math.Abs(vLocation.X - leftBound) / 100f * 6f;
			}
			else if (vLocation.X > rightBound)
			{
				num = 1f - Math.Abs(vLocation.X - rightBound) / 100f * 6f;
			}
			fAlpha = (fTargetAlpha = num);
			middleFrame.fAlpha = (middleFrame.fTargetAlpha = num);
			piece.fAlpha = (piece.fTargetAlpha = num);
		}
		else
		{
			fAlpha = (fTargetAlpha = 1f);
			middleFrame.fAlpha = (middleFrame.fTargetAlpha = 1f);
			piece.fAlpha = (piece.fTargetAlpha = 1f);
		}
	}

	public void UpdateBoundsAlphaCheck(float leftBound, float rightBound)
	{
		BoundsAlphaCheck(leftBound, rightBound);
	}

	public bool UpdateSelectablePiece(float deltaTime, TouchInput touchInput)
	{
		UpdateColours(deltaTime);
		middleFrame.UpdateColours(deltaTime);
		piece.UpdateColours(deltaTime);
		popper.OnUpdate(deltaTime);
		bool flag = false;
		flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, touchInput.MultiTouchTapArray[0]);
		if (!isUnlocked)
		{
			flag = false;
		}
		return flag;
	}

	public void DrawSelectablePiece(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * popper.CurrentValue * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		middleFrame.Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * 0.9f * popper.CurrentValue * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		foreFrame.Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * 0.8f * popper.CurrentValue * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		piece.Draw(pointspritebatch, CostumeSheet, vLocation + offset, piece.scale * popper.CurrentValue * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
	}
}
