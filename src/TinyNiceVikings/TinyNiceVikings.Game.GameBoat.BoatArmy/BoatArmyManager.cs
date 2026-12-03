using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class BoatArmyManager
{
	private float worldScale;

	private List<Vector2> seatPositions;

	private List<RowerCharacter> characters;

	private List<int> liveVikingsIndices;

	public int TotalGuysOnBoat_AtLevelStart;

	private SubSeatGroupManager subseatgroupmanager;

	public BoatArmyManager(List<Vector2> SeatPositions, Vector2 boatPosition, Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		worldScale = SceneData.PixelScale;
		seatPositions = SeatPositions;
		for (int i = 0; i < seatPositions.Count; i++)
		{
			Vector2 rowerOffset = RowerOffset.GetRowerOffset(mostRecentlySelectedBoatData.ThisBoatType);
			rowerOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			seatPositions[i] += rowerOffset;
		}
		GenerateCharacters(ref boatPosition, player);
	}

	public List<Vector2> GetSeatPositionsOfLivingVikings()
	{
		List<Vector2> list = new List<Vector2>();
		foreach (int liveVikingsIndex in liveVikingsIndices)
		{
			list.Add(seatPositions[liveVikingsIndex]);
		}
		return list;
	}

	public int GetNumberOfRemainingVikings()
	{
		return liveVikingsIndices.Count;
	}

	public int ThrowRowerOutOfBoat(int index, ref bool SpawnSaviour, bool WillUseSaviourPet = false)
	{
		if (index >= characters.Count)
		{
			index = 0;
		}
		if (index == -1)
		{
			index = Game1.Rnd.Next(characters.Count);
		}
		if (liveVikingsIndices.Count == 0)
		{
			return 0;
		}
		if (liveVikingsIndices.Count == 1 && WillUseSaviourPet && RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
		{
			SpawnSaviour = true;
		}
		else
		{
			characters[index].FallOffBoat();
			for (int i = 0; i < liveVikingsIndices.Count; i++)
			{
				if (liveVikingsIndices[i] == index)
				{
					if (TotalGuysOnBoat_AtLevelStart >= BoatArmyManagerStati.GuysOnBoat_BeforeCameraAutoPanKicksIn)
					{
						subseatgroupmanager.KillViking(liveVikingsIndices[i]);
					}
					liveVikingsIndices.RemoveAt(i);
				}
			}
			SoundEffectsManager.ThrowRowerFromBoat();
		}
		if (HeroActiveSpecialsData.PercentageChanceGet10AmmoEveryTimeYouTakeDamage > 0 && Game1.Rnd.Next(0, 100) <= HeroActiveSpecialsData.PercentageChanceGet10AmmoEveryTimeYouTakeDamage)
		{
			AttackButtonManager.AddAmmoFromTakingDamage = 10;
		}
		RaidCharacterManager.ArmyUnitsAlive = liveVikingsIndices.Count;
		return liveVikingsIndices.Count;
	}

	public Vector2 GetRandomOccupiedSeatLocation(ref int ArrayIndexForTarget, out Vector2 PositionOfRownerInWorldSpace)
	{
		PositionOfRownerInWorldSpace = Vector2.Zero;
		if (liveVikingsIndices.Count == 0)
		{
			return seatPositions[0];
		}
		int index = 0;
		if (TotalGuysOnBoat_AtLevelStart >= BoatArmyManagerStati.GuysOnBoat_BeforeCameraAutoPanKicksIn)
		{
			int randomGuyIndex = subseatgroupmanager.GetRandomGuyIndex(liveVikingsIndices);
			ArrayIndexForTarget = randomGuyIndex;
			return seatPositions[ArrayIndexForTarget];
		}
		if (liveVikingsIndices.Count > 1)
		{
			index = Game1.Rnd.Next(1, liveVikingsIndices.Count);
		}
		ArrayIndexForTarget = liveVikingsIndices[index];
		return seatPositions[liveVikingsIndices[index]];
	}

	public Vector2 GetOccupiedSeatLocation(int _SeatIndex)
	{
		if (_SeatIndex < seatPositions.Count && _SeatIndex >= 0)
		{
			return seatPositions[_SeatIndex];
		}
		return seatPositions[0];
	}

	public void DoAction(TargetZone targetzone, BarGameplayProgressRecord preogressrecord, bool StartBoostNow, bool newButtonTouch)
	{
		if (targetzone != TargetZone.None)
		{
			foreach (RowerCharacter character in characters)
			{
				character.DoRow(4.5f, force: false);
			}
			return;
		}
		if (!newButtonTouch)
		{
			return;
		}
		foreach (RowerCharacter character2 in characters)
		{
			character2.DoRow();
		}
	}

	public void UpdateBoatArmyManager(float DeltaTime)
	{
		if (TotalGuysOnBoat_AtLevelStart >= BoatArmyManagerStati.GuysOnBoat_BeforeCameraAutoPanKicksIn)
		{
			subseatgroupmanager.UpdateSubSeatGroupManager_StaticContainer(DeltaTime);
		}
		for (int i = 0; i < characters.Count; i++)
		{
			characters[i].UpdateRowerCharacter(DeltaTime);
		}
	}

	public void PredrawBoatArmyManager(SpriteBatch pointspritebatch, Vector2 BoatFrontPositionInWorldSpace)
	{
		for (int i = 0; i < characters.Count; i++)
		{
			RowerCharacter rowerCharacter = characters[i];
			if (!rowerCharacter.HasFallen)
			{
				rowerCharacter.vLocation = BoatFrontPositionInWorldSpace + seatPositions[i];
			}
			rowerCharacter.DrawCharacter(pointspritebatch);
		}
	}

	public void DrawBoatArmyManager(SpriteBatch pointspritebatch, Vector2 BoatFrontPositionInWorldSpace)
	{
		for (int i = 0; i < characters.Count; i++)
		{
			RowerCharacter rowerCharacter = characters[i];
			rowerCharacter.vLocation = BoatFrontPositionInWorldSpace + seatPositions[i];
			rowerCharacter.DrawOar(pointspritebatch);
		}
	}

	private void GenerateCharacters(ref Vector2 boatPosition, Player player)
	{
		RaidCharacterManager.ArmyUnitsAlive = RaidCharacterManager.RaidCharacters.Count;
		RaidCharacterManager.ArmyUnitsAtStartOfBattle = RaidCharacterManager.RaidCharacters.Count;
		characters = new List<RowerCharacter>();
		liveVikingsIndices = new List<int>();
		int num = Math.Min(RaidCharacterManager.ArmyUnitsAlive, seatPositions.Count);
		for (int i = 0; i < num; i++)
		{
			characters.Add(new RowerCharacter(worldScale, i, boatPosition.Y, player));
			liveVikingsIndices.Add(i);
		}
		TotalGuysOnBoat_AtLevelStart = characters.Count;
		if (TotalGuysOnBoat_AtLevelStart >= BoatArmyManagerStati.GuysOnBoat_BeforeCameraAutoPanKicksIn)
		{
			subseatgroupmanager = new SubSeatGroupManager(TotalGuysOnBoat_AtLevelStart);
		}
		RaidCharacterManager.LivingGuys_IndexFromArray = liveVikingsIndices;
	}
}
