using TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

namespace TinyNiceVikings.BeachBattle.BarricadeTargetGame;

internal class TargetGameTargetController
{
	private float Timer;

	private static float DefaultTime = 2.5f;

	public TargetGameTargetController()
	{
		Timer = 0f;
	}

	public CriticalType HitTarget(bool IsFirstTarget)
	{
		CriticalType result = CriticalType.NoCritical;
		float num = BarricadeTargetGameManager.Critical / 1000f;
		if (num > 1f)
		{
			num = 1f + (num - 0.1f);
		}
		if (num <= 0f)
		{
			num = 0f;
		}
		if (Timer < DefaultTime * 0.07f * num)
		{
			result = CriticalType.HeroSpecial_MassiveDamage;
		}
		else if (Timer < DefaultTime * 0.2f * num)
		{
			result = CriticalType.PerfectCritical;
		}
		else if (Timer < DefaultTime * 0.3f * num)
		{
			result = CriticalType.GreatCritical;
		}
		else if (Timer < DefaultTime * 0.45f * num)
		{
			result = CriticalType.MediumCritical;
		}
		return result;
	}

	public void UpdateTargetGameTargetController(float DeltaTime, bool IsActive, bool iSFirst, out bool Miss, bool HasBeenTapped)
	{
		Miss = false;
		if (!HasBeenTapped)
		{
			if (IsActive)
			{
				Timer += DeltaTime;
			}
			if (!iSFirst && Timer > DefaultTime)
			{
				Miss = true;
			}
		}
	}
}
