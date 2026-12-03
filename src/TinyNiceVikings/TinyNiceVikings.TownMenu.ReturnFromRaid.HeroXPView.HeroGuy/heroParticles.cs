using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class heroParticles
{
	private static List<heroParticle> partciles;

	private float SpawnTimer;

	public heroParticles(float ParentScale)
	{
		if (partciles == null)
		{
			partciles = new List<heroParticle>();
			for (int i = 0; i < 80; i++)
			{
				heroParticle item = new heroParticle(ParentScale);
				partciles.Add(item);
			}
		}
		for (int j = 0; j < partciles.Count; j++)
		{
			partciles[j].bActive = false;
		}
	}

	public void UpdateheroParticles(float DeltaTime)
	{
		SpawnTimer -= DeltaTime;
		if (SpawnTimer < 0f)
		{
			SpawnTimer = Game1.Rnd.Next(0, 100);
			SpawnTimer *= 0.001f;
			bool flag = false;
			for (int i = 0; i < partciles.Count; i++)
			{
				if (!flag)
				{
					flag = partciles[i].TryToSpawnNewParticle();
					if (flag)
					{
						break;
					}
				}
			}
		}
		for (int j = 0; j < partciles.Count; j++)
		{
			partciles[j].UpdateheroParticle(DeltaTime);
		}
	}

	public void DrawheroParticles(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < partciles.Count; i++)
		{
			partciles[i].DrawheroParticle(pointspritebatch, Offset);
		}
	}
}
