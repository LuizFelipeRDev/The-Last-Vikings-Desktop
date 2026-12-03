using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class EditorUIManager
{
	private RootPieceFrame rootPieceUI;

	private SubPieceGroupFrame subPieceUI;

	private SelectablePieceFrame selectablePieceUI;

	private LerpHandler_Float rootFrameLerper;

	private LerpHandler_Float subFrameLerper;

	private LerpHandler_Float selectablePieceUILerper;

	public Vector2 vLocation;

	public EditorUIManager(SpriteFont spriteFont, CostumeData cosData, SkeletonData skelData)
		: this(spriteFont, null, cosData, skelData)
	{
	}

	public EditorUIManager(SpringFont springFont, CostumeData cosData, SkeletonData skelData)
		: this(null, springFont, cosData, skelData)
	{
	}

	private EditorUIManager(SpriteFont spriteFont, SpringFont springFont, CostumeData cosData, SkeletonData skelData)
	{
		rootFrameLerper = new LerpHandler_Float();
		rootFrameLerper.Value = (rootFrameLerper.TargetValue = 0f);
		rootFrameLerper.SetLerp(SetStartingSize: true, rootFrameLerper.Value, 0f, 3f);
		subFrameLerper = new LerpHandler_Float();
		subFrameLerper.Value = (subFrameLerper.TargetValue = 0f);
		subFrameLerper.SetLerp(SetStartingSize: true, subFrameLerper.Value, 0f, 3f);
		selectablePieceUILerper = new LerpHandler_Float();
		selectablePieceUILerper.Value = (selectablePieceUILerper.TargetValue = 0f);
		selectablePieceUILerper.SetLerp(SetStartingSize: true, selectablePieceUILerper.Value, 0f, 3f);
		if (spriteFont != null)
		{
			rootPieceUI = new RootPieceFrame(spriteFont);
			subPieceUI = new SubPieceGroupFrame(spriteFont);
			selectablePieceUI = new SelectablePieceFrame(spriteFont, cosData, skelData, null);
		}
		else
		{
			rootPieceUI = new RootPieceFrame(springFont);
			subPieceUI = new SubPieceGroupFrame(springFont);
			selectablePieceUI = new SelectablePieceFrame(null, cosData, skelData, springFont);
		}
		CustomisationScreenMasterManager.eventManager.RegisterSubscriber(OnNewEvent);
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		switch (eventType)
		{
		case EventType.MAIN_PIECE_TAPPED:
			subFrameLerper.Value = (subFrameLerper.TargetValue = 2000f);
			subFrameLerper.SetLerp(SetStartingSize: true, subFrameLerper.Value, 0f, 3f);
			break;
		case EventType.SUB_PIECE_TAPPED:
			selectablePieceUILerper.Value = (selectablePieceUILerper.TargetValue = 2000f);
			selectablePieceUILerper.SetLerp(SetStartingSize: true, selectablePieceUILerper.Value, 0f, 3f);
			break;
		}
	}

	public void UpdateEditorUIManager(float deltaTime, TouchInput touchInput)
	{
		rootFrameLerper.UpdateLerpHandler(deltaTime);
		subFrameLerper.UpdateLerpHandler(deltaTime);
		selectablePieceUILerper.UpdateLerpHandler(deltaTime);
		rootPieceUI.vLocation = vLocation + new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - 130f, -80f);
		subPieceUI.vLocation = vLocation + new Vector2(0f - (Sengine.ReferenceScreenRes.X * 0.5f - 130f), -80f);
		selectablePieceUI.vLocation = vLocation + new Vector2(0f, Sengine.ReferenceScreenRes.Y * 0.5f - 154f);
		rootPieceUI.UpdateRootPieceFrame(deltaTime, touchInput);
		subPieceUI.UpdateSubPieceGroupFrame(deltaTime, touchInput);
		selectablePieceUI.UpdateSelectablePieceFrame(deltaTime, touchInput);
	}

	public void DrawEditorUIManager(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, SpringFont springFont = null)
	{
		rootPieceUI.DrawRootPieceFrame(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, new Vector2(rootFrameLerper.Value, 0f), springFont);
		subPieceUI.DrawSubPieceGroupFrame(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, new Vector2(0f - subFrameLerper.Value, 0f), springFont);
		selectablePieceUI.DrawSelectablePieceFrame(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, new Vector2(0f, selectablePieceUILerper.Value), springFont);
	}
}
