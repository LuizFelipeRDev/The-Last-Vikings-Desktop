using System;
using SEngine;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class PartternDataPack
{
	public PatternType patterntype;

	public int TotalNumberOfParticlesToSpawn;

	public float SpawnTimeBetweenParticlesAtStart;

	public float SpawnTimeBetweenParticlesAtEnd;

	public float RotationWidth;

	public float StartVector_InRadians;

	public float ParticleStartSpeed;

	public float ParticleAcceleration;

	public float ArcRotationSpeed;

	public float Arc_RotationAcceleration;

	public AngledProjectionMode angledprojectionmode;

	public bool HardFlipRotation;

	public bool RandomizeArcRotation;

	public bool EmitsSecondaryParticles;

	public float SecondaryParticleSpawnRateMin;

	public float SecondaryParticleSpawnRateMultiplier;

	public float SinHeight_Min;

	public float SinHeightAcceleration;

	public float SinSpeed_Min;

	public float SinSpeedAcceleration;

	public float SinHeight_Max;

	public float SinSpeed_Max;

	public SinPatternType sinpatterntype;

	public float EmmiterWidth;

	public PartternDataPack()
	{
		patterntype = PatternType.None;
		sinpatterntype = SinPatternType.None;
	}

	public void SetUpBasicParticle()
	{
		patterntype = PatternType.Static;
	}

	public void SetUpPattern_AngledProjection(float _SpawnTimeBetweenParticlesAtStart, float _SpawnTimeBetweenParticlesAtEnd, float StartVectorInDegrees, float RotationWidthAroundStartVector_IfRandom_MaxRotationIfCyclic_Degrees, AngledProjectionMode _AngledProjectionMode, int TotalProjectiles, float _ParticleStartSpeed, float _ParticleAcceleration, float _ArcRotationSpeed, float _ArcRotationSpeedAcceleration, bool _HardFlipRotation, bool _RandomizeArcRotation, Random Rnd, bool _EmitsSecondaryParticles, float _SecondarySpawnRateMin, float _SecondaryParticleSpawnRateMultiplier, float _EmiterWidth = 0f)
	{
		RandomizeArcRotation = _RandomizeArcRotation;
		patterntype = PatternType.AngledProjection;
		angledprojectionmode = _AngledProjectionMode;
		SpawnTimeBetweenParticlesAtStart = _SpawnTimeBetweenParticlesAtStart;
		SpawnTimeBetweenParticlesAtEnd = _SpawnTimeBetweenParticlesAtEnd;
		RotationWidth = RotationWidthAroundStartVector_IfRandom_MaxRotationIfCyclic_Degrees;
		RotationWidth = MathStuff.GetDegreesToRadians(RotationWidth);
		SetStartVector_InRadians(StartVectorInDegrees);
		TotalNumberOfParticlesToSpawn = TotalProjectiles;
		ParticleStartSpeed = _ParticleStartSpeed;
		ParticleAcceleration = _ParticleAcceleration;
		ArcRotationSpeed = _ArcRotationSpeed;
		Arc_RotationAcceleration = _ArcRotationSpeedAcceleration;
		HardFlipRotation = _HardFlipRotation;
		EmitsSecondaryParticles = _EmitsSecondaryParticles;
		SecondaryParticleSpawnRateMin = _SecondarySpawnRateMin;
		SecondaryParticleSpawnRateMultiplier = _SecondaryParticleSpawnRateMultiplier;
		EmmiterWidth = _EmiterWidth;
	}

	public void AddSineWave(float _SinHeight_Min, float _SinHeightdMax, float _SinHeightAcceleration, float _SinSpeedMin, float _SinSpeedMax, float _SinSpeedAcceleration, SinPatternType _sinpatterntype)
	{
		sinpatterntype = _sinpatterntype;
		SinHeight_Min = _SinHeight_Min;
		SinHeight_Max = _SinHeightdMax;
		SinHeightAcceleration = _SinHeightAcceleration;
		SinSpeed_Min = _SinSpeedMin;
		SinSpeed_Max = _SinSpeedMax;
		SinSpeedAcceleration = _SinSpeedAcceleration;
	}

	private void SetStartVector_InRadians(float StartVectorInDegrees_ZeroIsUpwards)
	{
		StartVector_InRadians = MathStuff.GetDegreesToRadians(StartVectorInDegrees_ZeroIsUpwards - 90f);
	}
}
