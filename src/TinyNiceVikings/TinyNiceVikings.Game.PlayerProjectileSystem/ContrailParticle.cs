using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ContrailParticle : GameObject
{
	private float m_AbsoluteLifeTime = 60f;

	private float m_CurrentLifeTime = 0f;

	private Vector2 m_VectorScale;

	private Texture2D m_Texture = AssetContainer.SpriteSheet;

	private Vector2 m_ScaleDownSpeed = Vector2.Zero;

	public ContrailParticle()
	{
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		bActive = false;
		m_VectorScale = new Vector2(24f, 2f);
	}

	public void SetContrailTexture(Texture2D texture)
	{
		m_Texture = texture;
	}

	public void SetContrailScale(Vector2 scaleVector)
	{
		m_VectorScale = scaleVector;
	}

	public void SetScaleDownSpeed(Vector2 scaleDownSpeed)
	{
		m_ScaleDownSpeed = scaleDownSpeed;
	}

	public bool SpawnContrailParticle(Vector2 spawnPosition, float rotation, float lifeTime = 1f)
	{
		if (!bActive)
		{
			m_CurrentLifeTime = lifeTime;
			Rotation = rotation;
			bActive = true;
			vLocation = spawnPosition;
			m_ScaleDownSpeed = Vector2.Zero;
			return true;
		}
		return false;
	}

	public void UpdateContrailParticle(float deltaTime)
	{
		if (bActive)
		{
			UpdateColours(deltaTime);
			m_VectorScale -= m_ScaleDownSpeed * deltaTime;
			if (m_CurrentLifeTime <= 0f)
			{
				bActive = false;
			}
			m_CurrentLifeTime -= deltaTime;
		}
	}

	public void DrawContrailParticle(SpriteBatch pointSpriteBatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointSpriteBatch, m_Texture, vLocation, m_VectorScale * SceneData.PixelScale, Rotation);
		}
	}
}
