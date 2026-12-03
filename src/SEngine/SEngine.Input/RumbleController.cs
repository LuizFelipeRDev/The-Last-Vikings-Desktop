using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class RumbleController
{
	private PlayerIndex ThisPlayerControllerIndex;

	private List<RumbleCurve> rumbles;

	private bool IsRumbling;

	private float minIntensityMultipler = 1f;

	private float switchMaxIntensity;

	private float switchMinIntensity;

	private float switchLeftLowFrequency = 80f;

	private float switchLeftHighFrequency = 160f;

	private float switchRightLowFrequency = 80f;

	private float switchRightHighFrequency = 160f;

	private float largeMotorPercentage = 0.3f;

	public RumbleController(PlayerIndex _ThisPlayerControllerIndex)
	{
		rumbles = new List<RumbleCurve>();
		ThisPlayerControllerIndex = _ThisPlayerControllerIndex;
	}

	public void SwapRumbleToNewController(PlayerIndex _ThisPlayerControllerIndex)
	{
		ThisPlayerControllerIndex = _ThisPlayerControllerIndex;
	}

	public void SetMinMultipler(float value)
	{
		minIntensityMultipler = value;
	}

	public void BeginRumble(float IntensityL, float IntensityR, float TimeForRumle, float LeftHandMult = 1f, float RightHandMult = 1f)
	{
		bool flag = false;
		IsRumbling = true;
		for (int i = 0; i < rumbles.Count; i++)
		{
			if (!flag && !rumbles[i].Active)
			{
				flag = true;
				rumbles[i].BeginRumble(IntensityL, IntensityR, TimeForRumle, LeftHandMult, RightHandMult);
			}
		}
		if (!flag)
		{
			RumbleCurve rumbleCurve = new RumbleCurve();
			rumbleCurve.BeginRumble(IntensityL, IntensityR, TimeForRumle);
			rumbles.Add(rumbleCurve);
		}
		largeMotorPercentage = 0.3f;
	}

	public void SetSwitchIntensities(float LMinFreq, float LMaxFreq, float RMinFreq, float RMaxFreq)
	{
		switchLeftLowFrequency = LMinFreq;
		switchLeftHighFrequency = LMaxFreq;
		switchRightLowFrequency = RMinFreq;
		switchRightHighFrequency = RMaxFreq;
	}

	public void SetPS4MotorLargeSmallRatio(int percentageOfLargeMotor0to100 = 30)
	{
		largeMotorPercentage = (float)percentageOfLargeMotor0to100 * 0.01f;
	}

	public void UpdateRumbleController(float DeltaTime)
	{
		if (!IsRumbling)
		{
			return;
		}
		float IntensityL = 0f;
		float IntensityR = 0f;
		bool flag = false;
		for (int i = 0; i < rumbles.Count; i++)
		{
			if (rumbles[i].Active)
			{
				flag = true;
			}
			rumbles[i].UpdateRumbleCurve(ref IntensityL, ref IntensityR, DeltaTime);
		}
		if (flag)
		{
			GamePad.SetVibration(ThisPlayerControllerIndex, IntensityL, IntensityR);
		}
		else
		{
			GamePad.SetVibration(ThisPlayerControllerIndex, 0f, 0f);
		}
	}
}
