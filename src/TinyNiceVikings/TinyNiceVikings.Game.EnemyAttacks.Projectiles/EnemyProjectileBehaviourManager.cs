using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.EnemyAttacks.Explosions;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EnemyProjectileBehaviourManager
{
	public EnemyProjectileBehavior behaviour;

	public EnemyProjectileBehaviourManager()
	{
		behaviour = new EnemyProjectileBehavior();
	}

	public void FireProjectile(EnemyProjectileType enemyprojectiletype, EnemyProjectile enemyprojectile, Vector2 Origin, bool FireFromOrigin, int TargetThisSprecificBoatGuy)
	{
		EnemyProjectileData.SetUpShot(enemyprojectiletype, enemyprojectile);
		bool flag = false;
		switch (enemyprojectiletype)
		{
		case EnemyProjectileType.Cow:
			behaviour = new CowBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Fireball:
			behaviour = new FireBallBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Rock:
			behaviour = new RockBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Dragon_Fireball:
			behaviour = new DragonFireBallBehaviour(enemyprojectile, Origin, FireFromOrigin);
			break;
		case EnemyProjectileType.Dragon_Purple_Fireball:
			behaviour = new DragonPurpleFireBallBehaviour(enemyprojectile, Origin, FireFromOrigin);
			break;
		case EnemyProjectileType.Barrel:
			behaviour = new BarrelBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.BigBoulder:
			behaviour = new BigBoulderBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Griffin_Boulder:
			behaviour = new GriffinBoulderBehaviour(enemyprojectile, Origin, FireFromOrigin, TargetThisSprecificBoatGuy);
			break;
		case EnemyProjectileType.Cannon_Ball:
			behaviour = new CannonBallBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Meteor:
			behaviour = new MeteorBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Pumpkin:
			behaviour = new PumpkinBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Spike_Ball:
			behaviour = new SpikeBallBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Chakram:
			behaviour = new ChakramBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Bomb:
			behaviour = new BombBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Chicken:
			behaviour = new ChickenBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Unicorn_Rainbow_Vomit:
			behaviour = new UnicornRainbowVomitBehaviour(enemyprojectile, Origin, FireFromOrigin, TargetThisSprecificBoatGuy);
			break;
		case EnemyProjectileType.Sheep:
			behaviour = new SheepBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Bee_Hive:
			behaviour = new BeeHiveBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Flaming_Arrow:
			behaviour = new FlamingArrowBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Frog:
			behaviour = new FrogBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Fish:
			behaviour = new FishBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Dog:
			behaviour = new DogBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Cat:
			behaviour = new CatBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.GhostWisp:
			behaviour = new GhostWispBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.Enemy_BlackAxe:
			behaviour = new EnemyAxeBehaviour(enemyprojectile, Origin, FireFromOrigin);
			break;
		case EnemyProjectileType.Melee:
			behaviour = new MeleeProjectileBehavior(enemyprojectile, TargetThisSprecificBoatGuy);
			break;
		case EnemyProjectileType.SerpentShot:
			behaviour = new SerpentShotProjectileBehavior(enemyprojectile, Origin);
			break;
		case EnemyProjectileType.EV_FallingStar:
			behaviour = new EV_FallingStarBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.EV_CactularTotem:
			behaviour = new EV_CactularTotemBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.EV_XmasPresent:
			behaviour = new EV_XmasPresentBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.EV_Griffin_IceRock:
			behaviour = new EV_Griffin_IceRockBehaviour(enemyprojectile, Origin, FireFromOrigin, TargetThisSprecificBoatGuy);
			break;
		case EnemyProjectileType.EV_ClockBomb:
			behaviour = new EV_ClockBombBehaviour(enemyprojectile);
			break;
		case EnemyProjectileType.EV_FireBoneDragon_Fireball:
			behaviour = new EV_FireBoneDragonFireballBehaviour(enemyprojectile, Origin, FireFromOrigin);
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			behaviour = new EV_WaterBalloonBehaviour(enemyprojectile, 1);
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			behaviour = new EV_WaterBalloonBehaviour(enemyprojectile, 2);
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			behaviour = new EV_WaterBalloonBehaviour(enemyprojectile, 3);
			break;
		}
		enemyprojectile.bActive = true;
		enemyprojectile.CanBeHitWithPlayerProjectile = false;
		if (!flag)
		{
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Generic_EnemyProjectileFired);
		}
	}

	public virtual void Destroy(EnemyProjectile enemyprojectile)
	{
		behaviour.OnDestroy(enemyprojectile);
	}

	public virtual bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager, ExplosionManager explosionmanager)
	{
		return behaviour.UpdateEnemyProjectile(DeltaTime, enemyprojectile, explodingthings, boatmanager);
	}

	public virtual void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		behaviour.PreDrawEnemyProjectile(pointspritebatch, enemyprojectile, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
	}

	public virtual void DrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		behaviour.DrawEnemyProjectile(pointspritebatch, enemyprojectile, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
	}
}
