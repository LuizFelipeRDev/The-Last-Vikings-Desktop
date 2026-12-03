using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class TrailController
{
	private List<AttackParticle> Secondaryparticles = new List<AttackParticle>();

	public TrailController()
	{
		Secondaryparticles = new List<AttackParticle>();
	}

	public void AddParticleToTrail()
	{
	}

	public void EmitNewParticle(List<Vector2> SecondaryParticleSpawnPositions, PARTICLETYPE SecondaryParticle)
	{
		int num = 0;
		for (int i = 0; i < Secondaryparticles.Count; i++)
		{
			if (num < SecondaryParticleSpawnPositions.Count && !Secondaryparticles[i].IsAlive)
			{
				AttackParticleData.SetParticle(Secondaryparticles[i], SecondaryParticle);
				Secondaryparticles[i].vLocation = SecondaryParticleSpawnPositions[num];
				num++;
			}
		}
		for (int j = num; j < SecondaryParticleSpawnPositions.Count; j++)
		{
			AttackParticle attackParticle = new AttackParticle();
			AttackParticleData.SetParticle(attackParticle, SecondaryParticle);
			attackParticle.vLocation = SecondaryParticleSpawnPositions[j];
			Secondaryparticles.Add(attackParticle);
		}
	}

	public void UpdateTrailController(float DeltaTime, ref bool _isActive)
	{
		for (int i = 0; i < Secondaryparticles.Count; i++)
		{
			Secondaryparticles[i].UpdateAttackParticle(DeltaTime, ref _isActive);
		}
	}

	public void DrawTrailController(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < Secondaryparticles.Count; i++)
		{
			Secondaryparticles[i].DrawParticle(pointspritebatch, Vector2.Zero);
		}
	}
}
