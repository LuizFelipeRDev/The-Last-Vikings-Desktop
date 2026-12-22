using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;

namespace TinyNiceVikings.TownMenu.Army;

internal class TownArmyManager
{
	public List<TownAIController> aicontrollers;

	public bool CanJumpIntoBoat;

	public bool HeroOnBoard;

	public bool DontCullEric;

	public HeroManager m_heroManager;

	public TownArmyManager(Player player)
	{
		DontCullEric = false;
		aicontrollers = new List<TownAIController>();
		int num = Math.Min(80, player.playerarmy.getCurrentTotalUnitsInBaseCamp());
		for (int i = 0; i < num; i++)
		{
			AddViking();
		}
		CanJumpIntoBoat = true;
		HeroOnBoard = false;
	}

	public void UpdateTownArmyManager(float DeltaTime, Player player)
	{
		foreach (TownAIController aicontroller in aicontrollers)
		{
			aicontroller.UpdateTownAIController(DeltaTime);
		}
		if (!PlayerArmy.ResynchTownArmySize)
		{
			return;
		}
		if (player.playerarmy.getCurrentTotalUnitsInBaseCamp() != aicontrollers.Count)
		{
			if (aicontrollers.Count > player.playerarmy.getCurrentTotalUnitsInBaseCamp())
			{
				int num = aicontrollers.Count - player.playerarmy.getCurrentTotalUnitsInBaseCamp();
				for (int num2 = aicontrollers.Count - 1; num2 > -1; num2--)
				{
					if (num > 0)
					{
						num--;
						aicontrollers.RemoveAt(num2);
					}
				}
			}
			else
			{
				int num3 = player.playerarmy.getCurrentTotalUnitsInBaseCamp() - aicontrollers.Count;
				for (int i = 0; i < num3; i++)
				{
					if (aicontrollers.Count < 100)
					{
						AddViking();
					}
				}
			}
		}
		PlayerArmy.ResynchTownArmySize = false;
	}

	public void Reset()
	{
		for (int i = 0; i < aicontrollers.Count; i++)
		{
			aicontrollers[i]._characterRef.vLocation.Y = 0f;
			aicontrollers[i]._characterRef.TargetLocation.Y = 0f;
		}
	}

	public void ResetCrewToTown()
	{
		for (int i = 0; i < aicontrollers.Count; i++)
		{
			aicontrollers[i].ResetToTown(Game1.Rnd);
		}
	}

	public void UpdateHeroManagerForArmy(HeroManager heroManager)
	{
		m_heroManager = heroManager;
	}

	public void StartLevel_PeopleJumpInToBoats(Player player, Boat boat)
	{
		if (CanJumpIntoBoat)
		{
			CanJumpIntoBoat = false;
			PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
			int numberOfUnitsInBoat = Math.Min(mostRecentlySelectedBoatData.SeatsBuilt, player.playerarmy.getCurrentTotalUnitsInBaseCamp());
			List<Vector2> seatPositions = boat.GetSeatPositions();
			GatherVikings(player, boat);
			player.playerarmy.GoToWar(numberOfUnitsInBoat, player, seatPositions);
		}
	}

	private void GatherVikings(Player player, Boat boat)
	{
		Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
		HeroOnBoard = true;
		int num = boat.boatseats.Length;
		List<Vector2> seatPositionsInWorldSpace = GameBoatUtil.GetSeatPositionsInWorldSpace(boat);
		int num2 = Game1.Rnd.Next(0, seatPositionsInWorldSpace.Count);
		Vector2 heroLocation = m_heroManager.herocharacter.vLocation;
		if (player.herostatusinfo.PrimarySelectedHeroID == 0)
		{
			if (aicontrollers.Count > 0)
			{
				TownAIController townAIController = aicontrollers[0];
				Rectangle heroPortraitRectangle = HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1);
				aicontrollers[0] = ReplaceWithExistingViking(new Character(heroPortraitRectangle, Game1.Rnd, SceneData.PixelScale), DrawWithThisTexture);
				AddExistingViking(townAIController._characterRef, DrawWithThisTexture);
			}
			else
			{
				Rectangle heroPortraitRectangle2 = HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1);
				AddExistingViking(new Character(heroPortraitRectangle2, Game1.Rnd, SceneData.PixelScale), DrawWithThisTexture);
			}
			aicontrollers[0]._characterRef.vLocation = heroLocation;
			DontCullEric = true;
			num2 = 0;
			aicontrollers[0].texturetodrawherowith = DrawWithThisTexture;
		}
		else if (aicontrollers.Count == 0)
		{
			Rectangle heroPortraitRectangle3 = HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1);
			Character character = new Character(heroPortraitRectangle3, Game1.Rnd, SceneData.PixelScale);
			character.texturePointer = DrawWithThisTexture;
			AddExistingViking(character, DrawWithThisTexture);
			aicontrollers[0]._characterRef.vLocation = heroLocation;
			num2 = 0;
		}
		else
		{
			TownAIController townAIController2 = aicontrollers[0];
			Rectangle heroPortraitRectangle4 = HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1);
			Character character2 = new Character(heroPortraitRectangle4, Game1.Rnd, SceneData.PixelScale);
			character2.texturePointer = DrawWithThisTexture;
			aicontrollers[0] = ReplaceWithExistingViking(character2, DrawWithThisTexture);
			aicontrollers[0].texturetodrawherowith = DrawWithThisTexture;
			AddExistingViking(townAIController2._characterRef, DrawWithThisTexture);
			aicontrollers[0]._characterRef.vLocation = heroLocation;
			num2 = 0;
		}
		m_heroManager.HeroBoardedBoat(IsOnBoard: true);
		int count = aicontrollers.Count;
		if (num > 0 && count > 0)
		{
			int num3 = Math.Min(num, count);
			RaidCharacterManager.RaidCharacters.Clear();
			for (int i = 0; i < num3; i++)
			{
				RaidCharacterManager.RaidCharacters.Add(aicontrollers[i]._characterRef);
				aicontrollers[i].GatherVikingToJustOffscreenToTheLeft();
				aicontrollers[i].FlipToJumpingInToBoat(seatPositionsInWorldSpace[num2], boat.GetBoatPositionWithOscillatorOffset());
				seatPositionsInWorldSpace.RemoveAt(num2);
			}
		}
	}

	public void AddViking()
	{
		Character randomViking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true);
		randomViking.WillWorldOffsetDraw = true;
		aicontrollers.Add(new TownAIController(randomViking, AssetContainer.PeopleSheet));
	}

	public void AddExistingViking(Character p, Texture2D DrawWithThisTexture)
	{
		if (DrawWithThisTexture == null)
		{
			DrawWithThisTexture = AssetContainer.PeopleSheet;
		}
		p.WillWorldOffsetDraw = true;
		Vector2 vLocation = p.vLocation;
		aicontrollers.Add(new TownAIController(p, DrawWithThisTexture));
		aicontrollers[aicontrollers.Count - 1]._characterRef.vLocation = vLocation;
	}

	public TownAIController ReplaceWithExistingViking(Character p, Texture2D DrawWithThisTexture)
	{
		if (DrawWithThisTexture == null)
		{
			DrawWithThisTexture = AssetContainer.PeopleSheet;
		}
		p.WillWorldOffsetDraw = true;
		Vector2 vLocation = p.vLocation;
		return new TownAIController(p, DrawWithThisTexture);
	}

	public void DrawTownArmyManager(SpriteBatch pointspritebatch, Vector2 boatPositionInWorldSpace)
	{
		for (int i = 0; i < aicontrollers.Count; i++)
		{
			aicontrollers[i].DrawTownAIController(pointspritebatch, boatPositionInWorldSpace);
		}
	}
}
