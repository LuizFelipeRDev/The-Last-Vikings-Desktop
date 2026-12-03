using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class EditedCharacterUI
{
	private CharacterPieceChanger changer;

	private Character currentlyEditedCharacter;

	private Random rndRef;

	public Vector2 vLocation;

	private bool saveOutfitToPlayerData;

	private CostumeData cosDataRef;

	private SkeletonData skelDataRef;

	public CharacterProfile mostRecentlyUpdatedProfile;

	public EditedCharacterUI(SpriteFont GameFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd, SpringFont springFont = null)
	{
		LoadPlayerProfileAndCharacter(playerProfile, cosData, skelData, rnd);
		rndRef = rnd;
		cosDataRef = cosData;
		skelDataRef = skelData;
		changer = new CharacterPieceChanger();
		changer.SetDefaultOutfit(currentlyEditedCharacter);
		CustomisationScreenMasterManager.eventManager.RegisterSubscriber(OnNewEvent);
	}

	public void LoadPlayerProfileAndCharacter(CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		CharacterProfile characterProfile = new CharacterProfile(playerProfile);
		if (characterProfile != null)
		{
			List<CharacterPiecesBaseData> list = playerProfile.AsCharacterPieceBaseData(skelData, cosData);
			currentlyEditedCharacter = new Character(new Rectangle(1, 1, 1, 1), rnd, 8f);
			currentlyEditedCharacter.SetUpCharacterPieces(list.ToArray(), 8f, 4, 0.08f, 1f, rnd);
			currentlyEditedCharacter.vLocation = (currentlyEditedCharacter.TargetLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y * 0.5f));
		}
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		switch (eventType)
		{
		case EventType.OUTFIT_CHANGED:
		{
			SelectablePiece selectablePiece = (SelectablePiece)data;
			changer.HandleNewCostumePieceChange(ref currentlyEditedCharacter, selectablePiece.PieceType, selectablePiece.Index, cosDataRef, skelDataRef, rndRef);
			break;
		}
		case EventType.RESTORE_OUTFIT_TAPPED:
			changer.RestoreOutfitToDefault(ref currentlyEditedCharacter, rndRef);
			break;
		case EventType.CONFIRM_OUTFIT_TAPPED:
			changer.SetDefaultOutfit(currentlyEditedCharacter);
			CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.EDITING_COMPLETE, changer.RetrieveLastCommitedOutfit(cosDataRef));
			break;
		}
	}

	internal static bool StolenPointVsAABB(Vector2 _p, Vector2 _topLeft, Vector2 _bottomRight)
	{
		if (_p.Y < _topLeft.Y)
		{
			return false;
		}
		if (_p.Y > _bottomRight.Y)
		{
			return false;
		}
		if (_p.X < _topLeft.X)
		{
			return false;
		}
		if (_p.X > _bottomRight.X)
		{
			return false;
		}
		return true;
	}

	public void UpdateEditCharacterUI(float deltaTime, TouchInput touchInput)
	{
		if (currentlyEditedCharacter == null)
		{
			return;
		}
		currentlyEditedCharacter.vLocation = (currentlyEditedCharacter.TargetLocation = vLocation);
		if (touchInput.MultiTouchTapArray[0].X > 0f)
		{
			float maxWidth = currentlyEditedCharacter.GetMaxWidth();
			if (StolenPointVsAABB(_topLeft: new Vector2(currentlyEditedCharacter.vLocation.X - maxWidth, currentlyEditedCharacter.vLocation.Y - 1.5f * currentlyEditedCharacter.GetHeightOfCharacter()), _bottomRight: new Vector2(currentlyEditedCharacter.vLocation.X + maxWidth, currentlyEditedCharacter.vLocation.Y), _p: touchInput.MultiTouchTapArray[0]))
			{
				if (currentlyEditedCharacter.FacingRightMultiplier == 1f)
				{
					currentlyEditedCharacter.FacingRightMultiplier = -1f;
				}
				else
				{
					currentlyEditedCharacter.FacingRightMultiplier = 1f;
				}
			}
		}
		currentlyEditedCharacter.UpdateColours(deltaTime);
		for (int i = 0; i < currentlyEditedCharacter.CharacterPieces.Count; i++)
		{
			currentlyEditedCharacter.CharacterPieces[i].UpdateColours(deltaTime);
		}
	}

	public void DrawEditCharacterUI(SpriteBatch pointspritebatch, Texture2D CostumeSheet)
	{
		if (currentlyEditedCharacter != null)
		{
			currentlyEditedCharacter.DrawCharacter(pointspritebatch, CostumeSheet, Vector2.Zero, _isDrawingBaseObject: false);
		}
	}
}
