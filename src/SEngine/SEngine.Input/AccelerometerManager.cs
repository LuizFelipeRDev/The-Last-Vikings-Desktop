using System;
using Microsoft.Xna.Framework;

namespace SEngine.Input;

/// <summary>
/// Desktop port of the accelerometer manager. There is no accelerometer on
/// desktop, so the sensor is reported as unsupported; the keyboard-driven
/// tilt simulation (used by some mini-games) is kept functional.
/// </summary>
public class AccelerometerManager
{
	public delegate void AccelerometerReadingChangedCallback(Vector3 _reading);

	private AccelerometerReadingChangedCallback m_onAccelReadingChanged;

	private Vector3 m_lastAccelReading;

	private bool m_isActive;

	private bool m_isSupported;

	public float m_windowsTiltSimulationSpeed = 20f;

	public float m_windowsTiltSimulationClampMin = -1f;

	public float m_windowsTiltSimulationClampMax = 1f;

	public bool IsSupported => m_isSupported;

	public bool IsActive
	{
		get
		{
			if (!m_isSupported)
			{
				return false;
			}
			return m_isActive;
		}
	}

	public Vector3 LastAccelReading => m_lastAccelReading;

	public void Init()
	{
		m_isSupported = false;
		m_isActive = false;
	}

	public void ResetSimulateTilt()
	{
		m_lastAccelReading = Vector3.Zero;
	}

	private void SimulateTiltLeft(float _speed, float _dt)
	{
		if (m_lastAccelReading.Y > 0f)
		{
			m_lastAccelReading.Y *= 1f - 1.8f * _dt;
		}
		m_lastAccelReading.Y -= _speed * _dt;
		if (m_lastAccelReading.Y < m_windowsTiltSimulationClampMin)
		{
			m_lastAccelReading.Y = m_windowsTiltSimulationClampMin;
		}
	}

	private void SimulateTiltRight(float _speed, float _dt)
	{
		if (m_lastAccelReading.Y < 0f)
		{
			m_lastAccelReading.Y *= 1f - 1.8f * _dt;
		}
		m_lastAccelReading.Y += _speed * _dt;
		if (m_lastAccelReading.Y > m_windowsTiltSimulationClampMax)
		{
			m_lastAccelReading.Y = m_windowsTiltSimulationClampMax;
		}
	}

	public void UpdateSimulateTilt(float _dt)
	{
		if (PC_KeyState.Left_Held)
		{
			SimulateTiltLeft(m_windowsTiltSimulationSpeed, _dt);
		}
		else if (PC_KeyState.Right_Held)
		{
			SimulateTiltRight(m_windowsTiltSimulationSpeed, _dt);
		}
	}

	public void AttachReadingChangedCallback(AccelerometerReadingChangedCallback _callback)
	{
		m_onAccelReadingChanged = _callback;
	}

	public void Start()
	{
		m_isActive = false;
	}

	public void Stop()
	{
		m_lastAccelReading = Vector3.Zero;
		m_isActive = false;
	}

	public void StopAndDispose()
	{
		m_isActive = false;
		m_lastAccelReading = Vector3.Zero;
	}
}
