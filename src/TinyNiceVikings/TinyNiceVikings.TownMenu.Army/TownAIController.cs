using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.AI;
using SEngine;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TownMenu.Army;

internal class TownAIController
{
	private TOWN_AI_STATE aiState;

	public Character _characterRef;

	private Vector2 characterBoatOffset;

	private Vector2 characterSeatLocation;

	private bool calculateOffset;

	private AI_HorizontalWalkPause WalkPauseAI;

	private CharacterRunThenJumpController runAndJumpController;

	private readonly float townWalkSpeed;

	public Texture2D texturetodrawherowith;

	public TownAIController(Character character, Texture2D texture)
	{
		texturetodrawherowith = AssetContainer.PeopleSheet;
		calculateOffset = false;
		character.WalkSpeed = Game1.Rnd.Next(20, 45);
		if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
		{
			if (character.GetMaxFrames() == 4)
			{
				character.WalkSpeed = Game1.Rnd.Next(40, 65);
			}
			else if (character.GetMaxFrames() == 8)
			{
				character.WalkSpeed = Game1.Rnd.Next(5, 25);
			}
		}
		float xMin = SceneData.FarLeftOfTown;
		float xMax = SceneData.FarRighttOfTown;
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			xMin = SceneData.FarLeftOfCamp;
			xMax = SceneData.FarRighttOfCamp;
		}
		WalkPauseAI = new AI_HorizontalWalkPause(character, xMin, xMax, Game1.Rnd);
		townWalkSpeed = character.WalkSpeed;
		runAndJumpController = new CharacterRunThenJumpController(character, texturetodrawherowith);
		_characterRef = character;
		_characterRef.texturePointer = texture;
		aiState = TOWN_AI_STATE.WALKING;
	}

	public void ResetToTown(Random rnd)
	{
		if (aiState == TOWN_AI_STATE.WALKING)
		{
			return;
		}
		aiState = TOWN_AI_STATE.WALKING;
		calculateOffset = false;
		characterBoatOffset = Vector2.Zero;
		characterSeatLocation = Vector2.Zero;
		_characterRef.WalkSpeed = townWalkSpeed;
		WalkPauseAI.ResetToRandomTownPosition(rnd);
	}

	public void FlipToJumpingInToBoat(Vector2 seatLocation, Vector2 boatLocation)
	{
		aiState = TOWN_AI_STATE.RUNNING_AND_JUMPING_INTO_BOAT;
		characterSeatLocation = seatLocation;
		Character character = WalkPauseAI.GetCharacter();
		Vector2 jumpTakeOffPoint = new Vector2(ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier).X, character.vLocation.Y);
		float num = seatLocation.X - jumpTakeOffPoint.X;
		float runSpeedForVikingsMovingOnToBoat = GetViking.GetRunSpeedForVikingsMovingOnToBoat();
		runAndJumpController.SetRunSpeed(runSpeedForVikingsMovingOnToBoat);
		runAndJumpController.DoRunThenJump(seatLocation, jumpTakeOffPoint, 100f, 400f, 300f, Game1.Rnd, OnReachedJumpTarget);
	}

	private void OnReachedJumpTarget()
	{
		aiState = TOWN_AI_STATE.ATTACHED_TO_BOAT;
		calculateOffset = true;
	}

	public void GatherVikingToJustOffscreenToTheLeft()
	{
		Character character = WalkPauseAI.GetCharacter();
		if (character.vLocation.X < RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(0f, 0f)).X)
		{
			character.vLocation.X = (character.TargetLocation.X = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(-50f, character.vLocation.Y)).X);
		}
	}

	public void UpdateTownAIController(float DeltaTime)
	{
		if (aiState == TOWN_AI_STATE.WALKING)
		{
			WalkPauseAI.Update_AI_HorizontalWalkPause(Game1.Rnd, DeltaTime, enable: true);
		}
		else if (aiState == TOWN_AI_STATE.LANDED_ON_BOAT_AND_WALKING_TO_SEAT)
		{
			WalkPauseAI.Update_AI_HorizontalWalkPause(Game1.Rnd, DeltaTime, enable: true);
		}
		else if (aiState == TOWN_AI_STATE.RUNNING_AND_JUMPING_INTO_BOAT)
		{
			runAndJumpController.UpdateRunAndJumpController(DeltaTime);
		}
		if (aiState == TOWN_AI_STATE.LANDED_ON_BOAT_AND_WALKING_TO_SEAT && _characterRef.vLocation.X == _characterRef.TargetLocation.X)
		{
			aiState = TOWN_AI_STATE.ATTACHED_TO_BOAT;
		}
	}

	public void DrawTownAIController(SpriteBatch pointspritebatch, Vector2 boatPositionInWorldSpace)
	{
		if (calculateOffset)
		{
			characterBoatOffset = _characterRef.vLocation - boatPositionInWorldSpace;
			calculateOffset = false;
		}
		if (aiState == TOWN_AI_STATE.ATTACHED_TO_BOAT)
		{
			_characterRef.vLocation = (_characterRef.TargetLocation = boatPositionInWorldSpace + characterBoatOffset);
		}
		WalkPauseAI.Draw_AI_HorizontalWalkPause(pointspritebatch, texturetodrawherowith, Vector2.Zero);
	}
}
