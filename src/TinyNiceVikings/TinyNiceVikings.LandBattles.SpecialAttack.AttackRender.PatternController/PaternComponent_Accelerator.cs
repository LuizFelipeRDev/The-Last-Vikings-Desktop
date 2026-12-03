namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class PaternComponent_Accelerator
{
	private float Speed;

	public float Acceleration;

	private bool AllowBounce;

	public float Direction;

	public PaternComponent_Accelerator(float StartingSpeed, float _Acceleration, float _Direction = 1f)
	{
		Acceleration = _Acceleration;
		Speed = StartingSpeed;
		Direction = _Direction;
	}

	public bool IsHeadingInThisDirection(bool IsGoingUpwards)
	{
		bool result = false;
		if (IsGoingUpwards)
		{
			if ((Acceleration > 0f && Direction > 0f) || (Acceleration < 0f && Direction < 0f) || (Acceleration == 0f && Direction > 0f))
			{
				result = true;
			}
		}
		else if ((Acceleration < 0f && Direction < 0f) || (Acceleration > 0f && Direction > 0f) || (Acceleration == 0f && Direction < 0f))
		{
			result = true;
		}
		return result;
	}

	public void FlipDirection(bool FlipToGoUpwardsIncrementally, bool HardFlip)
	{
		if (FlipToGoUpwardsIncrementally && Direction < 1f)
		{
			Direction = 1f;
			if (HardFlip && Speed < 0f)
			{
				Speed = 0f - Speed;
			}
		}
		else if (!FlipToGoUpwardsIncrementally && Direction > -1f)
		{
			Direction = -1f;
			if (Speed > 0f)
			{
				Speed = 0f - Speed;
			}
		}
	}

	public float UpdatePaternComponent_Accelerator(float DeltaTime)
	{
		bool flag = Speed >= 0f;
		Speed += DeltaTime * Acceleration * Direction;
		if (!AllowBounce)
		{
			if (flag && Speed < 0f)
			{
				Speed = 0f;
			}
			else if (!flag && Speed > 0f)
			{
				Speed = 0f;
			}
		}
		return Speed;
	}
}
