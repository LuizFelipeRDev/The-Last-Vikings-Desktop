using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class ScreenUIManager
{
	private EditedCharacterUI editCharacterUI;

	private UIButtons editorButtons;

	public Vector2 vLocation;

	public ScreenUIManager(SpriteFont spriteFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
		: this(spriteFont, null, playerProfile, cosData, skelData, rnd)
	{
	}

	public ScreenUIManager(SpringFont springFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
		: this(null, springFont, playerProfile, cosData, skelData, rnd)
	{
	}

	private ScreenUIManager(SpriteFont spriteFont, SpringFont springFont, CharacterProfile playerProfile, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		if (spriteFont != null)
		{
			editCharacterUI = new EditedCharacterUI(spriteFont, playerProfile, cosData, skelData, rnd, springFont);
			editorButtons = new UIButtons(spriteFont, springFont);
		}
		else
		{
			editCharacterUI = new EditedCharacterUI(null, playerProfile, cosData, skelData, rnd, springFont);
			editorButtons = new UIButtons(spriteFont, springFont);
		}
	}

	public void UpdateScreenUIManager(float deltaTime, TouchInput touchInput)
	{
		editCharacterUI.vLocation = vLocation;
		editorButtons.vLocation = vLocation;
		editCharacterUI.UpdateEditCharacterUI(deltaTime, touchInput);
		editorButtons.UpdateEditorButtons(deltaTime, touchInput);
	}

	public void DrawScreenUIManager(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D characterSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont spriteFont, SpringFont springFont)
	{
		editCharacterUI.DrawEditCharacterUI(pointspritebatch, characterSheet);
		editorButtons.DrawEditorButtons(pointspritebatch, SpriteSheet, HUDCommon, spriteFont, springFont);
	}
}
