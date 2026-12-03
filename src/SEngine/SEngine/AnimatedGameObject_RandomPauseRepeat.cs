using System;

namespace SEngine;

public class AnimatedGameObject_RandomPauseRepeat : AnimatedGameObject
{
	private float PauseTimeMinimum;

	private float PauseTimeMaximum;

	private int MinLoops;

	private int MaxLoops;

	private float TimeUnoitilRestart;

	private int LoopsUntilReset;

	private bool IsUsingSystem;

	public AnimatedGameObject_RandomPauseRepeat()
	{
		IsUsingSystem = false;
	}

	public void SetUpPauseSystem(float _PauseTimeMinimum, float _PauseTimeMaximum, int _MinLoops, int _MaxLoops, Random Rnd)
	{
		PauseTimeMinimum = _PauseTimeMinimum;
		PauseTimeMaximum = _PauseTimeMaximum;
		MinLoops = _MinLoops;
		MaxLoops = _MaxLoops;
		SetUpNewCycle(Rnd);
	}

	private void SetUpNewCycle(Random Rnd)
	{
		if (MinLoops != MaxLoops)
		{
			LoopsUntilReset = Rnd.Next(MinLoops, MaxLoops);
		}
		else
		{
			LoopsUntilReset = MinLoops;
		}
		TimeUnoitilRestart = Rnd.Next((int)(PauseTimeMinimum * 100f), (int)(PauseTimeMaximum * 100f));
		TimeUnoitilRestart *= 0.01f;
		IsUsingSystem = true;
		ForceToFrame(0);
	}

	public void UpdateAnimatedGameObject_RandomPauseRepeat(float DeltaTime, Random Rnd)
	{
		if (IsUsingSystem)
		{
			if (TimeUnoitilRestart > 0f)
			{
				TimeUnoitilRestart -= DeltaTime;
			}
			else if (UpdateAnimation(DeltaTime))
			{
				LoopsUntilReset--;
				if (LoopsUntilReset <= 0)
				{
					SetUpNewCycle(Rnd);
				}
			}
		}
		else
		{
			UpdateAnimation(DeltaTime);
		}
	}
}
