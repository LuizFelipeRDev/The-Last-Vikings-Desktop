using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.BeachBattle.Barricade;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle;

internal class BeachBattleArmyManager
{
	internal delegate void OnVikingsReachedVillage();

	private Boat boat;

	public List<CharacterRunThenJumpController> runAndJumpControllers;

	private List<Vector2> boatPositions;

	private List<Vector2> boatOffsets;

	private int numberOfVikingsWhoReachedTheEnd;

	private int numberOfVikingsToMake;

	private bool calculateOffset;

	private int numberOfControllersToMake;

	private BeachArmyState state;

	private OnVikingsReachedVillage _onVikingsReachedVillageCallback;

	public bool allVikingsHaveReachedTheShip;

	private bool allVikingsHaveReachedEndOfVillage;

	private bool BarricadeHasBeenDestroyed;

	public BeachBattleArmyManager(Player player, Boat arrivalBoat, bool _BarricadeHasBeenDestroyed)
	{
		BarricadeHasBeenDestroyed = _BarricadeHasBeenDestroyed;
		boat = arrivalBoat;
		runAndJumpControllers = new List<CharacterRunThenJumpController>();
		numberOfVikingsToMake = RaidCharacterManager.LivingGuys_IndexFromArray.Count;
		state = BeachArmyState.WAITING_TO_PILLAGE;
		allVikingsHaveReachedTheShip = false;
		allVikingsHaveReachedEndOfVillage = false;
		boatPositions = GameBoatUtil.GetSeatPositionsInWorldSpace(boat);
		boatOffsets = new List<Vector2>();
		for (int i = 0; i < boatPositions.Count; i++)
		{
			boatOffsets.Add(boatPositions[i] - boat.GetBoatPositionWithOscillatorOffset());
		}
		numberOfControllersToMake = Math.Min(boatPositions.Count, numberOfVikingsToMake);
		if (boatPositions.Count() > 0 && numberOfVikingsToMake > 0)
		{
			for (int j = 0; j < numberOfControllersToMake; j++)
			{
				Character character = RaidCharacterManager.RaidCharacters[RaidCharacterManager.LivingGuys_IndexFromArray[j]];
				character.vLocation = (character.TargetLocation = boatPositions[j]);
				character.WillWorldOffsetDraw = true;
				runAndJumpControllers.Add(new CharacterRunThenJumpController(character, character.texturePointer));
			}
			numberOfControllersToMake = RaidCharacterManager.LivingGuys_IndexFromArray.Count;
		}
		else
		{
			numberOfControllersToMake = 1;
			Character character2 = RaidCharacterManager.RaidCharacters[0];
			character2.vLocation = (character2.TargetLocation = boatPositions[0]);
			character2.WillWorldOffsetDraw = true;
			runAndJumpControllers.Add(new CharacterRunThenJumpController(character2, character2.texturePointer));
		}
		calculateOffset = true;
	}

	private void StartPillageState()
	{
		if (boatPositions.Count() <= 0 || numberOfControllersToMake <= 0)
		{
			return;
		}
		for (int i = 0; i < numberOfControllersToMake; i++)
		{
			float num = BeachBattleManager.ArmyLandingPoint.X - boatPositions[i].X;
			float runSpeedForVikingsMovingOnToBoat = GetViking.GetRunSpeedForVikingsMovingOnToBoat();
			runAndJumpControllers[i].SetRunSpeed(runSpeedForVikingsMovingOnToBoat);
			runAndJumpControllers[i].SetHorizontalSpeedWhileJumping(runSpeedForVikingsMovingOnToBoat);
			float x = BeachBattleManager.ShoreEndPoint;
			if (BarricadeRenderManager.BarricadeIsActive)
			{
				x = Game1.Rnd.Next((int)BarricadeObject.Xpos - 300, (int)BarricadeObject.Xpos - 150);
			}
			runAndJumpControllers[i].DoJumpThenRun(BeachBattleManager.ArmyLandingPoint, new Vector2(x, boatPositions[i].Y), 100f, num * 0.5f, 20f, Game1.Rnd, OnReachedEndCallback);
		}
	}

	public void AttachVikingReachEndCallback(OnVikingsReachedVillage onReachedEndCallback)
	{
		_onVikingsReachedVillageCallback = onReachedEndCallback;
	}

	public void ReturnToShip()
	{
		numberOfVikingsWhoReachedTheEnd = 0;
		state = BeachArmyState.RETURNING_TO_SHIP;
		boatPositions = GameBoatUtil.GetSeatPositionsInWorldSpace(boat);
		for (int i = 0; i < numberOfControllersToMake; i++)
		{
			float num = BeachBattleManager.ArmyLandingPoint.X - boatPositions[i].X;
			runAndJumpControllers[i].SetRunSpeed(GetViking.GetRunSpeedForVikingsMovingOnToBoat());
			runAndJumpControllers[i].SetHorizontalSpeedWhileJumping(GetViking.GetRunSpeedForVikingsMovingOnToBoat());
			runAndJumpControllers[i].DoRunThenJump(boatPositions[i], BeachBattleManager.ArmyLandingPoint + new Vector2(50f, 0f), 100f, Game1.Rnd.Next((int)(num * 0.3f), (int)(num * 0.7f)), 100f, Game1.Rnd, OnReturnedToShipCallback);
		}
	}

	private void OnReturnedToShipCallback()
	{
		numberOfVikingsWhoReachedTheEnd++;
		if (numberOfVikingsWhoReachedTheEnd >= runAndJumpControllers.Count)
		{
			Console.WriteLine(runAndJumpControllers.Count);
			state = BeachArmyState.SAILING_OFF;
			allVikingsHaveReachedTheShip = true;
			boatOffsets = new List<Vector2>();
			for (int i = 0; i < boatPositions.Count; i++)
			{
				boatOffsets.Add(boatPositions[i] - boat.GetBoatPositionWithOscillatorOffset());
			}
		}
	}

	private void OnReachedEndCallback()
	{
		numberOfVikingsWhoReachedTheEnd++;
		Console.WriteLine("Someone reached the end");
		if (numberOfVikingsWhoReachedTheEnd >= runAndJumpControllers.Count)
		{
			allVikingsHaveReachedEndOfVillage = true;
		}
	}

	public void UpdateArmyManager(float deltaTime, bool hasBoatArrived, out bool haveVikingsReachedEndOfVillage, out bool StartedPillage, bool BlockSwitchToJumpOutOfBoat = false)
	{
		StartedPillage = false;
		if (state == BeachArmyState.WAITING_TO_PILLAGE && hasBoatArrived && !BlockSwitchToJumpOutOfBoat)
		{
			state = BeachArmyState.PILLAGING;
			StartPillageState();
			StartedPillage = true;
		}
		allVikingsHaveReachedEndOfVillage = true;
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			runAndJumpControllers[i].UpdateRunAndJumpController(deltaTime);
			if (runAndJumpControllers[i]._charcter_ref.vLocation.X != runAndJumpControllers[i]._charcter_ref.TargetLocation.X)
			{
				allVikingsHaveReachedEndOfVillage = false;
			}
		}
		haveVikingsReachedEndOfVillage = false;
		if (allVikingsHaveReachedEndOfVillage)
		{
			haveVikingsReachedEndOfVillage = allVikingsHaveReachedEndOfVillage;
		}
	}

	public void DrawArmyManager(SpriteBatch pointspritebatch, Vector2 boatPosition)
	{
		if (state == BeachArmyState.WAITING_TO_PILLAGE || state == BeachArmyState.SAILING_OFF)
		{
			for (int i = 0; i < runAndJumpControllers.Count; i++)
			{
				CharacterRunThenJumpController characterRunThenJumpController = runAndJumpControllers[i];
				Vector2 characterLocation = (runAndJumpControllers[i].characterTargetLocation = boatPosition + boatOffsets[i]);
				characterRunThenJumpController.characterLocation = characterLocation;
				runAndJumpControllers[i].DrawRunAndJumpController(pointspritebatch);
			}
		}
		else
		{
			for (int j = 0; j < runAndJumpControllers.Count; j++)
			{
				runAndJumpControllers[j].DrawRunAndJumpController(pointspritebatch);
			}
		}
	}
}
