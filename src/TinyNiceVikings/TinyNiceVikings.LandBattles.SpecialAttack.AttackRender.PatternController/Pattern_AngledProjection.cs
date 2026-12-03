using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class Pattern_AngledProjection : Pattern_Base
{
	private Vector2 DirectionVector;

	private PaternComponent_Accelerator accelerator;

	private float SinRate;

	private PaternComponent_Accelerator SinRateAccelerator;

	private PaternComponent_Accelerator SinDistanceAccelerator;

	private bool IsingSine;

	private Vector2 LocationWithoutSin;

	private Vector2 SinLocationOffset;

	private float SinTimer;

	private SinPatternType sinpatterntype;

	public void ActivatePattern_AngledProjection(float ParticleStartSpeed, float ParticleAcceleration, Vector2 DirVector, Vector2 SpawnBasePosition, bool _HasSecondaryEmiter, float _SecondaryEmiterRateMin, float _SecondaryEmiterMultiplier, float _EmmiterWidth, Random Rnd)
	{
		LocationWithoutSin = SpawnBasePosition;
		DirectionVector = DirVector;
		accelerator = new PaternComponent_Accelerator(ParticleStartSpeed, ParticleAcceleration);
		IsActive = true;
		SetUpSecondaryParticleEmmiter(_HasSecondaryEmiter, _SecondaryEmiterRateMin, _SecondaryEmiterMultiplier, Rnd);
		IsingSine = false;
		EmiterWidth = _EmmiterWidth;
		if (EmiterWidth > 0f)
		{
			LocationWithoutSin += EmiterWidthCalculator.GetEmissionPoint(EmiterWidth, DirVector, Rnd);
		}
	}

	public void SetUpSineOscilator(float SinHeight_Min, float SinHeight_Max, float SinHeightAcceleratoin, float SinRateMin, float SinRateMax, float SinRateAcceleration, SinPatternType _sinpatterntype, Random Rnd, ref bool PingPong)
	{
		IsingSine = true;
		SinRateAccelerator = new PaternComponent_Accelerator(MathStuff.getRandomFloat(SinRateMin, SinRateMax, Rnd), SinRateAcceleration);
		SinDistanceAccelerator = new PaternComponent_Accelerator(MathStuff.getRandomFloat(SinHeight_Min, SinHeight_Max, Rnd), SinHeightAcceleratoin);
		sinpatterntype = _sinpatterntype;
		if (sinpatterntype == SinPatternType.Random)
		{
			SinTimer = Rnd.Next(0, 1000);
			SinTimer *= 0.005f;
		}
		else if (sinpatterntype == SinPatternType.PingPong)
		{
			PingPong = !PingPong;
			if (PingPong)
			{
				SinTimer = 0.5f;
			}
		}
	}

	public bool UpdatePattern_AngledProjection(float DeltaTime, ref bool _IsActive)
	{
		bool result = false;
		if (IsActive)
		{
			_IsActive = true;
			LocationWithoutSin += DirectionVector * accelerator.UpdatePaternComponent_Accelerator(DeltaTime) * DeltaTime;
			if (IsingSine)
			{
				float num = SinOscillator.OscillateWithSin(ref SinTimer, SinRateAccelerator.UpdatePaternComponent_Accelerator(DeltaTime), DeltaTime);
				SinLocationOffset = MathStuff.GetPointOffsetFromAngle(MathStuff.GetVectorToRadians(DirectionVector), num * SinDistanceAccelerator.UpdatePaternComponent_Accelerator(DeltaTime));
			}
			vLocation = LocationWithoutSin + SinLocationOffset;
			result = UpdateBase(DeltaTime);
		}
		return result;
	}
}
