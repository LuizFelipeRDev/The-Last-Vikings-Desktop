using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Particles;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EnemyAttacks.Explosions;
using TinyNiceVikings.Game.EnemyAttacks.WaveController;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class EnemyAttackManager
{
	public List<EnemyProjectile> projectiles;

	private float SpawnAnotherPorjectileAfterThisPoint;

	private bool IsWaitingToSpawnProjectile;

	private List<ExplodingThing> explodingthings;

	public ExplosionManager explosionmanager;

	private static bool SpawnBasedonTime = true;

	private WaveManager wavemanager;

	private int debug_int = 0;

	public EnemyAttackManager(Player player, EventHolder eventholder)
	{
		wavemanager = new WaveManager(player, eventholder);
		IsWaitingToSpawnProjectile = true;
		SpawnAnotherPorjectileAfterThisPoint = SpawnManager.GetDistanceToNextSpawn(0f);
		projectiles = new List<EnemyProjectile>();
		for (int i = 0; i < 80; i++)
		{
			EnemyProjectile item = new EnemyProjectile();
			projectiles.Add(item);
		}
		debug_int = 1;
		explodingthings = new List<ExplodingThing>();
		for (int j = 0; j < 120; j++)
		{
			ExplodingThing item2 = new ExplodingThing(Game1.WHitePixelRect, Game1.Rnd);
			explodingthings.Add(item2);
		}
		explosionmanager = new ExplosionManager();
		ComponentManagerUtility.ResetAllComponentManagers();
		EnemyVehicleManager.Singleton.ResetEnemyVehicleManager();
	}

	public void SuperDestruct()
	{
		for (int i = 0; i < projectiles.Count; i++)
		{
			if (projectiles[i].bActive)
			{
				projectiles[i].DestroyProjectile(explosionmanager, projectiles);
			}
		}
	}

	public void DoLocationAttackInScreenSpace(Vector2 Location, Vector2 Size, float Damage, float CoolDown, ExplosionManager explosionmanager, Player player, ingame_BoatManager boatmanager)
	{
		for (int i = 0; i < projectiles.Count; i++)
		{
			if (projectiles[i].CanBeHitWithPlayerProjectile && projectiles[i].bActive && MathStuff.CheckPointCollision(CollisionFromCentre: true, RenderMath.TranslateWorldSpaceToScreenSpace(projectiles[i].vLocation + boatmanager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset()), 1f, projectiles[i].scale * Sengine.WorldOriginandScale.Z * (float)projectiles[i].DrawRect.Width + Size.X, projectiles[i].scale * Sengine.WorldOriginandScale.Z * (float)projectiles[i].DrawRect.Height + Size.Y, Location))
			{
				projectiles[i].HitThisProjectile(explosionmanager, projectiles, boatmanager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset(), player);
			}
		}
	}

	private bool HandleVehicleAttacks(float DeltaTime, Vector2 BoatPosition, ingame_BoatManager boatmanager, bool WillUseSaviourPet, ref bool SpawnSaviourPetNow)
	{
		bool result = false;
		for (int i = 0; i < EnemyVehicleManager.Singleton.ListSize; i++)
		{
			EnemyVehicleContainer enemyVehicleContainer = EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList[i];
			EnemyVehicle enemyVehicle = null;
			for (int j = 0; j < enemyVehicleContainer.m_EnemyVehicleList.Count; j++)
			{
				enemyVehicle = enemyVehicleContainer.m_EnemyVehicleList[j];
				if (enemyVehicle.IsAttacking() && enemyVehicle.m_EnemyVehicleType == ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE)
				{
					KrakenTentacleBehaviour krakenTentacleBehaviour = enemyVehicle.Behaviour as KrakenTentacleBehaviour;
					int num = boatmanager.boatarmymanager.ThrowRowerOutOfBoat(enemyVehicle.TargetIndex, ref SpawnSaviourPetNow, WillUseSaviourPet);
					Vector2 position = krakenTentacleBehaviour.m_TargetRowerPosition + boatmanager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset();
					boatmanager.SpawnExplodingWood(position);
					if (num <= 0)
					{
						boatmanager.StartSinking();
						result = true;
					}
				}
			}
		}
		return result;
	}

	public bool UpdateEnemyAttackManager(float DeltaTime, TouchInput touchinput, Vector2 BoatPosition, ingame_BoatManager boatmanager, Player player, bool GameIsOver, bool WillUseSaviourPet, ref bool SpawnSaviourNow, RevisedCameraManager revisedcamera)
	{
		bool result = false;
		explosionmanager.UpdateExplosionManager(DeltaTime);
		ExplosionParticleComponentManager.Singleton.UpdateExplosionParticleComponentManager(DeltaTime);
		EnemyProjectileParticleComponentManager.Singleton.UpdateParticleComponentManager(DeltaTime);
		TrailParticleComponentManager.Singleton.UpdateTrailParticleComponentManager(DeltaTime);
		SwarmComponentManager.Singleton.UpdateSwarmComponentManager(DeltaTime);
		TrailParticleComponentManager.Singleton.UpdateTrailParticleComponentManager(DeltaTime);
		FireProjectileUpComponentManager.Singleton.UpdateFireProjectileUpComponentManager(DeltaTime);
		AimProjectileDownComponentManager.Singleton.UpdateAimProjectileDownComponentManager(DeltaTime);
		EnemyVehicleManager.Singleton.UpdateEnemyVehicleManager(DeltaTime, boatmanager, revisedcamera);
		if (!GameTutorialChecker.BlockEnemyProjectiles && !ColosusManager.ColosusHidingUI)
		{
			ENEMY_VEHICLE_TYPE enemyvehicletospawn = ENEMY_VEHICLE_TYPE.NONE;
			EnemyProjectileType enemyprojectiletype = EnemyProjectileType.None;
			wavemanager.UpdateWaveManager(ref enemyvehicletospawn, ref enemyprojectiletype, DeltaTime, player, GameIsOver);
			if (enemyprojectiletype != EnemyProjectileType.None)
			{
				EnemyProjectileLauncher.LaunchEnemyProjectile(enemyprojectiletype, Vector2.Zero, IsFiredFromSpecificLocation: false);
			}
			if (enemyvehicletospawn != ENEMY_VEHICLE_TYPE.NONE)
			{
				EnemyVehicleManager.Singleton.CreateVehicleContainer(enemyvehicletospawn, boatmanager);
			}
			if (EnemyProjectileLauncher.NumberOfProjectilesWaitingToLaunched > 0)
			{
				for (int i = 0; i < projectiles.Count; i++)
				{
					if (EnemyProjectileLauncher.NumberOfProjectilesWaitingToLaunched > 0 && projectiles[i].TryToFireNewProjectile(BoatPosition.X, EnemyProjectileLauncher.projectiledatapairs[EnemyProjectileLauncher.CurrentArrayIndex].projectiletype, EnemyProjectileLauncher.projectiledatapairs[EnemyProjectileLauncher.CurrentArrayIndex].Origin, EnemyProjectileLauncher.projectiledatapairs[EnemyProjectileLauncher.CurrentArrayIndex].UsesLocation, EnemyProjectileLauncher.projectiledatapairs[EnemyProjectileLauncher.CurrentArrayIndex].TargetThisSprecificBoatGuy))
					{
						EnemyProjectileLauncher.ConfirmShot();
					}
				}
				if (EnemyProjectileLauncher.NumberOfProjectilesWaitingToLaunched <= 0)
				{
				}
			}
			result = HandleVehicleAttacks(DeltaTime, BoatPosition, boatmanager, WillUseSaviourPet, ref SpawnSaviourNow);
			for (int j = 0; j < projectiles.Count; j++)
			{
				if (projectiles[j].UpdateEnemyProjectile(DeltaTime, explodingthings, boatmanager, explosionmanager, projectiles))
				{
					int num = boatmanager.boatarmymanager.ThrowRowerOutOfBoat(projectiles[j].enemyprojectilebehaviourmanager.behaviour.ArrayIndexForTargetGuy, ref SpawnSaviourNow, WillUseSaviourPet);
					Vector2 position = projectiles[j].vLocation + boatmanager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset();
					explosionmanager.AddNewExplosions(projectiles[j].vLocation, ThisWasAGuy: true, projectiles[j].DamageHandler.projectiletype);
					boatmanager.SpawnExplodingWood(position);
					if (num <= 0)
					{
						result = true;
						boatmanager.StartSinking();
					}
					EnemyProjectile.CheckForCollidableProjectiles(projectiles);
				}
			}
		}
		return result;
	}

	public void PreDrawEnemyAttackManager(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		for (int i = 0; i < EnemyVehicleManager.Singleton.ListSize; i++)
		{
			EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList[i].PreDrawEnemyVehicleContainer(pointspritebatch, boatmanager);
		}
		for (int j = 0; j < projectiles.Count; j++)
		{
			projectiles[j].PreDrawEnemyProject(pointspritebatch, boatmanager);
		}
	}

	public void DrawEnemyAttackManager(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		for (int i = 0; i < EnemyVehicleManager.Singleton.ListSize; i++)
		{
			EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList[i].DrawEnemyVehicleContainer(pointspritebatch, boatmanager);
		}
		EnemyProjectileParticleComponentManager.Singleton.DrawParticleComponentManager(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
		TrailParticleComponentManager.Singleton.DrawTrailParticleComponentManager(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
		ParticleSystemControllerManager.Singleton.DrawParticleSystemControllerManager_EnemyProjectile(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
		for (int j = 0; j < explodingthings.Count; j++)
		{
			explodingthings[j].DrawExplodingThing(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero);
		}
		for (int k = 0; k < projectiles.Count; k++)
		{
			projectiles[k].DrawEnemyProjectile(pointspritebatch, boatmanager);
		}
		SwarmComponentManager.Singleton.DrawSwarmComponentManager(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
		explosionmanager.DrawExplosionManager(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
		ExplosionParticleComponentManager.Singleton.DrawExplosionParticleComponentManager(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
	}
}
