using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

public class CustomisationScreenMasterManager
{
	public delegate void OnConfirmOutfitComplete(CharacterProfile confirmedProfile);

	private EditorUIManager editorUIManager;

	private ScreenUIManager screenUIManager;

	internal static CustomisationScreenEventManager eventManager;

	public Vector2 vLocation;

	private static Texture2D characterSheet;

	private static Texture2D spriteSheet;

	private static Texture2D HUDSheet;

	private static Texture2D HUDCommon;

	private static SpriteFont spriteFont;

	private static SpringFont springFont;

	internal static Vector3 mainColour;

	internal static Vector3 frameColour;

	internal static Vector3 textColour;

	internal static float buttonBorderThickness;

	private static OnConfirmOutfitComplete _onOutfitConfirmedCallback;

	public CustomisationScreenMasterManager(SpriteFont spriteFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		eventManager = new CustomisationScreenEventManager();
		editorUIManager = new EditorUIManager(spriteFont, cosData, skelData);
		screenUIManager = new ScreenUIManager(spriteFont, playerProfile, cosData, skelData, rnd);
		eventManager.RegisterSubscriber(OnNewEvent);
	}

	public void SetTextures(Texture2D costumeSheet, Texture2D SpriteSheet, Texture2D hudSheet, Texture2D hudCommon, SpriteFont gameFont, SpringFont _springFont = null)
	{
		spriteSheet = SpriteSheet;
		characterSheet = costumeSheet;
		HUDSheet = hudSheet;
		HUDCommon = hudCommon;
		spriteFont = gameFont;
		springFont = _springFont;
	}

	public CustomisationScreenMasterManager(SpringFont _springFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		eventManager = new CustomisationScreenEventManager();
		editorUIManager = new EditorUIManager(_springFont, cosData, skelData);
		screenUIManager = new ScreenUIManager(_springFont, playerProfile, cosData, skelData, rnd);
		eventManager.RegisterSubscriber(OnNewEvent);
	}

	public static void SetColourDefaults(Vector3 MainColour, Vector3 FrameColour, Vector3 TextColour)
	{
		mainColour = MainColour;
		frameColour = FrameColour;
		textColour = TextColour;
	}

	public static void SetButtonDefaults(float borderThickness)
	{
		buttonBorderThickness = borderThickness;
	}

	public static void SetOnOutfitConfirmCallback(OnConfirmOutfitComplete onOutfitConfirmCallback)
	{
		_onOutfitConfirmedCallback = onOutfitConfirmCallback;
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		switch (eventType)
		{
		case EventType.EDITING_COMPLETE:
		{
			CharacterProfile confirmedProfile = (CharacterProfile)data;
			_onOutfitConfirmedCallback?.Invoke(confirmedProfile);
			break;
		}
		default:
			_ = 5;
			break;
		case EventType.BACK_TAPPED:
			break;
		}
	}

	public void UpdateCharacterCreationMasterManager(float deltaTime, TouchInput touchInput)
	{
		editorUIManager.vLocation = vLocation;
		screenUIManager.vLocation = vLocation;
		editorUIManager.UpdateEditorUIManager(deltaTime, touchInput);
		screenUIManager.UpdateScreenUIManager(deltaTime, touchInput);
	}

	public void DrawCharacterCreationMasterManager(SpriteBatch pointspritebatch)
	{
		screenUIManager.DrawScreenUIManager(pointspritebatch, spriteSheet, characterSheet, HUDSheet, HUDCommon, spriteFont, springFont);
		editorUIManager.DrawEditorUIManager(pointspritebatch, spriteSheet, characterSheet, HUDSheet, HUDCommon, spriteFont, springFont);
	}
}
