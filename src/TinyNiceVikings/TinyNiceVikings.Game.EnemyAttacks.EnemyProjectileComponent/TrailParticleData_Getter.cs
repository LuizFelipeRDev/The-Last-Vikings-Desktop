using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class TrailParticleData_Getter
{
	private static TrailParticleData[] m_TrailParticleDataList = new TrailParticleData[1]
	{
		new TrailParticleData(new Vector4(1f, 1f, 1f, 0.5f), willScaleDown: false)
	};

	public static TrailParticleData GetTrailParticleData(TRAIL_PARTICLE_TYPE type)
	{
		return m_TrailParticleDataList[(int)type];
	}
}
