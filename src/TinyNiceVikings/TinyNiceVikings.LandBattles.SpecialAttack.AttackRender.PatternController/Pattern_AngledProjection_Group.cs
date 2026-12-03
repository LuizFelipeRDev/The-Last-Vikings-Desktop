using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class Pattern_AngledProjection_Group
{
	private PatternComponent_SpawnTimer patternspawntimer;

	public List<Pattern_AngledProjection> AngledProjectons;

	private PartternDataPack patterndata_ref;

	private PaternComponent_Accelerator Arcspinaccelerator;

	private bool UsingSPinAccelerator;

	private float DirectionVectorInRadians;

	public bool SpriteIsRotating;

	private bool SinPingPongBool;

	public Pattern_AngledProjection_Group(PartternDataPack _patterndata)
	{
		patterndata_ref = _patterndata;
		patternspawntimer = new PatternComponent_SpawnTimer(patterndata_ref.TotalNumberOfParticlesToSpawn, patterndata_ref.SpawnTimeBetweenParticlesAtStart, patterndata_ref.SpawnTimeBetweenParticlesAtEnd);
		AngledProjectons = new List<Pattern_AngledProjection>();
		if (patterndata_ref.angledprojectionmode == AngledProjectionMode.FullSprial || patterndata_ref.angledprojectionmode == AngledProjectionMode.SingleCycle || patterndata_ref.angledprojectionmode == AngledProjectionMode.PingPong || patterndata_ref.angledprojectionmode == AngledProjectionMode.RandomWidening)
		{
			Arcspinaccelerator = new PaternComponent_Accelerator(patterndata_ref.ArcRotationSpeed, patterndata_ref.Arc_RotationAcceleration);
			UsingSPinAccelerator = true;
		}
		DirectionVectorInRadians = patterndata_ref.StartVector_InRadians;
	}

	public Pattern_AngledProjection UpdatePattern_AngledProjection_Group(float DeltaTime, Vector2 SpawnBasePosition, ref List<Vector2> SecondaryParticleSpawnPositions, Random Rnd, ref bool _IsActive)
	{
		Pattern_AngledProjection result = null;
		bool flag = false;
		if (patternspawntimer.UpdatePatternComponent_SpawnTimer(DeltaTime))
		{
			for (int i = 0; i < AngledProjectons.Count; i++)
			{
				if (!AngledProjectons[i].IsActive)
				{
					flag = true;
					SetUpParticle(AngledProjectons[i], SpawnBasePosition, Rnd);
					result = AngledProjectons[i];
					break;
				}
			}
			if (!flag)
			{
				Pattern_AngledProjection pattern_AngledProjection = new Pattern_AngledProjection();
				SetUpParticle(pattern_AngledProjection, SpawnBasePosition, Rnd);
				result = pattern_AngledProjection;
				AngledProjectons.Add(pattern_AngledProjection);
			}
		}
		if (UsingSPinAccelerator)
		{
			float num = Arcspinaccelerator.UpdatePaternComponent_Accelerator(DeltaTime);
			if (patterndata_ref.angledprojectionmode == AngledProjectionMode.FullSprial)
			{
				DirectionVectorInRadians += num * DeltaTime;
			}
			else if (patterndata_ref.angledprojectionmode == AngledProjectionMode.PingPong)
			{
				float num2 = num * DeltaTime;
				if (DirectionVectorInRadians + num2 < patterndata_ref.StartVector_InRadians - patterndata_ref.RotationWidth * 0.5f && Arcspinaccelerator.IsHeadingInThisDirection(IsGoingUpwards: false))
				{
					DirectionVectorInRadians = patterndata_ref.StartVector_InRadians - patterndata_ref.RotationWidth * 0.5f;
					Arcspinaccelerator.FlipDirection(FlipToGoUpwardsIncrementally: true, patterndata_ref.HardFlipRotation);
				}
				else if (DirectionVectorInRadians + num2 > patterndata_ref.StartVector_InRadians + patterndata_ref.RotationWidth * 0.5f && Arcspinaccelerator.IsHeadingInThisDirection(IsGoingUpwards: true))
				{
					DirectionVectorInRadians = patterndata_ref.StartVector_InRadians + patterndata_ref.RotationWidth * 0.5f;
					Arcspinaccelerator.FlipDirection(FlipToGoUpwardsIncrementally: false, patterndata_ref.HardFlipRotation);
				}
				else
				{
					DirectionVectorInRadians += num2;
				}
			}
			else if (patterndata_ref.angledprojectionmode == AngledProjectionMode.RandomWidening)
			{
				DirectionVectorInRadians += num * DeltaTime;
			}
		}
		bool flag2 = false;
		for (int j = 0; j < AngledProjectons.Count; j++)
		{
			flag2 = false;
			if (AngledProjectons[j].UpdatePattern_AngledProjection(DeltaTime, ref flag2))
			{
				SecondaryParticleSpawnPositions.Add(AngledProjectons[j].vLocation);
			}
			if (!flag2)
			{
				AngledProjectons[j].IsActive = false;
			}
			if (flag2)
			{
				_IsActive = true;
			}
		}
		return result;
	}

	private void SetUpParticle(Pattern_AngledProjection pattern, Vector2 SpawnBasePosition, Random Rnd)
	{
		pattern.ActivatePattern_AngledProjection(patterndata_ref.ParticleStartSpeed, patterndata_ref.ParticleAcceleration, GetVector(), SpawnBasePosition, patterndata_ref.EmitsSecondaryParticles, patterndata_ref.SecondaryParticleSpawnRateMin, patterndata_ref.SecondaryParticleSpawnRateMultiplier, patterndata_ref.EmmiterWidth, Rnd);
		if (patterndata_ref.SinHeight_Min > 0f || patterndata_ref.SinHeightAcceleration > 0f)
		{
			pattern.SetUpSineOscilator(patterndata_ref.SinHeight_Min, patterndata_ref.SinHeight_Max, patterndata_ref.SinHeightAcceleration, patterndata_ref.SinSpeed_Min, patterndata_ref.SinSpeed_Max, patterndata_ref.SinSpeedAcceleration, patterndata_ref.sinpatterntype, Game1.Rnd, ref SinPingPongBool);
		}
	}

	private Vector2 GetVector()
	{
		Vector2 radianToVector = MathStuff.GetRadianToVector(patterndata_ref.StartVector_InRadians);
		if (patterndata_ref.angledprojectionmode == AngledProjectionMode.FullSprial || patterndata_ref.angledprojectionmode == AngledProjectionMode.PingPong || patterndata_ref.angledprojectionmode == AngledProjectionMode.SingleCycle)
		{
			radianToVector = MathStuff.GetRadianToVector(DirectionVectorInRadians);
		}
		else if (patterndata_ref.angledprojectionmode == AngledProjectionMode.RandomWidening || patterndata_ref.angledprojectionmode == AngledProjectionMode.Random)
		{
			float num = 0f;
			num = ((patterndata_ref.angledprojectionmode != AngledProjectionMode.Random) ? ((float)Game1.Rnd.Next((int)(DirectionVectorInRadians * -50f), (int)(DirectionVectorInRadians * 50f))) : ((float)Game1.Rnd.Next((int)(patterndata_ref.RotationWidth * -50f), (int)(patterndata_ref.RotationWidth * 50f))));
			num *= 0.01f;
			radianToVector = MathStuff.GetRadianToVector(patterndata_ref.StartVector_InRadians + num);
		}
		else if (patterndata_ref.angledprojectionmode == AngledProjectionMode.RandomWidening)
		{
			float num2 = Game1.Rnd.Next((int)(DirectionVectorInRadians * -50f), (int)(DirectionVectorInRadians * 50f));
			num2 *= 0.01f;
			radianToVector = MathStuff.GetRadianToVector(patterndata_ref.StartVector_InRadians + num2);
		}
		return radianToVector;
	}
}
