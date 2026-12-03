using System;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class Pattern_Base
{
	public bool IsActive;

	public Vector2 vLocation;

	public float EmiterWidth;

	public bool EmitParticles;

	private PatternSecondaryEmiter SecondaryParticleEmiter;

	public Pattern_Base()
	{
		EmiterWidth = 0f;
	}

	public void SetUpSecondaryParticleEmmiter(bool _UsePulseSpawn, float _PulseSpawnRateMin, float _PulseSpawnRateAcceleration, Random Rnd)
	{
		EmitParticles = _UsePulseSpawn;
		if (EmitParticles)
		{
			SecondaryParticleEmiter = new PatternSecondaryEmiter(_PulseSpawnRateMin, Rnd, _PulseSpawnRateAcceleration);
		}
	}

	public void DeactivatePattern_Base()
	{
		IsActive = false;
	}

	public bool UpdateBase(float DeltaTime)
	{
		bool result = false;
		if (EmitParticles)
		{
			result = SecondaryParticleEmiter.UpdateSecondaryEmiter(DeltaTime);
		}
		return result;
	}
}
