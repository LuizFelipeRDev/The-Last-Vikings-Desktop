namespace TinyNiceVikings.HudComponents;

internal class FlickerHandler
{
	private float fMaxDuration = 1f;

	private float fDuration = 0f;

	private float fElapsed = 0f;

	private float fInterval = 0f;

	private bool visible = false;

	private bool endVisiblity = false;

	public float progress = 0f;

	public bool Visible => visible;

	public bool IsRunning => fDuration > 0f;

	public FlickerHandler(bool initialVisibility = false)
	{
		visible = (endVisiblity = initialVisibility);
	}

	public void Flicker(float duration, float interval = 0.04f, bool _endVisibility = false)
	{
		float num;
		for (num = duration; num > duration; num -= interval)
		{
		}
		fMaxDuration = (fDuration = duration + num);
		fInterval = interval;
		fElapsed = 0f;
		endVisiblity = _endVisibility;
		visible = true;
	}

	public void Update(float DeltaTime)
	{
		fDuration -= DeltaTime;
		if (fDuration < 0f)
		{
			fDuration = 0f;
		}
		progress = (fMaxDuration - fDuration) / fMaxDuration;
		if (fDuration <= 0f)
		{
			visible = endVisiblity;
			return;
		}
		fElapsed += DeltaTime;
		if (fElapsed > fInterval)
		{
			visible = !visible;
			fElapsed -= fInterval;
		}
	}
}
