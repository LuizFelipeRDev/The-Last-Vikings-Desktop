using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class ParticleSystem
{
	public class Particle
	{
		public GameObject gameObject;

		public Vector2 vScale;

		public Vector4 color;

		public Vector2 accumForces;

		public float lifeTimeRemaining;

		public float incrementOfScaleXPerSec;

		public float incrementOfScaleYPerSec;

		public float incrementOfRotationPerSec;

		private float LifeTimerSaftetyOverride;

		public OnPostUpdateParticle postUpdateFunc;

		public Particle()
		{
			gameObject = new GameObject();
			vScale = Vector2.Zero;
			color = Vector4.Zero;
			accumForces = Vector2.Zero;
			lifeTimeRemaining = 0f;
			incrementOfScaleXPerSec = 0f;
			incrementOfScaleYPerSec = 0f;
			incrementOfRotationPerSec = 0f;
			postUpdateFunc = null;
		}
	}

	public delegate bool OnPostUpdateParticle(Particle _particle);

	public Random RNG = Game1.Rnd;

	public Vector2 vInitialScale = new Vector2(2f * Sengine.ScreenRationReductionMultiplier.Y, 2f);

	public Tuple<float, float> scaleVarianceX = Tuple.Create(0f, 0f);

	public Tuple<float, float> scaleVarianceY = Tuple.Create(0f, 0f);

	public float velocityModifierByScaleX = 0f;

	public float velocityModifierByScaleY = 0f;

	public float incrementOfScaleXPerSec = 0f;

	public float incrementOfScaleYPerSec = 0f;

	public Tuple<float, float> incrementOfScaleXPerSecVariance = Tuple.Create(0f, 0f);

	public Tuple<float, float> incrementOfScaleYPerSecVariance = Tuple.Create(0f, 0f);

	public float rotation = 0f;

	public Tuple<float, float> incrementOfRotationPerSecVariance = Tuple.Create(0f, 0f);

	public float incrementOfRotationPerSec = 0f;

	public Tuple<float, float> rotationVariance = Tuple.Create(0f, 0f);

	public Vector2 origin = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - 200f, -200f);

	public Vector2 emissionDirection = new Vector2(0f, -1f);

	public Tuple<float, float> emissionDirectionXVariance = Tuple.Create(-0.3f, 0.3f);

	public Tuple<float, float> emissionDirectionYVariance = Tuple.Create(-0.1f, 0.1f);

	public float emissionForceMagnitude = 32f;

	public Tuple<float, float> emissionForceMagnitudeVariance = Tuple.Create(-12f, 12f);

	public float emissionInterval = 0f;

	public int emissionRate = 24;

	public Tuple<int, int> emissionRateVariance = Tuple.Create(-8, 8);

	public float gravityMultiplier = 0.1f;

	public Vector2 gravityDirectionNormalized = new Vector2(0f, 1f);

	public float lifetime = 0.5f;

	private Vector2 m_DrawOrigin = Vector2.Zero;

	public OnPostUpdateParticle postUpdateParticleFunc = null;

	private int m_colorRampIndexCache = 0;

	private List<Tuple<Vector4, float>> m_colorRamp;

	private List<Particle> m_particles;

	private Queue<int> m_freeIndexes;

	private float m_emissionTimeElasped = 0f;

	private List<Tuple<float, Rectangle>> m_drawRectProbabilityRamp;

	public Rectangle drawRect
	{
		get
		{
			if (m_drawRectProbabilityRamp.Count == 0)
			{
				return new Rectangle(1, 1, 1, 1);
			}
			return m_drawRectProbabilityRamp[0].Item2;
		}
		set
		{
			m_drawRectProbabilityRamp.Clear();
			m_drawRectProbabilityRamp.Add(Tuple.Create(1f, value));
		}
	}

	public float scale
	{
		get
		{
			return vInitialScale.Y;
		}
		set
		{
			vInitialScale = new Vector2(value, value);
		}
	}

	public Tuple<float, float> scaleVariance
	{
		get
		{
			return scaleVarianceY;
		}
		set
		{
			scaleVarianceX = value;
			scaleVarianceY = value;
		}
	}

	public float velocityModifierByScale
	{
		get
		{
			return velocityModifierByScaleY;
		}
		set
		{
			velocityModifierByScaleX = value;
			velocityModifierByScaleY = value;
		}
	}

	public float incrementOfScalePerSec
	{
		get
		{
			return incrementOfScaleYPerSec;
		}
		set
		{
			incrementOfScaleXPerSec = value;
			incrementOfScaleYPerSec = value;
		}
	}

	public Tuple<float, float> incrementOfScalePerSecVariance
	{
		get
		{
			return incrementOfScaleYPerSecVariance;
		}
		set
		{
			incrementOfScaleXPerSecVariance = value;
			incrementOfScaleYPerSecVariance = value;
		}
	}

	public int FreeParticlesCount => m_freeIndexes.Count;

	public int MaxCapacity => m_particles.Count;

	public List<Particle> Particles => m_particles;

	public void ClearProbabilityRamp()
	{
		m_drawRectProbabilityRamp.Clear();
	}

	public static void Shuffle<T>(IList<T> list, Random rnd)
	{
		for (int i = 0; i < list.Count; i++)
		{
			Swap(list, i, rnd.Next(i, list.Count));
		}
	}

	public static void Swap<T>(IList<T> list, int i, int j)
	{
		T value = list[i];
		list[i] = list[j];
		list[j] = value;
	}

	private float RandomFloatRange(float _min, float _max)
	{
		return _min + (float)RNG.NextDouble() * (_max - _min);
	}

	public void SetDrawOrigin(Vector2 drawOrigin)
	{
		m_DrawOrigin = drawOrigin;
	}

	public void SetDrawOriginNormalize(Vector2 normalizedDrawOrigin)
	{
		m_DrawOrigin = new Vector2(normalizedDrawOrigin.X * (float)drawRect.Width, normalizedDrawOrigin.Y * (float)drawRect.Height);
	}

	public void AddTargetColorAtLifeTime(Vector4 _targetColor, float _targetLifeTime)
	{
		m_colorRamp.Add(Tuple.Create(_targetColor, _targetLifeTime));
	}

	public void ModifyTargetColor(int _index, Vector4 _targetColor, float _targetLifeTime)
	{
		m_colorRamp[_index] = Tuple.Create(_targetColor, _targetLifeTime);
	}

	public Vector4 GetTargetColorAt(int _index)
	{
		return m_colorRamp[_index].Item1;
	}

	public float GetTargetColorTimeAt(int _index)
	{
		return m_colorRamp[_index].Item2;
	}

	private Tuple<Vector4, float> GetTargetColorAndLifeTimeAt(int _index)
	{
		return m_colorRamp[_index];
	}

	public Vector4 PickColor(float _lifeTimeRemaining)
	{
		float num = lifetime - _lifeTimeRemaining;
		Vector4 zero = Vector4.Zero;
		for (int i = 0; i < m_colorRampIndexCache; i++)
		{
			Vector4 item = m_colorRamp[i].Item1;
			float item2 = m_colorRamp[i].Item2;
			Vector4 item3 = m_colorRamp[i + 1].Item1;
			float item4 = m_colorRamp[i + 1].Item2;
			if (num <= item4)
			{
				m_colorRampIndexCache = i;
				return item + (num - item2) / (item4 - item2) * (item3 - item);
			}
		}
		for (int j = m_colorRampIndexCache; j < m_colorRamp.Count - 1; j++)
		{
			Vector4 item = m_colorRamp[j].Item1;
			float item2 = m_colorRamp[j].Item2;
			Vector4 item3 = m_colorRamp[j + 1].Item1;
			float item4 = m_colorRamp[j + 1].Item2;
			if (item2 < num && num <= item4)
			{
				m_colorRampIndexCache = j;
				return item + (num - item2) / (item4 - item2) * (item3 - item);
			}
		}
		return zero;
	}

	public void DeclarePossibleDrawRect(float _probabilityUpperLimit, Rectangle _rect)
	{
		m_drawRectProbabilityRamp.Add(Tuple.Create(_probabilityUpperLimit, _rect));
	}

	private ParticleSystem()
	{
	}

	public ParticleSystem(int _maxNumParticles)
	{
		m_particles = new List<Particle>(_maxNumParticles);
		m_freeIndexes = new Queue<int>();
		m_colorRamp = new List<Tuple<Vector4, float>>();
		m_drawRectProbabilityRamp = new List<Tuple<float, Rectangle>>();
		for (int i = 0; i < _maxNumParticles; i++)
		{
			Particle particle = new Particle();
			particle.gameObject.DrawRect = drawRect;
			particle.vScale = new Vector2(vInitialScale.X + RandomFloatRange(scaleVarianceX.Item1, scaleVarianceX.Item2), vInitialScale.Y + RandomFloatRange(scaleVarianceY.Item1, scaleVarianceY.Item2));
			particle.gameObject.Rotation = rotation + RandomFloatRange(rotationVariance.Item1, rotationVariance.Item2);
			particle.gameObject.SetDrawOriginToCentre();
			particle.gameObject.bActive = false;
			particle.gameObject.fAlpha = 1f;
			particle.lifeTimeRemaining = lifetime;
			m_particles.Add(particle);
			m_freeIndexes.Enqueue(i);
		}
		gravityDirectionNormalized.Normalize();
	}

	public void Reset()
	{
		KillAllParticles();
		m_colorRamp.Clear();
		m_drawRectProbabilityRamp.Clear();
		m_DrawOrigin = Vector2.Zero;
		origin = Vector2.Zero;
		drawRect = new Rectangle(0, 0, 0, 0);
		emissionDirection = Vector2.Zero;
		emissionDirectionXVariance = Tuple.Create(0f, 0f);
		emissionDirectionYVariance = Tuple.Create(0f, 0f);
		emissionForceMagnitude = 0f;
		emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		emissionInterval = 1f;
		emissionRate = 0;
		emissionRateVariance = Tuple.Create(0, 0);
		gravityDirectionNormalized = Vector2.Zero;
		gravityMultiplier = 0f;
		lifetime = 0f;
		incrementOfScaleXPerSec = 0f;
		incrementOfScaleYPerSec = 0f;
		incrementOfScaleXPerSecVariance = Tuple.Create(0f, 0f);
		incrementOfScaleYPerSecVariance = Tuple.Create(0f, 0f);
		vInitialScale = Vector2.Zero;
		velocityModifierByScale = 0f;
		scaleVariance = Tuple.Create(0f, 0f);
		rotation = 0f;
		rotationVariance = Tuple.Create(0f, 0f);
		incrementOfRotationPerSec = 0f;
		incrementOfRotationPerSecVariance = Tuple.Create(0f, 0f);
	}

	private ParticleSystem(ParticleSystem _rhs)
	{
	}

	private void SpawnParticle(int _index)
	{
		m_particles[_index].gameObject.bActive = true;
		if (m_drawRectProbabilityRamp.Count == 0)
		{
			m_particles[_index].gameObject.DrawRect = drawRect;
		}
		else
		{
			float num = (float)RNG.NextDouble();
			for (int i = 0; i < m_drawRectProbabilityRamp.Count; i++)
			{
				if (num < m_drawRectProbabilityRamp[i].Item1)
				{
					m_particles[_index].gameObject.DrawRect = m_drawRectProbabilityRamp[i].Item2;
					break;
				}
			}
		}
		m_particles[_index].gameObject.DrawOrigin = m_DrawOrigin;
		m_particles[_index].vScale.X = vInitialScale.X + RandomFloatRange(scaleVarianceX.Item1, scaleVarianceX.Item2);
		m_particles[_index].vScale.Y = vInitialScale.Y + RandomFloatRange(scaleVarianceY.Item1, scaleVarianceY.Item2);
		m_particles[_index].gameObject.Rotation = rotation + RandomFloatRange(rotationVariance.Item1, rotationVariance.Item2);
		m_particles[_index].lifeTimeRemaining = lifetime;
		m_particles[_index].gameObject.fTargetRed = (m_particles[_index].gameObject.fRed = m_colorRamp.Last().Item1.X);
		m_particles[_index].gameObject.fTargetGreen = (m_particles[_index].gameObject.fGreen = m_colorRamp.Last().Item1.Y);
		m_particles[_index].gameObject.fTargetBlue = (m_particles[_index].gameObject.fBlue = m_colorRamp.Last().Item1.Z);
		m_particles[_index].gameObject.fTargetAlpha = (m_particles[_index].gameObject.fAlpha = m_colorRamp.Last().Item1.W);
		m_particles[_index].gameObject.vLocation = origin;
		float num2 = RandomFloatRange(emissionDirectionXVariance.Item1, emissionDirectionXVariance.Item2);
		float num3 = RandomFloatRange(emissionDirectionYVariance.Item1, emissionDirectionYVariance.Item2);
		m_particles[_index].accumForces = new Vector2(emissionDirection.X + num2, emissionDirection.Y + num3);
		m_particles[_index].accumForces.Normalize();
		m_particles[_index].accumForces *= emissionForceMagnitude + RandomFloatRange(emissionForceMagnitudeVariance.Item1, emissionForceMagnitudeVariance.Item2);
		m_particles[_index].incrementOfScaleXPerSec = incrementOfScaleXPerSec + RandomFloatRange(incrementOfScaleXPerSecVariance.Item1, incrementOfScaleXPerSecVariance.Item2);
		m_particles[_index].incrementOfScaleYPerSec = incrementOfScaleYPerSec + RandomFloatRange(incrementOfScaleYPerSecVariance.Item1, incrementOfScaleYPerSecVariance.Item2);
		m_particles[_index].incrementOfRotationPerSec = incrementOfRotationPerSec + RandomFloatRange(incrementOfRotationPerSecVariance.Item1, incrementOfRotationPerSecVariance.Item2);
		m_particles[_index].postUpdateFunc = postUpdateParticleFunc;
	}

	public void SetTimeElasped(float _rhs)
	{
		m_emissionTimeElasped = _rhs;
	}

	public void KillAllParticles()
	{
		m_freeIndexes.Clear();
		for (int i = 0; i < m_particles.Count; i++)
		{
			m_particles[i].gameObject.bActive = false;
			m_freeIndexes.Enqueue(i);
		}
	}

	public void OnUpdate(float _dt)
	{
		m_emissionTimeElasped += _dt;
		if (m_emissionTimeElasped > emissionInterval)
		{
			m_emissionTimeElasped = 0f;
			int num = emissionRate + RNG.Next(emissionRateVariance.Item1, emissionRateVariance.Item2);
			for (int i = 0; i < num; i++)
			{
				if (m_freeIndexes.Count != 0)
				{
					SpawnParticle(m_freeIndexes.Dequeue());
				}
			}
		}
		for (int j = 0; j < m_particles.Count; j++)
		{
			if (!m_particles[j].gameObject.bActive)
			{
				continue;
			}
			if (m_particles[j].lifeTimeRemaining < 0f || m_particles[j].vScale.X <= 0f || m_particles[j].vScale.Y <= 0f)
			{
				m_particles[j].gameObject.bActive = false;
				m_freeIndexes.Enqueue(j);
				continue;
			}
			m_particles[j].color = PickColor(m_particles[j].lifeTimeRemaining);
			m_particles[j].accumForces += gravityMultiplier * gravityDirectionNormalized * 9.81f * _dt;
			float num2 = 1f + velocityModifierByScaleX * m_particles[j].vScale.X;
			float num3 = 1f + velocityModifierByScaleY * m_particles[j].vScale.Y;
			m_particles[j].gameObject.vLocation.X += num2 * m_particles[j].accumForces.X * _dt;
			m_particles[j].gameObject.vLocation.Y += num3 * m_particles[j].accumForces.Y * _dt;
			m_particles[j].vScale.X += m_particles[j].incrementOfScaleXPerSec * _dt;
			m_particles[j].vScale.Y += m_particles[j].incrementOfScaleYPerSec * _dt;
			m_particles[j].gameObject.Rotation += m_particles[j].incrementOfRotationPerSec * _dt;
			m_particles[j].lifeTimeRemaining -= _dt;
			if (m_particles[j].postUpdateFunc != null && m_particles[j].postUpdateFunc(m_particles[j]))
			{
				m_particles[j].postUpdateFunc = null;
			}
		}
	}

	public void OnDrawInScreenSpace(SpriteBatch _targetSpriteBatch, Texture2D _spriteSheet)
	{
		for (int i = 0; i < m_particles.Count; i++)
		{
			if (m_particles[i].gameObject.bActive)
			{
				Vector2 vLocation = m_particles[i].gameObject.vLocation;
				if (!(vLocation.Y < 0f) && !(vLocation.Y > Sengine.ReferenceScreenRes.Y) && !(vLocation.X < 0f) && !(vLocation.X > Sengine.ReferenceScreenRes.X))
				{
					m_particles[i].gameObject.Draw(_targetSpriteBatch, _spriteSheet, m_particles[i].gameObject.vLocation, m_particles[i].vScale, m_particles[i].gameObject.Rotation, DrawInToRectangle: true, m_particles[i].gameObject.DrawRect, m_particles[i].color.W, new Color(m_particles[i].color.X, m_particles[i].color.Y, m_particles[i].color.Z, m_particles[i].color.W), m_particles[i].gameObject.DrawOrigin);
				}
			}
		}
	}

	public void OnDraw(SpriteBatch _targetSpriteBatch, Texture2D _spriteSheet)
	{
		OnDrawWithOffset(_targetSpriteBatch, _spriteSheet, Vector2.Zero);
	}

	public void OnDrawWithOffset(SpriteBatch _targetSpriteBatch, Texture2D _spriteSheet, Vector2 offset)
	{
		for (int i = 0; i < m_particles.Count; i++)
		{
			if (m_particles[i].gameObject.bActive)
			{
				Vector2 vector = UtilityFunction.WorldOffsetSpaceToScreenSpace(m_particles[i].gameObject.vLocation + offset);
				if (!(vector.Y + m_particles[i].vScale.Y * (float)m_particles[i].gameObject.DrawRect.Height < 0f) && !(vector.Y - m_particles[i].vScale.Y * (float)m_particles[i].gameObject.DrawRect.Height > Sengine.ReferenceScreenRes.Y) && !(vector.X + m_particles[i].vScale.X * (float)m_particles[i].gameObject.DrawRect.Width < 0f) && !(vector.X - m_particles[i].vScale.X * (float)m_particles[i].gameObject.DrawRect.Width > Sengine.ReferenceScreenRes.X))
				{
					m_particles[i].gameObject.WorldOffsetDraw(_targetSpriteBatch, _spriteSheet, m_particles[i].gameObject.vLocation + offset, m_particles[i].vScale, m_particles[i].gameObject.Rotation, m_particles[i].gameObject.DrawRect, m_particles[i].color.W, new Color(m_particles[i].color.X, m_particles[i].color.Y, m_particles[i].color.Z, m_particles[i].color.W), m_particles[i].vScale.Y, ScaleVector: true);
				}
			}
		}
	}
}
