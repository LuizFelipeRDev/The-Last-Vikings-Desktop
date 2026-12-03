using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class RootPiecePicker
{
	private RootPieceObject headPiece;

	private RootPieceObject bodyPiece;

	private RootPieceObject feetPiece;

	private RootPieceType currentPick = RootPieceType.NONE;

	private float pieceScale = 100f;

	public Vector2 vLocation;

	public RootPiecePicker(Vector2 locationOfParent)
	{
		currentPick = RootPieceType.HEAD;
		CreatePieces(locationOfParent);
		headPiece.SetAsTapped();
	}

	private void CreatePieces(Vector2 locationOfParent)
	{
		bodyPiece = new RootPieceObject(RootPieceType.BODY);
		bodyPiece.vLocation = locationOfParent;
		headPiece = new RootPieceObject(RootPieceType.HEAD);
		headPiece.vLocation = locationOfParent + new Vector2(0f, 0f - ((float)bodyPiece.DrawRect.Height * pieceScale + 10f));
		feetPiece = new RootPieceObject(RootPieceType.FEET);
		feetPiece.vLocation = locationOfParent + new Vector2(0f, (float)bodyPiece.DrawRect.Height * pieceScale + 10f);
		headPiece.scale = (bodyPiece.scale = (feetPiece.scale = pieceScale));
	}

	private void NewRootPieceTapped(RootPieceType rootPieceType)
	{
		CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.MAIN_PIECE_TAPPED, rootPieceType);
	}

	public void UpdateRootPiecePicker(float deltaTime, TouchInput touchInput)
	{
		bool flag = false;
		bodyPiece.vLocation = vLocation;
		headPiece.vLocation = vLocation + new Vector2(0f, 0f - ((float)bodyPiece.DrawRect.Height * pieceScale + 10f));
		feetPiece.vLocation = vLocation + new Vector2(0f, (float)bodyPiece.DrawRect.Height * pieceScale + 10f);
		bool flag2 = headPiece.UpdateRootPieceObject(deltaTime, touchInput);
		bool flag3 = bodyPiece.UpdateRootPieceObject(deltaTime, touchInput);
		flag = feetPiece.UpdateRootPieceObject(deltaTime, touchInput);
		if (flag2)
		{
			if (currentPick != RootPieceType.HEAD)
			{
				NewRootPieceTapped(RootPieceType.HEAD);
				currentPick = RootPieceType.HEAD;
			}
			bodyPiece.SetAsNotTapped();
			feetPiece.SetAsNotTapped();
		}
		else if (flag3)
		{
			if (RootPieceType.BODY != currentPick)
			{
				NewRootPieceTapped(RootPieceType.BODY);
				currentPick = RootPieceType.BODY;
			}
			headPiece.SetAsNotTapped();
			feetPiece.SetAsNotTapped();
		}
		else if (flag)
		{
			if (RootPieceType.FEET != currentPick)
			{
				NewRootPieceTapped(RootPieceType.FEET);
				currentPick = RootPieceType.FEET;
			}
			headPiece.SetAsNotTapped();
			bodyPiece.SetAsNotTapped();
		}
	}

	public void DrawRootPiecePicker(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		headPiece.DrawRootPieceObject(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
		bodyPiece.DrawRootPieceObject(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
		feetPiece.DrawRootPieceObject(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
	}
}
