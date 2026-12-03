using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.PVPRaid.Oponent;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class PVPBattleBoatArmyManager
{
	private const float CELEBRATION_DURATION = 2f;

	public PVPArmyState state;

	private PVPArmyState currentState;

	private int innerState = 0;

	private Vector2 PLAYER_GATHERPOSX;

	private Vector2 ENEMY_GATHERPOSX;

	private Boat boatRef;

	private BoatUnboardingManager unboardingManager;

	private BoatBoardingManager boardingManager;

	private AttackingGroupController playerAttackingGroupController;

	private AttackingGroupController enemyAttackingGroupController;

	private List<Character> vikings;

	private List<Character> enemies;

	private List<PVPBattleCharacterRenderGroup> vikingRenderGroup;

	private List<PVPBattleCharacterRenderGroup> enemyRenderGroup;

	private List<FallFromBoatController> fallingControllers;

	private float celebrationElapsed = 0f;

	private bool playerAttackDone = false;

	private bool enemyAttackDone = false;

	private bool IsDraw;

	private bool HACKYBool_ADDEDBYJAMESForNemesisBattle_CHINNYSHOULDFIXIT;

	internal static int TotalStandardVikingsUsedInPlaerArmy;

	public PVPBattleBoatArmyManager(Player player, Boat arrivalBoat)
	{
		HACKYBool_ADDEDBYJAMESForNemesisBattle_CHINNYSHOULDFIXIT = false;
		state = (currentState = PVPArmyState.WAITING_TO_JUMP_OUT_OF_BOAT_AND_ASSEMBLE);
		boatRef = arrivalBoat;
		fallingControllers = new List<FallFromBoatController>();
		vikingRenderGroup = new List<PVPBattleCharacterRenderGroup>();
		enemyRenderGroup = new List<PVPBattleCharacterRenderGroup>();
		ParticleSystemControllerManager.Singleton.Reset();
		WaterSplashManagerWorld.Singleton.Reset();
		vikings = new List<Character>();
		int count = boatRef.GetSeatPositions().Count;
		int num = 0;
		TotalStandardVikingsUsedInPlaerArmy = 0;
		for (int i = 0; i < count; i++)
		{
			if (i < player.herostatusinfo.HeroesForPVP.Count)
			{
				Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
				Character playerHero_OrViking = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.HeroesForPVP[i], ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetEvolutionLevel() == 1), Game1.Rnd, SceneData.PixelScale, 150f, 0.5f);
				AddVikingToPlayerArmy(playerHero_OrViking, DrawWithThisTexture);
			}
			else if (player.playerarmy.getCurrentTotalUnitsInBaseCamp() - num > 0)
			{
				num++;
				AddVikingToPlayerArmy(GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true), AssetContainer.PeopleSheet);
			}
		}
		TotalStandardVikingsUsedInPlaerArmy = num;
		unboardingManager = new BoatUnboardingManager(vikings, arrivalBoat);
		boardingManager = new BoatBoardingManager(vikings, arrivalBoat);
		PLAYER_GATHERPOSX = new Vector2(BeachBattleManager.ArmyLandingPoint.X + 10f, BeachBattleManager.ArmyLandingPoint.X + 350f);
		ENEMY_GATHERPOSX = new Vector2(BeachBattleManager.ArmyLandingPoint.X + 480f, BeachBattleManager.ArmyLandingPoint.X + 800f);
		enemies = new List<Character>();
		for (int j = 0; j < OponentManager.currentoponent.NumberOfSeatsInThisBoat; j++)
		{
			Texture2D DrawWithThisTexture2 = AssetContainer.PeopleSheet;
			Character character = ((j >= OponentManager.currentoponent.HerosAndLevels.Count) ? GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true) : new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)OponentManager.currentoponent.HerosAndLevels[j].X, ref DrawWithThisTexture2, OponentManager.currentoponent.HerosAndLevels[j].Z == 1), Game1.Rnd, SceneData.PixelScale, 150f, 0.5f)
			{
				WillWorldOffsetDraw = true
			});
			if (j < player.herostatusinfo.HeroesForPVP.Count + OponentManager.currentoponent.TotalNormalVikingsLeft)
			{
				character.vLocation = (character.TargetLocation = new Vector2(ENEMY_GATHERPOSX.X + (float)Game1.Rnd.NextDouble() * (ENEMY_GATHERPOSX.Y - ENEMY_GATHERPOSX.X), 0f));
				character.vLocation.X += 1f;
				character.UpdateCharacter(0.017f);
				character.bActive = true;
				enemies.Add(character);
				enemyRenderGroup.Add(new PVPBattleCharacterRenderGroup(character, DrawWithThisTexture2));
			}
		}
	}

	public void LaunchVikings()
	{
		for (int i = 0; i < vikingRenderGroup.Count; i++)
		{
			FallFromBoatController fallFromBoatController = new FallFromBoatController(vikingRenderGroup[i].characterRef, 60f);
			fallFromBoatController.START_TRAIL_COLOR = Color.OrangeRed;
			fallFromBoatController.FallOffBoat();
			fallingControllers.Add(fallFromBoatController);
			vikingRenderGroup[i].Disable();
			vikingRenderGroup[i].characterRef.SetAllColours(0.5f, 0.5f, 0.5f);
		}
		HACKYBool_ADDEDBYJAMESForNemesisBattle_CHINNYSHOULDFIXIT = true;
	}

	public void InitAttackParams(int remainingPlayerUnitsAlive, int remainingEnemyUnitsAlive, bool _IsDraw, Player player)
	{
		Logger.Print("!!!!!!!!" + remainingPlayerUnitsAlive + " " + remainingEnemyUnitsAlive);
		playerAttackingGroupController = new AttackingGroupController(vikings, enemies, remainingEnemyUnitsAlive);
		playerAttackingGroupController.PopulateWeaponList(player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes);
		enemyAttackingGroupController = new AttackingGroupController(enemies, vikings, remainingPlayerUnitsAlive);
		enemyAttackingGroupController.PopulateWeaponList(OponentManager.currentoponent.OpponentInventory.weaponsInventory.CurrelyEquippedWeaponIndexes);
		IsDraw = _IsDraw;
	}

	public void UpdatePVPBattleBoatArmyManager(float DeltaTime)
	{
		if (currentState != state)
		{
			innerState = 2;
		}
		switch (currentState)
		{
		case PVPArmyState.WAITING_TO_JUMP_OUT_OF_BOAT_AND_ASSEMBLE:
			if (innerState == 0)
			{
				innerState = 1;
			}
			if (innerState == 1)
			{
				unboardingManager.LockVikingsToBoat();
			}
			if (innerState == 2)
			{
				currentState = state;
				innerState = 0;
			}
			break;
		case PVPArmyState.JUMP_OUT_AND_ASSEMBLE_ARMY:
			if (innerState == 0)
			{
				unboardingManager.StartUnboarding(PLAYER_GATHERPOSX.X, PLAYER_GATHERPOSX.Y);
				innerState = 1;
			}
			if (innerState == 1)
			{
				unboardingManager.UpdateBoatUnboardingManager(DeltaTime);
			}
			if (innerState == 2)
			{
				currentState = state;
				innerState = 0;
			}
			break;
		case PVPArmyState.ATTACK:
			if (innerState == 0)
			{
				playerAttackingGroupController.StartAttack();
				enemyAttackingGroupController.StartAttack();
				innerState = 1;
			}
			if (innerState == 1)
			{
				unboardingManager.UpdateBoatUnboardingManager(DeltaTime);
				List<Character> deathTargets3;
				bool flag = playerAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out deathTargets3);
				List<Character> deathTargets4;
				bool flag2 = enemyAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out deathTargets4);
				if ((enemyAttackingGroupController.GetNumberOfCharactersAlive() != 1 || enemyAttackingGroupController.GetRemainingOpponentsToKill() <= 0) && !playerAttackDone)
				{
					foreach (Character item in deathTargets3)
					{
						FallFromBoatController fallFromBoatController = new FallFromBoatController(item, 60f);
						fallFromBoatController.START_TRAIL_COLOR = Color.OrangeRed;
						fallFromBoatController.FallOffBoat();
						fallingControllers.Add(fallFromBoatController);
						item.bActive = false;
						item.SetAllColours(0.5f, 0.5f, 0.5f);
					}
				}
				else
				{
					flag = false;
				}
				if ((playerAttackingGroupController.GetNumberOfCharactersAlive() != 1 || playerAttackingGroupController.GetRemainingOpponentsToKill() <= 0) && !enemyAttackDone)
				{
					foreach (Character item2 in deathTargets4)
					{
						FallFromBoatController fallFromBoatController2 = new FallFromBoatController(item2, 60f);
						fallFromBoatController2.START_TRAIL_COLOR = Color.OrangeRed;
						fallFromBoatController2.FallOffBoat();
						fallingControllers.Add(fallFromBoatController2);
						item2.bActive = false;
						item2.SetAllColours(0.5f, 0.5f, 0.5f);
					}
				}
				else
				{
					flag2 = false;
				}
				if (IsDraw && playerAttackingGroupController.GetNumberOfCharactersAlive() == 1 && enemyAttackingGroupController.GetNumberOfCharactersAlive() == 1)
				{
					flag = true;
					flag2 = true;
				}
				if (!playerAttackDone && flag)
				{
					playerAttackDone = true;
				}
				if (!enemyAttackDone && flag2)
				{
					enemyAttackDone = true;
				}
				if (playerAttackDone && enemyAttackDone)
				{
					state = PVPArmyState.DONE_ATTACKING;
				}
			}
			if (innerState == 2)
			{
				playerAttackingGroupController.StopAttack();
				enemyAttackingGroupController.StopAttack();
				currentState = state;
				innerState = 0;
			}
			break;
		case PVPArmyState.DONE_ATTACKING:
			if (innerState == 0)
			{
				innerState = 1;
			}
			if (innerState == 1)
			{
				celebrationElapsed += DeltaTime;
				playerAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				enemyAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				if (celebrationElapsed > 2f)
				{
					state = PVPArmyState.RETURN_TO_BOAT;
				}
			}
			if (innerState == 2)
			{
				currentState = state;
				innerState = 0;
			}
			break;
		case PVPArmyState.RETURN_TO_BOAT:
			if (innerState == 0)
			{
				innerState = 1;
				boardingManager.StartBoarding();
			}
			if (innerState == 1)
			{
				playerAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				enemyAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				if (boardingManager.UpdateBoatBoardingManager(DeltaTime))
				{
					state = PVPArmyState.BOAT_RETURNS;
				}
			}
			if (innerState == 2)
			{
				currentState = state;
				innerState = 0;
			}
			break;
		case PVPArmyState.BOAT_RETURNS:
			if (innerState == 0)
			{
				innerState = 1;
			}
			if (innerState == 1)
			{
				playerAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				enemyAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out var _);
				boardingManager.LockVikingsToBoat();
			}
			if (innerState == 2)
			{
				currentState = state;
				innerState = 0;
			}
			break;
		}
		foreach (FallFromBoatController fallingController in fallingControllers)
		{
			fallingController.UpdateFallFromBoatController(DeltaTime * 1.5f);
		}
		foreach (PVPBattleCharacterRenderGroup item3 in vikingRenderGroup)
		{
			item3.UpdateCharacterRenderGroup(DeltaTime);
		}
		foreach (PVPBattleCharacterRenderGroup item4 in enemyRenderGroup)
		{
			item4.UpdateCharacterRenderGroup(DeltaTime);
		}
		CharacterWaterSplashManager.GetInstance().UpdateCharacterWaterSplashManager(DeltaTime);
	}

	private void AddVikingToPlayerArmy(Character PlayerHero_OrViking, Texture2D DrawWithThisTexture)
	{
		PlayerHero_OrViking.bActive = true;
		PlayerHero_OrViking.WillWorldOffsetDraw = true;
		PlayerHero_OrViking.SetTextureToUse(DrawWithThisTexture);
		vikings.Add(PlayerHero_OrViking);
		vikingRenderGroup.Add(new PVPBattleCharacterRenderGroup(PlayerHero_OrViking, DrawWithThisTexture));
	}

	public void DrawPVPBattleBoatArmyManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < fallingControllers.Count; i++)
		{
			fallingControllers[i].DrawTrailAndCharacter(pointspritebatch, AssetContainer.PeopleSheet);
		}
		if (!HACKYBool_ADDEDBYJAMESForNemesisBattle_CHINNYSHOULDFIXIT)
		{
			for (int j = 0; j < vikingRenderGroup.Count; j++)
			{
				vikingRenderGroup[j].DrawCharacterRenderGroup(pointspritebatch);
			}
		}
		for (int k = 0; k < enemyRenderGroup.Count; k++)
		{
			enemyRenderGroup[k].DrawCharacterRenderGroup(pointspritebatch);
		}
		if (playerAttackingGroupController != null)
		{
			playerAttackingGroupController.DrawAttackingGroupController(pointspritebatch);
		}
		if (enemyAttackingGroupController != null)
		{
			enemyAttackingGroupController.DrawAttackingGroupController(pointspritebatch);
		}
		CharacterWaterSplashManager.GetInstance().DrawCharacterWaterSplashManager(pointspritebatch);
	}
}
