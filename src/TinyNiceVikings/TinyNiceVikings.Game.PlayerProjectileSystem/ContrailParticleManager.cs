using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ContrailParticleManager
{
	private int m_LastIndex = 0;

	private int m_MaxParticleCount = 1000;

	private ContrailParticle[] Particles;

	private static ContrailParticleManager m_Instance = new ContrailParticleManager(4096);

	public static ContrailParticleManager Singleton()
	{
		return m_Instance;
	}

	public int GetLastIndex()
	{
		return m_LastIndex;
	}

	public bool IsEmpty()
	{
		return m_LastIndex == 0;
	}

	public bool IsFull()
	{
		return m_LastIndex == m_MaxParticleCount;
	}

	public ContrailParticle SpawnContrailParticle(Vector2 position, float rotation, float lifeTime)
	{
		ContrailParticle result = null;
		if (m_LastIndex < m_MaxParticleCount)
		{
			Particles[m_LastIndex].SpawnContrailParticle(position, rotation, lifeTime);
			result = Particles[m_LastIndex];
			m_LastIndex++;
		}
		return result;
	}

	public bool DestroyContrailParticle(int index)
	{
		if (m_LastIndex > 0)
		{
			m_LastIndex--;
			UtilityFunction.Swap(ref Particles[index], ref Particles[m_LastIndex]);
			return true;
		}
		return false;
	}

	public ContrailParticleManager(int maxParticleCount)
	{
		Particles = new ContrailParticle[maxParticleCount];
		for (int i = 0; i < Particles.Length; i++)
		{
			Particles[i] = new ContrailParticle();
		}
		m_LastIndex = 0;
		m_MaxParticleCount = maxParticleCount;
	}

	public void UpdateContrailParticleManager(float deltaTime)
	{
		int num = 0;
		while (num < m_LastIndex)
		{
			Particles[num].UpdateContrailParticle(deltaTime);
			if (!Particles[num].bActive)
			{
				DestroyContrailParticle(num);
			}
			else
			{
				num++;
			}
		}
	}

	public void DrawContrailParticleManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < m_LastIndex; i++)
		{
			Particles[i].DrawContrailParticle(pointspritebatch);
		}
	}
}
