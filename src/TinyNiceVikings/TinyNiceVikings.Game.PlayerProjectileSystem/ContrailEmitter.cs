using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ContrailEmitter
{
	private float m_EmissionRate = 60f;

	private float m_LeftOverSpawnAmount;

	private Vector2 m_ScaleVector;

	private Rectangle m_DrawRect = Game1.WHitePixelRect;

	private Texture2D m_Texture = AssetContainer.SpriteSheet;

	private Vector4 m_Color;

	private float m_ParticleLifeTime = 0.5f;

	private bool m_ParticleWillFadeOut;

	private bool m_ParticleWillScaleDown;

	private Vector2 m_ParticleDrawOriginOffset = Vector2.Zero;

	public void SetUpDrawRect(Rectangle _DrawRect)
	{
		m_DrawRect = _DrawRect;
	}

	public void SetUpTexture(Texture2D _Texture)
	{
		m_Texture = _Texture;
	}

	public void SetEmitterDrawRect(Rectangle rect)
	{
		m_DrawRect = rect;
	}

	public void SetEmitterTexture(Texture2D texture)
	{
		m_Texture = texture;
	}

	public void SetParticleDrawOriginOffset(Vector2 offset)
	{
		m_ParticleDrawOriginOffset = offset;
	}

	public void LoadContrailEmitterData(ContrailEmitterData data)
	{
		m_Color = data.m_TrailColor;
		m_EmissionRate = data.m_EmissionRate;
		m_ScaleVector = data.m_ScaleVector;
		m_DrawRect = data.m_DrawRect;
		m_Texture = data.m_Texture;
		m_ParticleLifeTime = data.m_ParticleLifeTime;
		m_ParticleWillFadeOut = data.m_ParticleWillFadeOut;
		m_ParticleWillScaleDown = data.m_ParticleWillScaleDown;
	}

	public void UpdateContrailEmitter(float deltaTime, Vector2 spawnLocation, float rotation)
	{
		float num = m_EmissionRate * deltaTime;
		m_LeftOverSpawnAmount += num % 1f;
		if (m_LeftOverSpawnAmount > 1f)
		{
			num += m_LeftOverSpawnAmount;
			m_LeftOverSpawnAmount = 0f;
		}
		for (int i = 0; i < (int)num; i++)
		{
			ContrailParticle contrailParticle = ContrailParticleManager.Singleton().SpawnContrailParticle(spawnLocation, rotation, m_ParticleLifeTime);
			contrailParticle.SetColours(TargetColoursOnly: false, 0f, m_Color.X, m_Color.Y, m_Color.Z, m_Color.X, m_Color.Y, m_Color.Z);
			contrailParticle.SetContrailScale(m_ScaleVector);
			contrailParticle.DrawRect = m_DrawRect;
			contrailParticle.SetDrawOriginToCentre();
			contrailParticle.DrawOrigin += m_ParticleDrawOriginOffset;
			contrailParticle.SetContrailTexture(m_Texture);
			if (m_ParticleWillFadeOut)
			{
				contrailParticle.SetAlpha(AlphaTargetOnly: false, m_ParticleLifeTime, m_Color.W, 0f);
			}
			if (m_ParticleWillScaleDown)
			{
				contrailParticle.SetScaleDownSpeed(m_ScaleVector / m_ParticleLifeTime);
			}
		}
	}
}
