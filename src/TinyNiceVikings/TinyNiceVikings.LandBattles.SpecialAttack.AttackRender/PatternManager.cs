using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class PatternManager
{
	private PatternType patterntype;

	private List<AttackParticle> particles;

	private Pattern_AngledProjection_Group pattern_angledprojection;

	public bool IsActive;

	private PARTICLETYPE particletype;

	public PARTICLETYPE Seondary_particletype;

	public PatternManager()
	{
		IsActive = false;
		patterntype = PatternType.None;
		particles = new List<AttackParticle>();
	}

	public void ActivatePatternManager(PartternDataPack patternpack, PARTICLETYPE _particletype, PARTICLETYPE _Seondary_particletype, PartternDataPack Secondary_patternpack)
	{
		Seondary_particletype = _Seondary_particletype;
		patterntype = patternpack.patterntype;
		IsActive = true;
		particletype = _particletype;
		PatternType patternType = patterntype;
		PatternType patternType2 = patternType;
		if (patternType2 == PatternType.AngledProjection)
		{
			pattern_angledprojection = new Pattern_AngledProjection_Group(patternpack);
		}
	}

	public List<Vector2> UpdatePatternManager(float DeltaTime, Vector2 CoreLocation, ref bool _IsActive)
	{
		Pattern_Base pattern_Base = null;
		List<Vector2> SecondaryParticleSpawnPositions = new List<Vector2>();
		PatternType patternType = patterntype;
		PatternType patternType2 = patternType;
		if (patternType2 == PatternType.AngledProjection)
		{
			pattern_Base = pattern_angledprojection.UpdatePattern_AngledProjection_Group(DeltaTime, CoreLocation, ref SecondaryParticleSpawnPositions, Game1.Rnd, ref _IsActive);
		}
		if (!_IsActive)
		{
		}
		if (pattern_Base != null)
		{
			SpawnNewParticle(pattern_Base);
		}
		for (int i = 0; i < particles.Count; i++)
		{
			particles[i].UpdateAttackParticle(DeltaTime, ref _IsActive);
		}
		return SecondaryParticleSpawnPositions;
	}

	private void SpawnNewParticle(Pattern_Base newpattern)
	{
		bool flag = false;
		for (int i = 0; i < particles.Count; i++)
		{
			if (!particles[i].IsAlive && !flag)
			{
				flag = true;
				AttackParticleData.SetParticle(particles[i], particletype);
				particles[i].PairWithPattern(newpattern);
			}
		}
		if (!flag)
		{
			AttackParticle attackParticle = new AttackParticle();
			AttackParticleData.SetParticle(attackParticle, particletype);
			attackParticle.PairWithPattern(newpattern);
			particles.Add(attackParticle);
		}
	}

	public void DrawPatternManager(SpriteBatch pointspritebatch)
	{
		PatternType patternType = patterntype;
		PatternType patternType2 = patternType;
		if (patternType2 != PatternType.AngledProjection)
		{
		}
		for (int i = 0; i < particles.Count; i++)
		{
			particles[i].DrawParticle(pointspritebatch, Vector2.Zero);
		}
	}
}
