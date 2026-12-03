using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using PixelCharacter.CustomisationScreen.EditorUI.SelectablePieceGroup;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class SelectablePiecePicker
{
	private SelectablePieceCollection pieceCollection;

	private SelectablePieceContainer pieceContainer;

	private SelectablePieceCycler cycler;

	private SpriteFont gameFontPointer;

	private SpringFont springFontPointer;

	private GameObject nextButton;

	private GameObject prevbutton;

	private Vector2 parentLocation;

	private Vector2 originalParentLocation;

	private float cyclerXAsOffset;

	public Vector2 vLocation;

	private float buttonTapExtraWidth = 20f;

	private int currentPage;

	public SelectablePiecePicker(SpriteFont GameFont, Vector2 locationOfParent, CostumeData cosData, SkeletonData skelData, SpringFont springFont = null)
	{
		gameFontPointer = GameFont;
		springFontPointer = springFont;
		parentLocation = locationOfParent;
		originalParentLocation = parentLocation;
		CreatePrevNextButtons();
		pieceCollection = new SelectablePieceCollection(SubPieceType.HAT, cosData, skelData);
		pieceContainer = new SelectablePieceContainer(gameFontPointer, pieceCollection, parentLocation, cosData, springFontPointer);
		RecreateCycler();
		CustomisationScreenMasterManager.eventManager.RegisterSubscriber(OnNewEvent);
	}

	private void RecreateCycler()
	{
		currentPage = 0;
		cycler = new SelectablePieceCycler(800f, 100f, _allowWrapAround: true, 4f, pieceContainer.MaxPages);
		cycler.SetTargetLocations(parentLocation, parentLocation + new Vector2(0f - Sengine.ReferenceScreenRes.X, 0f), parentLocation + new Vector2(Sengine.ReferenceScreenRes.X, 0f));
		cycler.AttachListeners(OnTapNextComplete, OnTapPreviousComplete);
	}

	private void OnTapNextComplete()
	{
		pieceContainer.ChangePieces(pieceCollection, currentPage);
	}

	private void OnTapPreviousComplete()
	{
		pieceContainer.ChangePieces(pieceCollection, currentPage);
	}

	private void CreatePrevNextButtons()
	{
		nextButton = new GameObject();
		nextButton.DrawRect = CustomisationDrawRectData.rightArrow;
		nextButton.SetDrawOriginToCentre();
		prevbutton = new GameObject();
		prevbutton.DrawRect = CustomisationDrawRectData.leftArrow;
		prevbutton.SetDrawOriginToCentre();
		nextButton.scale = (prevbutton.scale = 4f);
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		switch (eventType)
		{
		case EventType.SUB_PIECE_TAPPED:
			pieceContainer.UnselectAllPieces();
			NewSubpieceTypeWasPicked((SubPieceType)data);
			break;
		case EventType.RESTORE_OUTFIT_TAPPED:
			pieceContainer.UnselectAllPieces();
			break;
		case EventType.CONFIRM_OUTFIT_TAPPED:
			pieceContainer.UnselectAllPieces();
			break;
		}
	}

	private void NewSubpieceTypeWasPicked(SubPieceType type)
	{
		pieceCollection.ChangeToNewPiece(type);
		pieceContainer.ChangePieces(pieceCollection, 0);
		RecreateCycler();
	}

	public void UpdateSelectablePiecePicker(float deltaTime, TouchInput touchInput, Vector2 locationOfParent)
	{
		parentLocation = locationOfParent;
		nextButton.vLocation = vLocation + new Vector2(440f, 0f);
		prevbutton.vLocation = vLocation + new Vector2(-440f, 0f);
		pieceContainer.leftBound = vLocation.X - 390f;
		pieceContainer.rightBound = vLocation.X + 390f;
		bool _isCurrentlyCycling = false;
		bool pressedNextPage = MathStuff.CheckPointCollision(CollisionFromCentre: true, nextButton.vLocation, nextButton.scale, (float)nextButton.DrawRect.Width + buttonTapExtraWidth, (float)nextButton.DrawRect.Height + buttonTapExtraWidth, touchInput.MultiTouchTapArray[0]);
		bool pressedPreviousPage = MathStuff.CheckPointCollision(CollisionFromCentre: true, prevbutton.vLocation, prevbutton.scale, (float)prevbutton.DrawRect.Width + buttonTapExtraWidth, (float)prevbutton.DrawRect.Height + buttonTapExtraWidth, touchInput.MultiTouchTapArray[0]);
		Vector2 vector = cycler.UpdateSelectablePieceCycler(deltaTime, ref currentPage, pressedNextPage, pressedPreviousPage, _doCycleRepeat: true, ref _isCurrentlyCycling);
		if (_isCurrentlyCycling)
		{
			touchInput.EmptyTouchInput();
		}
		nextButton.UpdateColours(deltaTime);
		prevbutton.UpdateColours(deltaTime);
		cyclerXAsOffset = vector.X - originalParentLocation.X;
		pieceContainer.vLocation = vLocation + new Vector2(cyclerXAsOffset, 0f);
		pieceContainer.UpdateContainer(deltaTime, touchInput, parentLocation);
	}

	public void DrawSelectablePiecePicker(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		pieceContainer.DrawContainer(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
		nextButton.Draw(pointspritebatch, HUDCommon, offset);
		prevbutton.Draw(pointspritebatch, HUDCommon, offset);
	}
}
