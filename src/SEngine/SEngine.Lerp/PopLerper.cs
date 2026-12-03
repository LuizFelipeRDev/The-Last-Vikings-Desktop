namespace SEngine.Lerp;

public class PopLerper
{
	public delegate void OnReachedEndThisFrame();

	private float m_initialValue;

	private float m_currentValue;

	private float m_targetValue;

	public float m_peakValue;

	private float m_endValue;

	private float m_lerpFactor;

	private float m_lerpFactorTowardEnd;

	private float m_lerpMultiplier;

	private float m_delay;

	private bool m_hasReachedPeakValue;

	private bool m_completed;

	private float m_delayTimeElapsed;

	private bool m_isPeakValueLessThanInitial;

	private OnReachedEndThisFrame m_onReachedEndThisFrame;

	private float Delay;

	public bool IsPeakValueLessThanInitial => m_isPeakValueLessThanInitial;

	public float CurrentValue => m_currentValue;

	public float PeakValue => m_peakValue;

	public float TargetValue => m_targetValue;

	public bool HasCompleted => m_completed;

	public float LerpMultiplier
	{
		get
		{
			return m_lerpMultiplier;
		}
		set
		{
			m_lerpMultiplier = value;
		}
	}

	private PopLerper()
	{
	}

	public PopLerper(float _startingValue = 0f, float _peakValue = 1.5f, float _endValue = 1f, float _lerpFactorTowardPeak = 0.4f, float _lerpFactorTowardEnd = 0.2f, float _delay = 0f, OnReachedEndThisFrame _onReachedEndThisFrame = null)
	{
		m_lerpMultiplier = 4f;
		Init(_startingValue, _peakValue, _endValue, _lerpFactorTowardPeak, _lerpFactorTowardEnd, _delay, _onReachedEndThisFrame);
	}

	public void Init(float _startingValue, float _peakValue, float _endValue, float _lerpFactorTowardPeak, float _lerpFactorTowardEnd, float _delay, OnReachedEndThisFrame _onReachedEndThisFrame = null)
	{
		m_initialValue = _startingValue;
		m_currentValue = _startingValue;
		m_targetValue = (m_peakValue = _peakValue);
		m_endValue = _endValue;
		m_lerpFactor = _lerpFactorTowardPeak;
		m_lerpFactorTowardEnd = _lerpFactorTowardEnd;
		m_delay = _delay;
		m_delayTimeElapsed = 0f;
		m_hasReachedPeakValue = false;
		m_completed = false;
		m_isPeakValueLessThanInitial = m_peakValue < m_initialValue;
		m_onReachedEndThisFrame = _onReachedEndThisFrame;
	}

	private void ConsumeOnReachedEndThisFrameCallback()
	{
		OnReachedEndThisFrame onReachedEndThisFrame = m_onReachedEndThisFrame;
		if (onReachedEndThisFrame != null)
		{
			onReachedEndThisFrame();
			m_onReachedEndThisFrame = null;
		}
	}

	public void SetDelay(float _Delay)
	{
		Delay = _Delay;
	}

	public void SetComplete()
	{
		m_completed = true;
		m_currentValue = m_endValue;
	}

	public POPLERPER_STATUS OnUpdate(float DeltaTime)
	{
		if (Delay > 0f)
		{
			Delay -= DeltaTime;
			return POPLERPER_STATUS.DELAYED;
		}
		if (DeltaTime <= 0f)
		{
			return POPLERPER_STATUS.DELAYED;
		}
		m_delayTimeElapsed += DeltaTime;
		if (m_delayTimeElapsed < m_delay)
		{
			return POPLERPER_STATUS.DELAYED;
		}
		if (m_completed)
		{
			return POPLERPER_STATUS.COMPLETED;
		}
		POPLERPER_STATUS result = ((!m_hasReachedPeakValue) ? POPLERPER_STATUS.LERPING_TOWARD_PEAK : POPLERPER_STATUS.LERPING_TOWARD_END);
		float num = (m_targetValue - m_currentValue) * m_lerpFactor * (DeltaTime * 60f);
		float num2 = DeltaTime * m_lerpMultiplier;
		num += ((m_targetValue > m_currentValue) ? (num2 * m_lerpFactor) : ((0f - num2) * m_lerpFactor));
		m_currentValue += num;
		if (m_hasReachedPeakValue)
		{
			if (m_lerpFactor != 0f)
			{
				if (num > 0f)
				{
					if (m_currentValue > m_endValue)
					{
						m_currentValue = m_endValue;
						if (!m_completed)
						{
							m_completed = true;
							result = POPLERPER_STATUS.REACHED_END_THIS_FRAME;
							ConsumeOnReachedEndThisFrameCallback();
						}
					}
				}
				else if (m_currentValue < m_endValue)
				{
					m_currentValue = m_endValue;
					if (!m_completed)
					{
						m_completed = true;
						result = POPLERPER_STATUS.REACHED_END_THIS_FRAME;
						ConsumeOnReachedEndThisFrameCallback();
					}
				}
			}
		}
		else if (m_isPeakValueLessThanInitial)
		{
			if (m_currentValue <= m_peakValue)
			{
				m_hasReachedPeakValue = true;
				m_currentValue = m_peakValue;
				m_targetValue = m_endValue;
				m_lerpFactor = m_lerpFactorTowardEnd;
				result = POPLERPER_STATUS.REACHED_PEAK_THIS_FRAME;
			}
		}
		else if (m_currentValue >= m_peakValue)
		{
			m_hasReachedPeakValue = true;
			m_currentValue = m_peakValue;
			m_targetValue = m_endValue;
			m_lerpFactor = m_lerpFactorTowardEnd;
			result = POPLERPER_STATUS.REACHED_PEAK_THIS_FRAME;
		}
		return result;
	}
}
