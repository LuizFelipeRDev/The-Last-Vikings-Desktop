using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle;

internal class BoatBoardingManager
{
	private Boat boatRef;

	private List<CharacterRunThenJumpController> runAndJumpControllers;

	private List<Vector2> seatPositions;

	private bool doBoarding;

	private int jumpCount;

	public BoatBoardingManager(List<Character> vikings, Boat arrivalBoat)
	{
		boatRef = arrivalBoat;
		doBoarding = false;
		runAndJumpControllers = new List<CharacterRunThenJumpController>();
		seatPositions = boatRef.GetSeatPositions();
		for (int i = 0; i < seatPositions.Count; i++)
		{
			Vector2 rowerOffset = RowerOffset.GetRowerOffset(boatRef.boatType);
			rowerOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			seatPositions[i] += rowerOffset;
		}
		int count = vikings.Count;
		for (int j = 0; j < count; j++)
		{
			vikings[j].vLocation = (vikings[j].TargetLocation = seatPositions[j]);
			if (vikings[j].texturePointer == null)
			{
				vikings[j].texturePointer = AssetContainer.PeopleSheet;
			}
			runAndJumpControllers.Add(new CharacterRunThenJumpController(vikings[j], vikings[j].texturePointer));
		}
		jumpCount = runAndJumpControllers.Count;
	}

	public void StartBoarding()
	{
		doBoarding = true;
		Vector2 boatPositionWithOscillatorOffset = boatRef.GetBoatPositionWithOscillatorOffset();
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			Vector2 targetLandingPoint = boatPositionWithOscillatorOffset + seatPositions[i];
			float num = BeachBattleManager.ArmyLandingPoint.X - targetLandingPoint.X;
			runAndJumpControllers[i].SetRunSpeed(GetViking.GetRunSpeedForVikingsMovingOnToBoat());
			runAndJumpControllers[i].SetHorizontalSpeedWhileJumping(Math.Max(300f, num));
			runAndJumpControllers[i].DoRunThenJump(targetLandingPoint, BeachBattleManager.ArmyLandingPoint + new Vector2(50f, 0f), 50f, num * 0.3f, 100f, Game1.Rnd, OnJumpAndRunEnd);
		}
	}

	public bool UpdateBoatBoardingManager(float DeltaTime)
	{
		if (!doBoarding || jumpCount == 0)
		{
			return false;
		}
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			runAndJumpControllers[i].UpdateRunAndJumpController(DeltaTime);
		}
		return jumpCount == 0;
	}

	public void LockVikingsToBoat()
	{
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			CharacterRunThenJumpController characterRunThenJumpController = runAndJumpControllers[i];
			Vector2 characterLocation = (runAndJumpControllers[i].characterTargetLocation = boatRef.GetBoatPositionWithOscillatorOffset() + seatPositions[i]);
			characterRunThenJumpController.characterLocation = characterLocation;
		}
	}

	public void DrawArmyManager(SpriteBatch pointspritebatch)
	{
		Vector2 boatPosition = boatRef.BoatPosition;
	}

	private void OnJumpAndRunEnd()
	{
		jumpCount--;
	}
}
