using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class EnemyVehicleData_Getter
{
	private static Dictionary<ENEMY_VEHICLE_BODY_TYPE, ObjectData> m_EnemyVehicleBodyDataMap = new Dictionary<ENEMY_VEHICLE_BODY_TYPE, ObjectData>
	{
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_GLIDING,
			new ObjectData(new Rectangle(919, 399, 52, 18), Color.White.ToVector4(), 2, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_HOVER,
			new ObjectData(new Rectangle(833, 418, 47, 43), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_GLIDING_JAW_FIRE,
			new ObjectData(new Rectangle(824, 399, 18, 17), Color.White.ToVector4(), 5, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_HOVER_JAW_FIRE,
			new ObjectData(new Rectangle(710, 399, 18, 18), Color.White.ToVector4(), 6, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_FLYBY,
			new ObjectData(new Rectangle(997, 204, 27, 9), Color.White.ToVector4(), 1, 0.05f, 0.05f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_DEATH,
			new ObjectData(new Rectangle(0, 157, 50, 45), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_GLIDING,
			new ObjectData(new Rectangle(789, 591, 85, 20), Color.White.ToVector4(), 2, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_HOVER,
			new ObjectData(new Rectangle(789, 536, 56, 54), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_GLIDING_JAW_FIRE,
			new ObjectData(new Rectangle(582, 418, 18, 17), Color.White.ToVector4(), 5, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_HOVER_JAW_FIRE,
			new ObjectData(new Rectangle(618, 377, 20, 21), Color.White.ToVector4(), 5, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_FLYBY,
			new ObjectData(new Rectangle(616, 355, 37, 9), Color.White.ToVector4(), 1, 0.05f, 0.05f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_DEATH,
			new ObjectData(new Rectangle(0, 614, 49, 76), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_MAIN,
			new ObjectData(new Rectangle(0, 157, 50, 45), Color.White.ToVector4(), 8, 0.06f, 0.06f, AssetContainer.SpriteSheet)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE,
			new ObjectData(new Rectangle(0, 279, 60, 75), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_APPEAR,
			new ObjectData(new Rectangle(0, 203, 60, 75), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_DISAPPEAR,
			new ObjectData(new Rectangle(0, 536, 57, 77), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_SWIPE,
			new ObjectData(new Rectangle(0, 462, 127, 73), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_DEATH,
			new ObjectData(new Rectangle(0, 355, 82, 74), Color.White.ToVector4(), 7, 0.15f, 0.15f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_GRIFFIN_FLY,
			new ObjectData(new Rectangle(675, 298, 40, 33), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_GRIFFIN_ROCK,
			new ObjectData(new Rectangle(880, 63, 15, 15), Color.White.ToVector4(), 1, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_GRIFFIN_PRE_ATTACK,
			new ObjectData(new Rectangle(796, 266, 21, 15), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_GRIFFIN_DEATH,
			new ObjectData(new Rectangle(677, 418, 38, 41), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_RUN,
			new ObjectData(new Rectangle(0, 726, 24, 22), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_DEATH,
			new ObjectData(new Rectangle(0, 749, 23, 26), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_PRE_ATTACK,
			new ObjectData(new Rectangle(140, 726, 17, 14), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_ATTACK_CHARGE,
			new ObjectData(new Rectangle(140, 741, 9, 11), Color.White.ToVector4(), 3, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_BUBBLES,
			new ObjectData(new Rectangle(385, 815, 41, 9), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_SHADOW_1,
			new ObjectData(new Rectangle(0, 691, 118, 34), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_SHADOW_2,
			new ObjectData(new Rectangle(119, 691, 118, 34), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE,
			new ObjectData(new Rectangle(0, 0, 240, 171), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.WhaleFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ATTACK,
			new ObjectData(new Rectangle(0, 0, 240, 171), Color.White.ToVector4(), 9, 0.1f, 0.1f, AssetContainer.WhaleFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ATTACK_FINISH,
			new ObjectData(new Rectangle(0, 350, 276, 172), Color.White.ToVector4(), 8, 0.1f, 0.1f, AssetContainer.WhaleFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ARMOR_START,
			new ObjectData(new Rectangle(0, 0, 228, 173), Color.White.ToVector4(), 9, 0.1f, 0.1f, AssetContainer.WhaleFrames2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT,
			new ObjectData(new Rectangle(0, 0, 245, 171), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.SerpentFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_RISE,
			new ObjectData(new Rectangle(0, 344, 159, 175), Color.White.ToVector4(), 9, 0.3f, 0.3f, AssetContainer.SerpentFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_DEATH,
			new ObjectData(new Rectangle(0, 0, 245, 171), Color.White.ToVector4(), 9, 0.3f, 0.3f, AssetContainer.WhaleFrames2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_MELEE,
			new ObjectData(new Rectangle(0, 0, 245, 171), Color.White.ToVector4(), 10, 0.2f, 0.2f, AssetContainer.SerpentFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_FAR,
			new ObjectData(new Rectangle(0, 977, 39, 47), Color.White.ToVector4(), 11, 0.2f, 0.2f, AssetContainer.SerpentFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_EXAMPLE_FLY,
			new ObjectData(new Rectangle(0, 0, 240, 171), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.WhaleFrames)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_EXAMPLE_DEATH,
			new ObjectData(new Rectangle(677, 418, 38, 41), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_FLY,
			new ObjectData(new Rectangle(270, 760, 45, 37), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_ROCK,
			new ObjectData(new Rectangle(454, 756, 22, 26), Color.White.ToVector4(), 1, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_PRE_ATTACK,
			new ObjectData(new Rectangle(212, 731, 28, 23), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_DEATH,
			new ObjectData(new Rectangle(370, 717, 45, 37), Color.White.ToVector4(), 6, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_GLIDING,
			new ObjectData(new Rectangle(646, 723, 67, 31), Color.White.ToVector4(), 3, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_HOVER,
			new ObjectData(new Rectangle(676, 662, 45, 44), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_GLIDING_JAW_FIRE,
			new ObjectData(new Rectangle(930, 716, 18, 17), Color.White.ToVector4(), 5, 0.05f, 0.05f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_HOVER_JAW_FIRE,
			new ObjectData(new Rectangle(676, 707, 18, 15), Color.White.ToVector4(), 6, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_FLYBY,
			new ObjectData(new Rectangle(328, 731, 31, 14), Color.White.ToVector4(), 1, 0.05f, 0.05f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_DEATH,
			new ObjectData(new Rectangle(546, 755, 45, 40), Color.White.ToVector4(), 4, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
		},
		{
			ENEMY_VEHICLE_BODY_TYPE.NONE,
			new ObjectData(new Rectangle(0, 0, 0, 0), Color.White.ToVector4(), 1, 0f, 0f, AssetContainer.SpriteSheet2)
		}
	};

	public static ObjectData GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE type)
	{
		if (m_EnemyVehicleBodyDataMap.ContainsKey(type))
		{
			return m_EnemyVehicleBodyDataMap[type];
		}
		return m_EnemyVehicleBodyDataMap[ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_RUN];
	}
}
