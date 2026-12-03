using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class RootPieceObject : GameObject
{
	private GameObject middleFrame;

	private GameObject foreFrame;

	private GameObject piece;

	public RootPieceObject(RootPieceType pieceType)
	{
		DrawRect = new Rectangle(1, 1, 1, 1);
		middleFrame = new GameObject
		{
			DrawRect = DrawRect
		};
		foreFrame = new GameObject
		{
			DrawRect = DrawRect
		};
		SetAllColours((float)(int)Color.DimGray.R / 255f, (float)(int)Color.DimGray.G / 255f, (float)(int)Color.DimGray.B / 255f);
		middleFrame.SetAllColours(1f, 1f, 1f);
		foreFrame.SetAllColours((float)(int)Color.DimGray.R / 255f, (float)(int)Color.DimGray.G / 255f, (float)(int)Color.DimGray.B / 255f);
		piece = new GameObject();
		switch (pieceType)
		{
		case RootPieceType.HEAD:
			piece.DrawRect = new Rectangle(74, 453, 11, 8);
			break;
		case RootPieceType.BODY:
			piece.DrawRect = new Rectangle(86, 453, 9, 2);
			break;
		case RootPieceType.FEET:
			piece.DrawRect = new Rectangle(86, 456, 9, 3);
			break;
		}
		SetDrawOriginToCentre();
		middleFrame.SetDrawOriginToCentre();
		foreFrame.SetDrawOriginToCentre();
		piece.SetDrawOriginToCentre();
	}

	public void SetAsNotTapped()
	{
		foreFrame.SetAllColours((float)(int)Color.DimGray.R / 255f, (float)(int)Color.DimGray.G / 255f, (float)(int)Color.DimGray.B / 255f);
	}

	public void SetAsTapped()
	{
		foreFrame.SetAllColours(CustomisationScreenMasterManager.mainColour.X, CustomisationScreenMasterManager.mainColour.Y, CustomisationScreenMasterManager.mainColour.Z);
	}

	public bool UpdateRootPieceObject(float deltaTime, TouchInput touchInput)
	{
		bool result = false;
		UpdateColours(deltaTime);
		middleFrame.UpdateColours(deltaTime);
		foreFrame.UpdateColours(deltaTime);
		piece.UpdateColours(deltaTime);
		if (MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, touchInput.MultiTouchTapArray[0]))
		{
			foreFrame.SetAllColours(CustomisationScreenMasterManager.mainColour.X, CustomisationScreenMasterManager.mainColour.Y, CustomisationScreenMasterManager.mainColour.Z);
			result = true;
		}
		return result;
	}

	public void DrawRootPieceObject(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		middleFrame.Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * 0.9f * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		foreFrame.Draw(pointspritebatch, SpriteSheet, vLocation + offset, scale * 0.8f * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
		piece.Draw(pointspritebatch, HUDCommon, vLocation + offset, 6f * Sengine.ScreenRationReductionMultiplier.Y, 0f, DrawInToRectangle: true);
	}
}
