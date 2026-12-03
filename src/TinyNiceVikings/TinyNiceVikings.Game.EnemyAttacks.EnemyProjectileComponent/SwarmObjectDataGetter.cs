using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class SwarmObjectDataGetter
{
	private static Dictionary<SWARM_OBJECT_TYPE, ObjectData> m_SwarmObjectList = new Dictionary<SWARM_OBJECT_TYPE, ObjectData> { 
	{
		SWARM_OBJECT_TYPE.BEE,
		new ObjectData(new Rectangle(256, 431, 2, 1), Color.White.ToVector4(), 1, 0.1f, 0.1f, AssetContainer.SpriteSheet2)
	} };

	public static ObjectData GetSwarmObjectData(SWARM_OBJECT_TYPE _Type)
	{
		if (m_SwarmObjectList.ContainsKey(_Type))
		{
			return m_SwarmObjectList[_Type];
		}
		return m_SwarmObjectList[SWARM_OBJECT_TYPE.BEE];
	}
}
