using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle;

internal class BoatUnboardingManager
{
	private Boat boatRef;

	private List<CharacterRunThenJumpController> runAndJumpControllers;

	private List<Vector2> seatPositions;

	private bool doUnboarding;

	private int jumpCount;

	public BoatUnboardingManager(List<Character> vikings, Boat arrivalBoat)
	{
		boatRef = arrivalBoat;
		doUnboarding = false;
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
			runAndJumpControllers.Add(new CharacterRunThenJumpController(vikings[j], vikings[j].texturePointer));
		}
		LockVikingsToBoat();
		jumpCount = runAndJumpControllers.Count;
	}

	public void StartUnboarding(float endPtXMin, float endPtXMax)
	{
		doUnboarding = true;
		Vector2 boatPositionWithOscillatorOffset = boatRef.GetBoatPositionWithOscillatorOffset();
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			Vector2 vector = boatPositionWithOscillatorOffset + seatPositions[i];
			float num = BeachBattleManager.ArmyLandingPoint.X - vector.X;
			runAndJumpControllers[i].SetRunSpeed(GetViking.GetRunSpeedForVikingsMovingOnToBoat());
			runAndJumpControllers[i].SetHorizontalSpeedWhileJumping(Math.Max(num, 400f));
			runAndJumpControllers[i].DoJumpThenRun(BeachBattleManager.ArmyLandingPoint, new Vector2(endPtXMin + (float)Game1.Rnd.NextDouble() * (endPtXMax - endPtXMin), 0f), 100f, num * 0.5f, 100f, Game1.Rnd, OnRunAndJumpEnd);
		}
	}

	public bool UpdateBoatUnboardingManager(float DeltaTime)
	{
		if (!doUnboarding)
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

	private void OnRunAndJumpEnd()
	{
		jumpCount--;
	}
}
