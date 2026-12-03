using Microsoft.Xna.Framework;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ExplosionParticleData_Getter
{
	private static ExplosionParticleData[] m_IceRockParticleDataList = new ExplosionParticleData[4]
	{
		new ExplosionParticleData(new Rectangle(820, 249, 5, 5), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(820, 256, 6, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(826, 253, 3, 3), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(826, 248, 3, 4), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_WaterParticleDataList = new ExplosionParticleData[1]
	{
		new ExplosionParticleData(new Rectangle(8, 450, 7, 7), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_BarrelParticleDataList = new ExplosionParticleData[3]
	{
		new ExplosionParticleData(new Rectangle(846, 131, 5, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(841, 139, 2, 4), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(854, 139, 2, 3), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_BigBoulderParticleDataList = new ExplosionParticleData[4]
	{
		new ExplosionParticleData(new Rectangle(833, 336, 7, 8), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(836, 349, 7, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(825, 333, 8, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(810, 343, 5, 4), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_BoulderParticleDataList = new ExplosionParticleData[6]
	{
		new ExplosionParticleData(new Rectangle(820, 249, 5, 5), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(820, 256, 6, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(826, 253, 3, 3), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(826, 248, 3, 4), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(830, 248, 7, 7), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(828, 257, 8, 7), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_ChickenParticleDataList = new ExplosionParticleData[1]
	{
		new ExplosionParticleData(new Rectangle(678, 332, 10, 11), SceneData.PixelScale, Color.White.ToVector4())
	};

	private static ExplosionParticleData[] m_PumpkinParticleDataList = new ExplosionParticleData[4]
	{
		new ExplosionParticleData(new Rectangle(133, 152, 2, 3), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(137, 152, 4, 3), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(142, 148, 2, 2), SceneData.PixelScale, Color.White.ToVector4()),
		new ExplosionParticleData(new Rectangle(117, 154, 3, 2), SceneData.PixelScale, Color.White.ToVector4())
	};

	public static ExplosionParticleData GetIceRockParticleData(ICEROCK_PIECE_TYPE type)
	{
		return m_IceRockParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomIceRockParticleData()
	{
		int type = Game1.Rnd.Next(0, 4);
		return GetIceRockParticleData((ICEROCK_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetWaterParticleData(WATER_PIECE_TYPE type)
	{
		return m_WaterParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomWaterParticleData()
	{
		int type = Game1.Rnd.Next(0, 1);
		return GetWaterParticleData((WATER_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetRandomParticle_AccordingToType(EXPLOSION_PARTICLE_TYPE type)
	{
		return type switch
		{
			EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_BOULDER => GetRandomBoulderParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_PUMPKIN => GetRandomPumpkinParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_BARREL => GetRandomBarrelParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_BIG_BOULDER => GetRandomBigBoulderParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_CHICKEN => GetRandomChickenParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EV_EXPLOSION_PARTICLE_ICEROCK => GetRandomIceRockParticleData(), 
			EXPLOSION_PARTICLE_TYPE.EV_EXPLOSION_PARTICLE_WATER => GetRandomWaterParticleData(), 
			_ => null, 
		};
	}

	public static ExplosionParticleData GetBarrelParticleData(BARREL_PIECE_TYPE type)
	{
		return m_BarrelParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomBarrelParticleData()
	{
		int type = Game1.Rnd.Next(0, 3);
		return GetBarrelParticleData((BARREL_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetBigBoulderParticleData(BIG_BOULDER_PIECE_TYPE type)
	{
		return m_BigBoulderParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomBigBoulderParticleData()
	{
		int type = Game1.Rnd.Next(0, 4);
		return GetBigBoulderParticleData((BIG_BOULDER_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetBoulderParticleData(BOULDER_PIECE_TYPE type)
	{
		return m_BoulderParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomBoulderParticleData()
	{
		int type = Game1.Rnd.Next(0, 6);
		return GetBoulderParticleData((BOULDER_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetChickenParticleData(CHICKEN_PIECE_TYPE type)
	{
		return m_ChickenParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomChickenParticleData()
	{
		int type = Game1.Rnd.Next(0, 1);
		return GetChickenParticleData((CHICKEN_PIECE_TYPE)type);
	}

	public static ExplosionParticleData GetPumpkinParticleData(PUMPKIN_PIECE_TYPE type)
	{
		return m_PumpkinParticleDataList[(int)type];
	}

	private static ExplosionParticleData GetRandomPumpkinParticleData()
	{
		int type = Game1.Rnd.Next(0, 4);
		return GetPumpkinParticleData((PUMPKIN_PIECE_TYPE)type);
	}
}
