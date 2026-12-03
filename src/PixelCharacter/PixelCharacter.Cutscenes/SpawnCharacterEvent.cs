using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class SpawnCharacterEvent : BaseEvent
{
	private Vector2 targetLocation;

	public Character character;

	private bool interruptedByTouch;

	private bool characterUsesCharacterPieces;

	public SpawnCharacterEvent(Character spawnedCharacter, Vector2 vLocationToSpawn, Vector2 _targetLocation, float walkSpeedOverride, Random rnd, bool _canInterrupt, bool _useWorldOffsetDraw, float delayBeforeInterrupt = 0f)
	{
		character = spawnedCharacter;
		targetLocation = _targetLocation;
		character.vLocation = vLocationToSpawn;
		character.TargetLocation = vLocationToSpawn;
		character.WalkSpeed = walkSpeedOverride;
		character.WillWorldOffsetDraw = _useWorldOffsetDraw;
		eventData.canInterrupt = _canInterrupt;
		eventData.interruptDelay = delayBeforeInterrupt;
		if (spawnedCharacter.CharacterPieces != null)
		{
			characterUsesCharacterPieces = true;
		}
	}

	public override void PlayEvent()
	{
		base.PlayEvent();
		character.TargetLocation = targetLocation;
	}

	public override void EndEvent()
	{
		base.EndEvent();
		character.SetCharacterToStanding();
		character.vLocation = targetLocation;
		character.TargetLocation = targetLocation;
	}

	public override void UpdateEvent(float DeltaTime, TouchInput touchInput)
	{
		base.UpdateEvent(DeltaTime, touchInput);
		if (eventData.startEvent && !eventData.eventFinished)
		{
			if (eventData.eventInterrupted)
			{
				DeltaTime *= eventData.skipMultiplier * 20f;
			}
			if (touchInput.MultiTouchTapArray[0].X > 0f && eventData.canInterrupt && !eventData.eventInterrupted)
			{
				interruptedByTouch = true;
				InterruptEvent();
				touchInput.EmptyTouchInput();
			}
			character.UpdateCharacter(DeltaTime);
			if (character.vLocation == character.TargetLocation)
			{
				EndEvent();
			}
		}
	}

	public override void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset)
	{
		if (eventData.startEvent)
		{
			if (characterUsesCharacterPieces)
			{
				character.DrawCharacter(spriteBatch, characterPiecesSheet, offset);
			}
			else
			{
				character.DrawCharacter(spriteBatch, fullCharacterSheet, offset);
			}
		}
	}

	public override void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		if (eventData.startEvent)
		{
			if (characterUsesCharacterPieces)
			{
				character.DrawCharacter(spriteBatchList[spriteBatchToUse], textureList[textureToUse], offset);
			}
			else
			{
				character.DrawCharacter(spriteBatchList[spriteBatchToUse], textureList[textureToUse], offset);
			}
		}
	}
}
