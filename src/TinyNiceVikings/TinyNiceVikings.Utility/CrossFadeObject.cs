using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Utility;

internal class CrossFadeObject
{
	private enum CROSSFADE_STATE
	{
		FADE_OUT_ONE_FADE_IN_TWO,
		FADE_OUT_TWO_FADE_IN_ONE,
		FADE_BOTH_OUT
	}

	public AnimatedGameObject m_AnimatedGameObject1;

	public AnimatedGameObject m_AnimatedGameObject2;

	private int m_CurrentState;

	private float m_FadeTime;

	public Vector2 Location
	{
		get
		{
			return m_AnimatedGameObject1.vLocation;
		}
		set
		{
			m_AnimatedGameObject1.vLocation = (m_AnimatedGameObject2.vLocation = value);
		}
	}

	public CrossFadeObject()
	{
		m_FadeTime = -1f;
		m_CurrentState = 0;
	}

	public void LoadCrossFadeObject(AnimatedGameObject _Object1, AnimatedGameObject _Object2)
	{
		m_AnimatedGameObject1 = _Object1;
		m_AnimatedGameObject2 = _Object2;
		ResetAlpha();
		m_CurrentState = 0;
	}

	public void ResetAlpha()
	{
		if (m_AnimatedGameObject1 != null && m_AnimatedGameObject2 != null)
		{
			m_AnimatedGameObject1.fAlpha = (m_AnimatedGameObject1.fTargetAlpha = 0f);
			m_AnimatedGameObject2.fAlpha = (m_AnimatedGameObject2.fTargetAlpha = 0f);
			m_AnimatedGameObject1.SetAlpha(AlphaTargetOnly: false, m_FadeTime, 0f, 1f);
			return;
		}
		throw new Exception("YOU DIDN'T EVEN LOAD THE OBJECTS");
	}

	public void StartCrossFading(float _FadeTime)
	{
		m_FadeTime = _FadeTime;
	}

	public void StopCrossFading()
	{
		m_FadeTime = -1f;
	}

	public void StartFadingBothOut()
	{
		m_CurrentState = 2;
		m_AnimatedGameObject1.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 1f, 0f);
		m_AnimatedGameObject2.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 1f, 0f);
	}

	private void Handle_FadeOutOneFadeInTwo(float _DeltaTime)
	{
		if (m_AnimatedGameObject1.fAlpha >= 1f && m_AnimatedGameObject2.fAlpha <= 0f)
		{
			m_CurrentState = 1;
			m_AnimatedGameObject1.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 1f, 0f);
			m_AnimatedGameObject2.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 0f, 1f);
		}
	}

	private void Handle_FadeOutTwoFadeInOne(float _DeltaTime)
	{
		if (m_AnimatedGameObject1.fAlpha <= 0f && m_AnimatedGameObject2.fAlpha >= 1f)
		{
			m_CurrentState = 0;
			m_AnimatedGameObject1.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 0f, 1f);
			m_AnimatedGameObject2.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 1f, 0f);
		}
	}

	public void UpdateCrossFadeObject(float _DeltaTime)
	{
		if (m_FadeTime > 0f)
		{
			if (m_CurrentState == 0)
			{
				Handle_FadeOutOneFadeInTwo(_DeltaTime);
			}
			else if (m_CurrentState == 1)
			{
				Handle_FadeOutTwoFadeInOne(_DeltaTime);
			}
			else if (m_CurrentState != 2)
			{
				throw new Exception("IMPOSSIBLE!! YOU HAVE CORRUPTED THE INTEGER, m_CurrentState SOMEHOW");
			}
			m_AnimatedGameObject1.UpdateAnimation(_DeltaTime);
			m_AnimatedGameObject2.UpdateAnimation(_DeltaTime);
			m_AnimatedGameObject1.UpdateColours(_DeltaTime);
			m_AnimatedGameObject2.UpdateColours(_DeltaTime);
		}
	}

	public void DrawCrossFadeObject(SpriteBatch _SpriteBatch, Vector2 _Offset)
	{
		if (m_AnimatedGameObject1 != null)
		{
			m_AnimatedGameObject1.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_AnimatedGameObject1.vLocation + _Offset, m_AnimatedGameObject1.scale, m_AnimatedGameObject1.Rotation);
		}
		if (m_AnimatedGameObject2 != null)
		{
			m_AnimatedGameObject2.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_AnimatedGameObject1.vLocation + _Offset, m_AnimatedGameObject2.scale, m_AnimatedGameObject2.Rotation);
		}
	}
}
