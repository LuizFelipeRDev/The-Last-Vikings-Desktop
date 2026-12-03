namespace TinyNiceVikings.Utility;

internal class Timer
{
	private float m_Interval;

	private float m_CurrentTime;

	private bool m_Freeze;

	public float CurrentTime
	{
		get
		{
			return m_CurrentTime;
		}
		set
		{
			m_CurrentTime = value;
		}
	}

	public float Interval
	{
		get
		{
			return m_Interval;
		}
		set
		{
			m_Interval = value;
		}
	}

	public bool Freeze
	{
		get
		{
			return m_Freeze;
		}
		set
		{
			m_Freeze = value;
		}
	}

	public void InitializeTimer(float interval)
	{
		m_Freeze = false;
		m_Interval = interval;
		m_CurrentTime = 0f;
	}

	public void Reset()
	{
		m_CurrentTime = 0f;
		m_Interval = 0f;
	}

	public int Update(float deltaTime)
	{
		if (!m_Freeze)
		{
			m_CurrentTime += deltaTime;
			int result = (int)(m_CurrentTime / m_Interval);
			m_CurrentTime %= m_Interval;
			return result;
		}
		return 0;
	}
}
