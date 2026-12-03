using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleCombat.WorldScroll;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.igc;
using TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class EnemyArmyManager
{
	public CharacterMobMovementController mobcontroller;

	internal static string CurrentEnemyDisplayName = "BARBARIANS";

	internal static HeroSkillPrimaryType PrimaryStrengthForTheCurrentEnemySquad_UsedInBattleCalculator;

	public List<Vector2Int> WeaponsHeldByThisSquad;

	public Army EnemySquadArmy;

	private Character bossguy;

	public List<LandBattleEnemy> landbattleenemyExtras;

	internal static HeroSkillPrimaryType GetSquadToPrimaryPower(LandBattleEnemySquadSet squadset)
	{
		Army army = new Army();
		army.PVP_PrimaryUnit = new GenericAttackUnit();
		for (int i = 0; i < squadset.UnitsForThisSquad.Count; i++)
		{
			for (int j = 0; j < squadset.UnitsForThisSquad[i].NumberOfUnitsOfThisTypeInSquad; j++)
			{
				army.LANDBATTLE_TotalUnits_IncludingHeroes++;
			}
			army.PrimaryUnit.Combine(LandBattleUnitStrength.GetLandBattleUnitSTrength(squadset.UnitsForThisSquad[i].unittype, squadset.UnitsForThisSquad[i].NumberOfUnitsOfThisTypeInSquad));
		}
		return army.GettPrimaryStrength_FromPrimaryUnit();
	}

	public void MakeNewEnemy(Player player)
	{
		WeaponsHeldByThisSquad = new List<Vector2Int>();
		EnemySquadArmy = new Army();
		EnemySquadArmy.PVP_PrimaryUnit = new GenericAttackUnit();
		LandBattleUnitWave wave = LandBattleWaveData.GetWave(LandBattleLocationManager.LandBattleLocation, LandBattleLocationManager.CurrentStageInLandBattle, WaveWrapManager.CurrentWave);
		List<Character> list = new List<Character>();
		landbattleenemyExtras = new List<LandBattleEnemy>();
		LandBattleLocationManager.TotalSquadsInThisStage = wave.Squads.Count;
		LandBattleLocationManager.TotalSquadsInThisStage = wave.Squads.Count;
		for (int i = 0; i < wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad.Count; i++)
		{
			CurrentEnemyDisplayName = LandBattleEnemySquadSet.GetSquadNameToString(wave.Squads[LandBattleLocationManager.CurrentSquadIndex].squadname);
			for (int j = 0; j < wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].NumberOfUnitsOfThisTypeInSquad; j++)
			{
				Character landBattleEnemy = LandBattleEnemyUnitGFX.GetLandBattleEnemy(wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].unittype);
				list.Add(landBattleEnemy);
				LandBattleEnemy item = new LandBattleEnemy(wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].unittype, landBattleEnemy);
				landbattleenemyExtras.Add(item);
				if (wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].IsBossWillTalk && wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].NumberOfUnitsOfThisTypeInSquad == j + 1)
				{
					IGCManager.SetIGC(landBattleEnemy, wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].unittype, player);
					bossguy = landBattleEnemy;
				}
				EnemySquadArmy.LANDBATTLE_TotalUnits_IncludingHeroes++;
				WeaponsHeldByThisSquad.Add(new Vector2Int((int)LandBattleEnemyUnitData.GetThisEnemiesWeapon(wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].unittype), 0));
			}
			EnemySquadArmy.PVP_PrimaryUnit.Combine(LandBattleUnitStrength.GetLandBattleUnitSTrength(wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].unittype, wave.Squads[LandBattleLocationManager.CurrentSquadIndex].UnitsForThisSquad[i].NumberOfUnitsOfThisTypeInSquad));
		}
		PrimaryStrengthForTheCurrentEnemySquad_UsedInBattleCalculator = EnemySquadArmy.GettPrimaryStrength_FromPrimaryPVPUnit();
		if (LandBattleLocationManager.CurrentSquadIndex == wave.Squads.Count - 1 && LandBattleLocationManager.CurrentStageInLandBattle + 1 == LandBattleLocationManager.TotalSubLevelsInThisStage)
		{
			LandBattleLocationManager.IsFinalSquadInFanalSubLevel = true;
		}
		for (int k = 0; k < list.Count; k++)
		{
			list[k].bActive = true;
			float num = Game1.Rnd.Next(900, 1100);
			num *= 0.001f;
			list[k].WalkSpeed = WorldCameraController.ScrollSpeed * num;
			list[k].WillWorldOffsetDraw = true;
		}
		mobcontroller = new CharacterMobMovementController(list);
		float num2 = Sengine.WorldOriginandScale.X + WorldCameraController.RunSpace + 512f;
		mobcontroller.SetMobPositionTarget(new Vector2(num2 + 256f, 0f), 200f, Instant: true);
		int num3 = 200;
		if (list.Count >= 4)
		{
			num3 = ((list.Count >= 10) ? 450 : 350);
		}
		mobcontroller.SetMobPositionTarget(new Vector2(num2, 0f), num3);
		if (IGCManager.IGC_IsActive)
		{
			bossguy.TargetLocation.X = num2 - (float)num3 * 0.5f;
		}
		LandBattleLocationManager.SquadJustSpawned_IncrementReadyForNextOne();
	}

	public void WalkOn()
	{
	}

	public void UpdateEnemyArmyManager(float DeltaTime, Player player)
	{
		if (IGCManager.IGC_IsActive)
		{
			IGCManager.UpdateIGC(DeltaTime, bossguy, player);
		}
		else if (mobcontroller != null)
		{
			mobcontroller.UpdateCharacterMobMovementController(DeltaTime, null);
			for (int i = 0; i < mobcontroller.MobGuys.Count; i++)
			{
				mobcontroller.MobGuys[i].UpdateColours(DeltaTime);
			}
		}
		if (landbattleenemyExtras == null)
		{
			return;
		}
		for (int j = 0; j < landbattleenemyExtras.Count; j++)
		{
			if (j < mobcontroller.MobGuys.Count)
			{
				landbattleenemyExtras[j].UpdateCharacter(DeltaTime, 3f, mobcontroller.MobGuys[j]);
			}
		}
	}

	public void DrawEnemyArmyManager(SpriteBatch pointspritebatch)
	{
		if (IGCManager.IGC_IsActive)
		{
			IGCManager.DrawIGC(pointspritebatch, bossguy);
		}
		else if (mobcontroller != null)
		{
			mobcontroller.DrawCharacterMobMovementController(pointspritebatch, landbattleenemyExtras, null);
		}
	}
}
