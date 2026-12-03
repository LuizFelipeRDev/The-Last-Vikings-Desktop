using System;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class PatternSecondaryEmiter
{
	private float Timer;

	private float TimerPerSpawn;

	private float MultiplierOnBaseTimePerSpawn;

	public PatternSecondaryEmiter(float _TimerPerSpawn, Random Rnd, float _multiplierOnBaseTimePerSpawn = 1f)
	{
		TimerPerSpawn = _TimerPerSpawn;
		MultiplierOnBaseTimePerSpawn = _multiplierOnBaseTimePerSpawn;
		Timer = 0f;
		Timer = MathStuff.getRandomFloat(0f, TimerPerSpawn, Rnd);
	}

	public bool UpdateSecondaryEmiter(float DeltaTime)
	{
		bool result = false;
		Timer -= DeltaTime;
		if (Timer <= 0f)
		{
			result = true;
			Timer = TimerPerSpawn;
			if (MultiplierOnBaseTimePerSpawn != 1f)
			{
				TimerPerSpawn *= MultiplierOnBaseTimePerSpawn;
			}
		}
		return result;
	}
}
