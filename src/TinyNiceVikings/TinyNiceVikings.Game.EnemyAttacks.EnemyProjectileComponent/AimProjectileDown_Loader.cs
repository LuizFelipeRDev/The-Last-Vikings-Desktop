using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class AimProjectileDown_Loader
{
	public static void Load_AimProjectileDownComponent(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, EnemyProjectileType _EnemyProjectileType, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		switch (_EnemyProjectileType)
		{
		default:
			Load_AimProjectileDownComponent_Sheep(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Rock:
			Load_AimProjectileDownComponent_Rock(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Fireball:
			Load_AimProjectileDownComponent_Fireball(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Dragon_Fireball:
			Load_AimProjectileDownComponent_DragonFireball(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Dragon_Purple_Fireball:
			Load_AimProjectileDownComponent_DragonPurpleFireball(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Cow:
			Load_AimProjectileDownComponent_Cow(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Griffin_Boulder:
			Load_AimProjectileDownComponent_GriffinBoulder(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Cannon_Ball:
			Load_AimProjectileDownComponent_CannonBall(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Meteor:
			Load_AimProjectileDownComponent_Meteor(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Spike_Ball:
			Load_AimProjectileDownComponent_SpikeBall(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Pumpkin:
			Load_AimProjectileDownComponent_Pumpkin(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Chakram:
			Load_AimProjectileDownComponent_Chakram(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Bomb:
			Load_AimProjectileDownComponent_Bomb(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Barrel:
			Load_AimProjectileDownComponent_Barrel(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.BigBoulder:
			Load_AimProjectileDownComponent_BigBoulder(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Chicken:
			Load_AimProjectileDownComponent_Chicken(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Sheep:
			Load_AimProjectileDownComponent_Sheep(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Unicorn_Rainbow_Vomit:
			Load_AimProjectileDownComponent_UnicornRainbowVomit(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Flaming_Arrow:
			Load_AimProjectileDownComponent_FlamingArrow(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Frog:
			Load_AimProjectileDownComponent_Frog(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Fish:
			Load_AimProjectileDownComponent_Fish(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Dog:
			Load_AimProjectileDownComponent_Dog(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Cat:
			Load_AimProjectileDownComponent_Cat(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Bee_Hive:
			Load_AimProjectileDownComponent_BeeHive(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.Melee:
			Load_AimProjectileDownComponent_Melee(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.GhostWisp:
			Load_AimProjectileDownComponent_GhostWisp(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_FallingStar:
			Load_AimProjectileDownComponent_EV_FallingStar(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_CactularTotem:
			Load_AimProjectileDownComponent_EV_CactularTotem(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_XmasPresent:
			Load_AimProjectileDownComponent_EV_XmasPresent(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_Griffin_IceRock:
			Load_AimProjectileDownComponent_EV_Griffin_IceRock(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_ClockBomb:
			Load_AimProjectileDownComponent_EV_ClockBomb(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_FireBoneDragon_Fireball:
			Load_AimProjectileDownComponent_EV_FireBoneDragonFireball(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			Load_AimProjectileDownComponent_EV_RedWaterBalloon(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			Load_AimProjectileDownComponent_EV_YellowWaterBalloon(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			Load_AimProjectileDownComponent_EV_PurpleWaterBalloon(_EnemyProjectile, _Component, _BoatManager, ref _ArrayIndexForTargetGuy, _VehicleIndex, _VehicleFirdisplacementIndex);
			break;
		}
	}

	private static void Load_AimProjectileDownComponent_Rock(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Rock, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_BigBoulder(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.BigBoulder, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Bomb(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Bomb, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Pumpkin(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Pumpkin, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_BeeHive(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Bee_Hive, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Barrel(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Pumpkin, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Fireball(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Fireball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_FlamingArrow(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Flaming_Arrow, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Meteor(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 72f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Meteor, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_DragonFireball(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		if (_VehicleIndex == -1)
		{
		}
		if (_VehicleFirdisplacementIndex == -1)
		{
		}
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Dragon_Fireball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_DragonPurpleFireball(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Dragon_Fireball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_GriffinBoulder(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Griffin_Boulder, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_UnicornRainbowVomit(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 31f;
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Unicorn_Rainbow_Vomit, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Cow(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Cow, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Chicken(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Cow, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_CannonBall(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Cannon_Ball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_SpikeBall(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Spike_Ball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Chakram(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Chakram, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Sheep(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Sheep, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Frog(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(350, 400);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Frog, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Fish(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(350, 400);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Fish, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Dog(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(450, 550);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Dog, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Cat(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * 5f * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(450, 550);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Dog, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_Melee(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(_ArrayIndexForTargetGuy);
		occupiedSeatLocation.Y += 1f;
		_EnemyProjectile.vLocation = _BoatManager.GetOccupiedSeatLocation(_ArrayIndexForTargetGuy);
		_EnemyProjectile.vLocation.Y += 1f;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, occupiedSeatLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.Melee, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_GhostWisp(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(350, 450);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.GhostWisp, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_FallingStar(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_FallingStar, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_CactularTotem(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 40f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_CactularTotem, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_XmasPresent(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 40f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_XmasPresent, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_Griffin_IceRock(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_Griffin_IceRock, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_ClockBomb(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 40f;
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_ClockBomb, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_FireBoneDragonFireball(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		if (_VehicleIndex == -1)
		{
		}
		if (_VehicleFirdisplacementIndex == -1)
		{
		}
		_EnemyProjectile.SetDrawOriginToCentre();
		_EnemyProjectile.DrawOrigin.Y = 62f;
		_EnemyProjectile.SetZDepth(0f);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		Vector2 vLocation = _EnemyProjectile.vLocation;
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, vLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_FireBoneDragon_Fireball, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_RedWaterBalloon(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_RedWaterBalloon, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_YellowWaterBalloon(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_YellowWaterBalloon, _BoatManager, ref _ArrayIndexForTargetGuy);
	}

	private static void Load_AimProjectileDownComponent_EV_PurpleWaterBalloon(EnemyProjectile _EnemyProjectile, AimProjectileDownComponent _Component, ingame_BoatManager _BoatManager, ref int _ArrayIndexForTargetGuy, int _VehicleIndex = -1, int _VehicleFirdisplacementIndex = -1)
	{
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
		int minValue = 0;
		int maxValue = 100;
		_EnemyProjectile.SetDrawOriginToCentre();
		Vector2 startLocation = new Vector2(Game1.Rnd.Next(minValue, maxValue), vector.Y - _EnemyProjectile.scale * (float)_EnemyProjectile.DrawRect.Height);
		Vector2 directionNormalized = new Vector2(Game1.Rnd.Next(-20, 20), 100f);
		directionNormalized.Normalize();
		float speed = Game1.Rnd.Next(500, 600);
		_EnemyProjectile.IsGoingUpwards = false;
		_Component.Initialize(_EnemyProjectile, startLocation, directionNormalized, speed, _EnemyProjectile.Rotation, EnemyProjectileType.EV_PurpleWaterBalloon, _BoatManager, ref _ArrayIndexForTargetGuy);
	}
}
