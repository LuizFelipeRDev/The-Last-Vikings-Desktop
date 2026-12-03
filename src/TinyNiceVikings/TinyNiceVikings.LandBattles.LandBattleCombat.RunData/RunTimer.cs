using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.LandBattleCombat.RunData;

internal class RunTimer
{
	public float ThisRunTimeERemaining;

	public float ExpectedTotalRunTime;

	public bool BarIsActive;

	private float ExtraTimer;

	public RunTimer()
	{
		BarIsActive = false;
	}

	public void StartRun(bool IsResume)
	{
		BarIsActive = false;
		ExtraTimer = 0.5f;
		if (IsResume)
		{
			ExtraTimer = 0.1f;
		}
		ExpectedTotalRunTime = 8f;
		ThisRunTimeERemaining = ExpectedTotalRunTime;
	}

	public bool UpdateRunTimer(float DeltaTime, out bool BringOnBarNow)
	{
		bool result = false;
		BringOnBarNow = false;
		if (!BarIsActive && ExtraTimer > 0f)
		{
			ExtraTimer -= DeltaTime;
			if (ExtraTimer <= 0f)
			{
				BringOnBarNow = true;
				BarIsActive = true;
			}
		}
		if (BarIsActive && !landBattkleTutorialManager.BlockRunTimer_ForEndlessnessForTutorial)
		{
			ThisRunTimeERemaining -= DeltaTime;
			if (ThisRunTimeERemaining <= 0f)
			{
				BarIsActive = false;
				result = true;
			}
		}
		return result;
	}
}
