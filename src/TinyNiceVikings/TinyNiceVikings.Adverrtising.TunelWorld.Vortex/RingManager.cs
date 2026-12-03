using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

internal class RingManager
{
	private List<RingObject> rings;

	private float Timer;

	public RingManager()
	{
		rings = new List<RingObject>();
		for (int i = 0; i < 10; i++)
		{
			RingObject item = new RingObject(i);
			rings.Add(item);
		}
	}

	public void UpdateRingManager(float DeltaTime)
	{
		for (int i = 0; i < rings.Count; i++)
		{
			rings[i].UpdateRingObject(DeltaTime);
		}
		Timer -= DeltaTime;
		if (!(Timer < 0f))
		{
			return;
		}
		Timer = 0.1f;
		bool flag = false;
		for (int j = 0; j < rings.Count; j++)
		{
			if (!flag && !rings[j].bActive)
			{
				flag = true;
				rings[j].ActivateNewRing();
			}
		}
	}

	public void DrawRingManager(SpriteBatch pointspritebatch, Vector2 Position)
	{
		for (int i = 0; i < rings.Count; i++)
		{
			rings[i].DrawRingObject(pointspritebatch, Position);
		}
	}
}
