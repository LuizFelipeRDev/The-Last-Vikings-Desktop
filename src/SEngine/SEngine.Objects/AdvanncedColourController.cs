using Microsoft.Xna.Framework;

namespace SEngine.Objects;

public class AdvanncedColourController
{
	private float FullAlphaBlendTime;

	private float TimeSpendAgainstAlphaBlend;

	private float StartAlpha;

	private float EndAlpha;

	public void SetAllColours(Vector3 StartColours, Vector3 EndColours, float TimeForBlend)
	{
	}

	public void SetAlpha(float _AlphaAtStart, float AlphaAtEnd, float TimeForBlend)
	{
		StartAlpha = _AlphaAtStart;
		EndAlpha = AlphaAtEnd;
		FullAlphaBlendTime = TimeForBlend;
		TimeSpendAgainstAlphaBlend = 0f;
		if (TimeSpendAgainstAlphaBlend == FullAlphaBlendTime)
		{
			TimeSpendAgainstAlphaBlend = -0.1f;
		}
	}

	public void UpdateAdvanncedColourController(float DeltaTime, GameObject gameobjectforcolour)
	{
		if (!(TimeSpendAgainstAlphaBlend < FullAlphaBlendTime))
		{
			return;
		}
		if (TimeSpendAgainstAlphaBlend < 0f)
		{
			CommitAlpha(gameobjectforcolour);
			return;
		}
		TimeSpendAgainstAlphaBlend += DeltaTime;
		gameobjectforcolour.fAlpha = StartAlpha + SinCurves.GetEaseinAndOutCurveValue(TimeSpendAgainstAlphaBlend / FullAlphaBlendTime) * (EndAlpha - StartAlpha);
		if (TimeSpendAgainstAlphaBlend >= FullAlphaBlendTime)
		{
			CommitAlpha(gameobjectforcolour);
		}
	}

	private void CommitAlpha(GameObject gameobjectforcolour)
	{
		gameobjectforcolour.fAlpha = EndAlpha;
		gameobjectforcolour.fTargetAlpha = EndAlpha;
		TimeSpendAgainstAlphaBlend = FullAlphaBlendTime;
	}
}
