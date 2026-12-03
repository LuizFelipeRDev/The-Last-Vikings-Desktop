using System;

namespace SEngine.Objects;

public class FlashingAlpha
{
	public static GameObject Slow;

	public static GameObject Medium;

	public static GameObject Fast;

	public static float MediumSin;

	private static float MediumSinTimer;

	public static void InitializeFlashing()
	{
		Slow = new GameObject();
		Medium = new GameObject();
		Fast = new GameObject();
	}

	public static float GetUpwardsPulseMedium()
	{
		if (Medium.fTargetAlpha == 0f)
		{
			return 0.5f + (1f - Medium.fAlpha) * 0.5f;
		}
		return Medium.fAlpha * 0.5f;
	}

	public static float GetHalvedMediumAlpha()
	{
		return 0.5f + Medium.fAlpha * 0.5f;
	}

	public static void updateFlashingApha(float DeltaTime)
	{
		MediumSinTimer += DeltaTime * 4f;
		MediumSin = ((float)Math.Sin(MediumSinTimer) + 1f) * 0.5f;
		Slow.AlphaCycle(1.5f, 1f, 0f);
		Medium.AlphaCycle(0.5f, 1f, 0f);
		Fast.AlphaCycle(0.1f, 1f, 0f);
		Slow.UpdateColours(DeltaTime);
		Medium.UpdateColours(DeltaTime);
		Fast.UpdateColours(DeltaTime);
	}
}
