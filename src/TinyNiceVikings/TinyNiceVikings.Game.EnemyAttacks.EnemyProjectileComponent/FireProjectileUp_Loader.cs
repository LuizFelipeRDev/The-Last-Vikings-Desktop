using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class FireProjectileUp_Loader
{
	public static void Load_FireProjectileUpComponent(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component, EnemyProjectileType _EnemyProjectileType)
	{
		switch (_EnemyProjectileType)
		{
		default:
			Load_FireProjectileUpComponent_Sheep(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Rock:
			Load_FireProjectileUpComponent_Rock(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Fireball:
			Load_FireProjectileUpComponent_Fireball(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Cow:
			Load_FireProjectileUpComponent_Cow(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Cannon_Ball:
			Load_FireProjectileUpComponent_CannonBall(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Meteor:
			Load_FireProjectileUpComponent_Meteor(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Spike_Ball:
			Load_FireProjectileUpComponent_SpikeBall(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Pumpkin:
			Load_FireProjectileUpComponent_Pumpkin(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Chakram:
			Load_FireProjectileUpComponent_Chakram(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Bomb:
			Load_FireProjectileUpComponent_Bomb(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Barrel:
			Load_FireProjectileUpComponent_Barrel(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.BigBoulder:
			Load_FireProjectileUpComponent_BigBoulder(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Chicken:
			Load_FireProjectileUpComponent_Chicken(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Sheep:
			Load_FireProjectileUpComponent_Sheep(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Bee_Hive:
			Load_FireProjectileUpComponent_BeeHive(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Flaming_Arrow:
			Load_FireProjectileUpComponent_FlamingArrow(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Frog:
			Load_FireProjectileUpComponent_Frog(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Fish:
			Load_FireProjectileUpComponent_Fish(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Dog:
			Load_FireProjectileUpComponent_Dog(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.Cat:
			Load_FireProjectileUpComponent_Cat(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.GhostWisp:
			Load_FireProjectileUpComponent_GhostWisp(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_FallingStar:
			Load_FireProjectileUpComponent_EV_FallingStar(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_CactularTotem:
			Load_FireProjectileUpComponent_EV_CactularTotem(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_XmasPresent:
			Load_FireProjectileUpComponent_EV_XmasPresent(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_ClockBomb:
			Load_FireProjectileUpComponent_EV_ClockBomb(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			Load_FireProjectileUpComponent_EV_WaterBalloon(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			Load_FireProjectileUpComponent_EV_WaterBalloon(_EnemyProjectile, _Component);
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			Load_FireProjectileUpComponent_EV_WaterBalloon(_EnemyProjectile, _Component);
			break;
		}
	}

	private static void Load_FireProjectileUpComponent_Rock(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_BigBoulder(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Pumpkin(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_BeeHive(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Barrel(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Bomb(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Fireball(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_FlamingArrow(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Meteor(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Cow(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Chicken(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_CannonBall(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Chakram(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_SpikeBall(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Sheep(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Frog(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Fish(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Dog(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_Cat(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_GhostWisp(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 800);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_EV_FallingStar(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_EV_CactularTotem(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_EV_XmasPresent(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_EV_ClockBomb(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}

	private static void Load_FireProjectileUpComponent_EV_WaterBalloon(EnemyProjectile _EnemyProjectile, FireProjectileUpComponent _Component)
	{
		Vector2 startLocation = new Vector2(Game1.Rnd.Next((int)Sengine.WorldOriginandScale.X, (int)Sengine.WorldOriginandScale.X + 400), _EnemyProjectile.vLocation.Y);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), -100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(2400, 3000);
		float rotation = 0f;
		_EnemyProjectile.scale = 2f;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, rotation);
	}
}
