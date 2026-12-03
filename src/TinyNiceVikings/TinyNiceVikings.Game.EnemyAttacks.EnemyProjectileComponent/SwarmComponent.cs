using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class SwarmComponent
{
	private List<SwarmObject> m_SwarmObjectList = new List<SwarmObject>();

	private const int m_MaxSwarmCount = 8;

	private GameObject m_ParentReference = null;

	private const float m_ScatterSpeed = 500f;

	private bool m_FlagForDeletion;

	public bool m_PreDraw = true;

	public bool m_Active = false;

	public bool FlagForDeletion
	{
		get
		{
			return m_FlagForDeletion;
		}
		set
		{
			m_FlagForDeletion = value;
		}
	}

	public void ScatterSwarm()
	{
		m_ParentReference = null;
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			m_SwarmObjectList[i].m_Velocity = UtilityFunction.GetVector2FromAngle(UtilityFunction.GetRandomFloatRange(0f, 360f)) * 500f;
			m_SwarmObjectList[i].SetAlpha(AlphaTargetOnly: true, 5f, 1f, 0f);
		}
	}

	public SwarmComponent()
	{
		for (int i = 0; i < 8; i++)
		{
			SwarmObject item = new SwarmObject();
			m_SwarmObjectList.Add(item);
		}
	}

	public void Initialize(GameObject gameObject, ObjectData _SwarmData)
	{
		m_PreDraw = false;
		m_ParentReference = gameObject;
		m_FlagForDeletion = false;
		m_Active = true;
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			m_SwarmObjectList[i].SetUpAnimation(_SwarmData.m_DrawRect, _SwarmData.m_AnimationFrameCount, StartOnRandomFrame: true, _SwarmData.m_MinAnimationFrameRate, _SwarmData.m_MaxAnimationFrameRate, Game1.Rnd);
			m_SwarmObjectList[i].scale = SceneData.PixelScale;
			m_SwarmObjectList[i].SetAllColours(1f, 1f, 1f);
			m_SwarmObjectList[i].fAlpha = (m_SwarmObjectList[i].fTargetAlpha = 1f);
			m_SwarmObjectList[i].vLocation = Vector2.Zero;
		}
	}

	public void Reset()
	{
		m_Active = false;
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			m_SwarmObjectList[i].Reset();
		}
	}

	public void SetScale(float scale)
	{
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			m_SwarmObjectList[i].scale = scale;
		}
	}

	public bool AllParticles_Inactive()
	{
		bool result = true;
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			if (m_SwarmObjectList[i].fAlpha > 0f)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void SetZDepth(float zDepth)
	{
		for (int i = 0; i < m_SwarmObjectList.Count; i++)
		{
			m_SwarmObjectList[i].SetZDepth(zDepth);
		}
	}

	public void UpdateSwarmComponent(float deltaTime)
	{
		if (!m_Active)
		{
			return;
		}
		if (!FlagForDeletion)
		{
			for (int i = 0; i < m_SwarmObjectList.Count; i++)
			{
				if (m_ParentReference != null)
				{
					m_SwarmObjectList[i].vLocation = m_ParentReference.vLocation;
				}
				m_SwarmObjectList[i].UpdateSwarmObject(deltaTime);
				if (m_SwarmObjectList[i].fAlpha == 0f && !FlagForDeletion)
				{
					FlagForDeletion = true;
				}
			}
		}
		for (int j = 0; j < m_SwarmObjectList.Count; j++)
		{
			m_SwarmObjectList[j].UpdateColours(deltaTime);
		}
	}

	public void DrawSwarmComponent(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (m_Active)
		{
			for (int i = 0; i < m_SwarmObjectList.Count; i++)
			{
				m_SwarmObjectList[i].DrawSwarmObject(spriteBatch, offset);
			}
		}
	}

	public void DrawSwarmComponent_WorldOffsetDistanceDraw(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (m_Active && !FlagForDeletion)
		{
			for (int i = 0; i < m_SwarmObjectList.Count; i++)
			{
				m_SwarmObjectList[i].WorldOffsetDistanceDraw(spriteBatch, AssetContainer.SpriteSheet2, CheckCull: false);
			}
		}
	}

	public void DrawSwarmComponent_WorldOffsetDraw(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (m_Active && !FlagForDeletion)
		{
			for (int i = 0; i < m_SwarmObjectList.Count; i++)
			{
				m_SwarmObjectList[i].WorldOffsetDraw(spriteBatch, AssetContainer.SpriteSheet2, m_SwarmObjectList[i].vLocation + offset, m_SwarmObjectList[i].scale, m_SwarmObjectList[i].Rotation);
			}
		}
	}
}
