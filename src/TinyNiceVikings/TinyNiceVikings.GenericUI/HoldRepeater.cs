namespace TinyNiceVikings.GenericUI;

internal class HoldRepeater
{
	private float Timer;

	private int Incs;

	public bool UpdateHoldRepeater(bool IsHeld, float DeltaTime)
	{
		bool result = false;
		if (!IsHeld)
		{
			Timer = 0f;
			Incs = 0;
		}
		else
		{
			Timer -= DeltaTime;
			if (Timer < 0f)
			{
				Incs++;
				if (Incs < 3)
				{
					Timer = 0.22f;
				}
				else
				{
					Timer = 0.1f;
				}
				result = true;
			}
		}
		return result;
	}
}
