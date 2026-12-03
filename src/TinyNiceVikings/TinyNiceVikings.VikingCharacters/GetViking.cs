using Microsoft.Xna.Framework;
using PixelCharacter;
using SEngine;

namespace TinyNiceVikings.VikingCharacters;

internal class GetViking
{
	internal static Character GetRandomViking(float scale, bool useWorldOffsetDraw)
	{
		Character character;
		if (!GameFlags.IsCNY && !GameFlags.IsCNYTwo)
		{
			character = ((!GameFlags.IsSongkran) ? CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.costumeData, AssetContainer.skeletonData, "root", scale, useWorldOffsetDraw) : CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.SongkranCostumeData, AssetContainer.SongkranskeletonData, "root", scale, useWorldOffsetDraw));
		}
		else
		{
			character = CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.costumeData, AssetContainer.skeletonData, "root", scale, useWorldOffsetDraw);
			float walkSpeed = character.WalkSpeed;
			if (GameFlags.IsCNY)
			{
				switch (Game1.Rnd.Next(0, 6))
				{
				case 0:
					character = new Character(new Rectangle(881, 37, 17, 16), Game1.Rnd, scale, 15f, MathStuff.getRandomFloat(0.8f, 1.2f, Game1.Rnd), useWorldOffsetDraw, 8);
					character.WalkSpeed = walkSpeed * 0.7f;
					break;
				case 1:
					character = new Character(new Rectangle(728, 0, 19, 17), Game1.Rnd, scale, 45f, MathStuff.getRandomFloat(0.7f, 0.9f, Game1.Rnd), useWorldOffsetDraw);
					character.WalkSpeed = walkSpeed * 10f;
					break;
				}
			}
			else if (GameFlags.IsCNYTwo)
			{
				switch (Game1.Rnd.Next(0, 6))
				{
				case 0:
					character = new Character(new Rectangle(0, 348, 24, 18), Game1.Rnd, scale, 15f, MathStuff.getRandomFloat(0.8f, 1.2f, Game1.Rnd), useWorldOffsetDraw);
					character.WalkSpeed = walkSpeed * 0.7f;
					break;
				case 1:
					character = new Character(new Rectangle(0, 328, 27, 19), Game1.Rnd, scale, 45f, MathStuff.getRandomFloat(0.7f, 0.9f, Game1.Rnd), useWorldOffsetDraw);
					character.WalkSpeed = walkSpeed * 100f;
					break;
				}
			}
			character.SetTextureToUse(AssetContainer.PeopleSheet);
		}
		character.WalkSpeed *= 4f;
		return character;
	}

	internal static Character GetFullyRandomisedVillager(float _Scale, bool _UseWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_VillagerCostumeData, AssetContainer.skeletonData, "root", _Scale, _UseWorldOffsetDraw);
	}

	internal static Character GetFullyRandomisedGhost(float _Scale, bool _UseWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_GhostCostumeData, AssetContainer.skeletonData, "root", _Scale, _UseWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSimpleVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepForestDweller(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_ForestDwellerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepCastleKnight01(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CastleKnight1CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepValkyrieTribe(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_ValkyrieTribeCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepDesertDweller(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_DesertDwellerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepDesertCastleGuard(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_DesertCastleGuardCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepTreeMonster(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepTreeMonsterCostumeData, AssetContainer.skeletonCreepMonsterData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepDarkTreeMonster(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepDarkTreeMonsterCostumeData, AssetContainer.skeletonCreepMonsterData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepHayTreeMonster(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepHayTreeMonsterCostumeData, AssetContainer.skeletonCreepMonsterData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepRockMonster(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepRockMonsterCostumeData, AssetContainer.skeletonCreepMonsterData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepFlowerVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepFlowerVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepBasicTrojan(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepBasicTrojanCostumeData, AssetContainer.skeletonCreepTrojanData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepFireTrojan(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepFireTrojanCostumeData, AssetContainer.skeletonCreepTrojanData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepNeolithicVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_NeolithicVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSimpleVillager2(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepVillager2CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepGoldenCastleKnight(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_GoldenCastleKnightCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepCastleKnight02(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CastleKnight2CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepBlueCastleKnight(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_BlueCastleKnightCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepRedCastleKnight(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_RedCastleKnightCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSkyVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_SkyVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepAnthillVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_AnthillVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepShrineVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_ShrineVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepCastleKnight03(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CastleKnight3CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSimpleVillager3(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepVillager3CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepForestDweller2(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_ForestDweller2CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepEskimoVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_EskimoVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepBlackHornVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_BlackHornVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepNeolithicVillager2(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_NeolithicVillager2CostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepTeepeeVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_TeepeeVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSilverGoldCastleKnight(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_SilverGoldCastleKnightCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static Character GetRandomCreepSnowVillager(float scale, bool useWorldOffsetDraw)
	{
		return CharacterGenerator.GetFullRandomCharacter(Game1.Rnd, AssetContainer.m_CreepSnowVillagerCostumeData, AssetContainer.skeletonCreepVillagerData, "root", scale, useWorldOffsetDraw);
	}

	internal static float GetRunSpeedForVikingsMovingOnToBoat()
	{
		return Game1.Rnd.Next(700, 850);
	}

	internal static float GetRunSpeedForLandBattleArmy()
	{
		return Game1.Rnd.Next(450, 700);
	}

	internal static float GetWalkSpeedForVikingsInTown()
	{
		return Game1.Rnd.Next(50, 100);
	}
}
