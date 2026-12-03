using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.Explosions;

internal class ObjectData_Getter
{
	private static Dictionary<Destruction_ExplosionType, ObjectData> m_ObjectDataList_Destroyed = new Dictionary<Destruction_ExplosionType, ObjectData>
	{
		{
			Destruction_ExplosionType.NONE,
			new ObjectData(new Rectangle(0, 0, 0, 0), Color.White.ToVector4(), 6, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.FIREBALL_DESTROY,
			new ObjectData(new Rectangle(827, 217, 32, 27), Color.White.ToVector4(), 6, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.ROCK_DESTROY,
			new ObjectData(new Rectangle(818, 245, 21, 20), Color.White.ToVector4(), 3, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.BARREL_DESTROY,
			new ObjectData(new Rectangle(768, 128, 31, 22), Color.White.ToVector4(), 3, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.PUMPKIN_DESTROY,
			new ObjectData(new Rectangle(0, 132, 36, 24), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.BOMB_DESTROY,
			new ObjectData(new Rectangle(464, 536, 64, 73), Color.White.ToVector4(), 5, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.BIG_BOULDER_DESTROY,
			new ObjectData(new Rectangle(739, 332, 34, 31), Color.White.ToVector4(), 3, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.PURPLE_FIREBALL_DESTROY,
			new ObjectData(new Rectangle(40, 431, 35, 29), Color.White.ToVector4(), 6, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.BEE_HIVE_DESTROY,
			new ObjectData(new Rectangle(350, 614, 33, 59), Color.White.ToVector4(), 5, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.FLAMING_ARROW_DESTROY,
			new ObjectData(new Rectangle(0, 897, 34, 82), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.EV_CACTULARTOTEM_DESTROY,
			new ObjectData(new Rectangle(191, 722, 25, 29), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.EventSheet1)
		},
		{
			Destruction_ExplosionType.EV_ICEROCK_DESTROY,
			new ObjectData(new Rectangle(855, 668, 22, 26), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.EV_REDWATERBALLOON_DESTROY,
			new ObjectData(new Rectangle(140, 913, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.EV_YELLOWWATERBALLOON_DESTROY,
			new ObjectData(new Rectangle(140, 983, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			Destruction_ExplosionType.EV_PURPLEWATERBALLOON_DESTROY,
			new ObjectData(new Rectangle(140, 948, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		}
	};

	private static Dictionary<HitViking_ExplosionType, ObjectData> m_ObjectDataList_HitViking = new Dictionary<HitViking_ExplosionType, ObjectData>
	{
		{
			HitViking_ExplosionType.NONE,
			new ObjectData(new Rectangle(0, 0, 0, 0), Color.White.ToVector4(), 6, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.FIRE,
			new ObjectData(new Rectangle(819, 174, 28, 42), Color.White.ToVector4(), 6, 0.1f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.ROCK_IMPACT,
			new ObjectData(new Rectangle(819, 174, 28, 20), Color.White.ToVector4(), 3, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.BARREL_IMPACT,
			new ObjectData(new Rectangle(768, 128, 31, 22), Color.White.ToVector4(), 3, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.BOMB_IMPACT,
			new ObjectData(new Rectangle(464, 536, 64, 73), Color.White.ToVector4(), 5, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.BIG_BOULDER_IMPACT,
			new ObjectData(new Rectangle(739, 332, 34, 31), Color.White.ToVector4(), 3, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.PURPLE_FIREBALL_IMPACT,
			new ObjectData(new Rectangle(166, 114, 28, 42), Color.White.ToVector4(), 6, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.BEE_HIVE_IMPACT,
			new ObjectData(new Rectangle(350, 614, 33, 59), Color.White.ToVector4(), 5, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.FLAMING_ARROW_IMPACT,
			new ObjectData(new Rectangle(0, 897, 34, 82), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.GHOSTWISP_IMPACT,
			new ObjectData(new Rectangle(502, 674, 28, 42), Color.White.ToVector4(), 6, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.EV_FALLINGSTAR_IMPACT,
			new ObjectData(new Rectangle(96, 755, 28, 42), Color.White.ToVector4(), 6, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.EV_REDWATERBALLOON_IMPACT,
			new ObjectData(new Rectangle(140, 913, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.EV_YELLOWWATERBALLOON_IMPACT,
			new ObjectData(new Rectangle(140, 983, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		},
		{
			HitViking_ExplosionType.EV_PURPLEWATERBALLOON_IMPACT,
			new ObjectData(new Rectangle(140, 948, 39, 34), Color.White.ToVector4(), 4, 0.2f, 0.2f, AssetContainer.SpriteSheet2)
		}
	};

	private static HitViking_ExplosionType GetDamageViking_ExplosionType(EnemyProjectileType projectileType)
	{
		return projectileType switch
		{
			EnemyProjectileType.Fireball => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.Dragon_Fireball => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.Dragon_Purple_Fireball => HitViking_ExplosionType.PURPLE_FIREBALL_IMPACT, 
			EnemyProjectileType.Meteor => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.Barrel => HitViking_ExplosionType.BARREL_IMPACT, 
			EnemyProjectileType.Rock => HitViking_ExplosionType.ROCK_IMPACT, 
			EnemyProjectileType.Bomb => HitViking_ExplosionType.BOMB_IMPACT, 
			EnemyProjectileType.BigBoulder => HitViking_ExplosionType.BIG_BOULDER_IMPACT, 
			EnemyProjectileType.Bee_Hive => HitViking_ExplosionType.BEE_HIVE_IMPACT, 
			EnemyProjectileType.Flaming_Arrow => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.GhostWisp => HitViking_ExplosionType.GHOSTWISP_IMPACT, 
			EnemyProjectileType.EV_FallingStar => HitViking_ExplosionType.EV_FALLINGSTAR_IMPACT, 
			EnemyProjectileType.EV_CactularTotem => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.EV_XmasPresent => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.EV_ClockBomb => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.EV_FireBoneDragon_Fireball => HitViking_ExplosionType.FIRE, 
			EnemyProjectileType.EV_RedWaterBalloon => HitViking_ExplosionType.EV_REDWATERBALLOON_IMPACT, 
			EnemyProjectileType.EV_YellowWaterBalloon => HitViking_ExplosionType.EV_YELLOWWATERBALLOON_IMPACT, 
			EnemyProjectileType.EV_PurpleWaterBalloon => HitViking_ExplosionType.EV_PURPLEWATERBALLOON_IMPACT, 
			_ => HitViking_ExplosionType.NONE, 
		};
	}

	private static Destruction_ExplosionType GetDestruction_ExplosionType(EnemyProjectileType projectileType)
	{
		return projectileType switch
		{
			EnemyProjectileType.Fireball => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.Dragon_Fireball => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.Dragon_Purple_Fireball => Destruction_ExplosionType.PURPLE_FIREBALL_DESTROY, 
			EnemyProjectileType.Meteor => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.Barrel => Destruction_ExplosionType.BARREL_DESTROY, 
			EnemyProjectileType.Rock => Destruction_ExplosionType.ROCK_DESTROY, 
			EnemyProjectileType.Griffin_Boulder => Destruction_ExplosionType.ROCK_DESTROY, 
			EnemyProjectileType.Pumpkin => Destruction_ExplosionType.PUMPKIN_DESTROY, 
			EnemyProjectileType.Bomb => Destruction_ExplosionType.BOMB_DESTROY, 
			EnemyProjectileType.BigBoulder => Destruction_ExplosionType.BIG_BOULDER_DESTROY, 
			EnemyProjectileType.Bee_Hive => Destruction_ExplosionType.BEE_HIVE_DESTROY, 
			EnemyProjectileType.Flaming_Arrow => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.EV_CactularTotem => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.EV_Griffin_IceRock => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.EV_ClockBomb => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.EV_FireBoneDragon_Fireball => Destruction_ExplosionType.FIREBALL_DESTROY, 
			EnemyProjectileType.EV_RedWaterBalloon => Destruction_ExplosionType.EV_REDWATERBALLOON_DESTROY, 
			EnemyProjectileType.EV_YellowWaterBalloon => Destruction_ExplosionType.EV_YELLOWWATERBALLOON_DESTROY, 
			EnemyProjectileType.EV_PurpleWaterBalloon => Destruction_ExplosionType.EV_PURPLEWATERBALLOON_DESTROY, 
			_ => Destruction_ExplosionType.NONE, 
		};
	}

	public static ObjectData GetObjectData_HitViking(EnemyProjectileType projectileType)
	{
		return m_ObjectDataList_HitViking[GetDamageViking_ExplosionType(projectileType)];
	}

	public static ObjectData GetObjectData_Destroyed(EnemyProjectileType projectileType)
	{
		return m_ObjectDataList_Destroyed[GetDestruction_ExplosionType(projectileType)];
	}
}
