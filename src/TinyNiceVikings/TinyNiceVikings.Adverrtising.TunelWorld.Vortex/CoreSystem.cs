using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

internal class CoreSystem
{
	private List<SpinningCore> spinningcores;

	public CoreSystem()
	{
		spinningcores = new List<SpinningCore>();
		for (int i = 0; i < 5; i++)
		{
			SpinningCore item = new SpinningCore(i);
			spinningcores.Add(item);
		}
	}

	public void UpdateCoreSystem(float DeltaTime)
	{
		for (int i = 0; i < spinningcores.Count; i++)
		{
			spinningcores[i].UpdateSpinningCore(DeltaTime);
		}
	}

	public void DrawCoreSystem(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < spinningcores.Count; i++)
		{
			spinningcores[i].DrawSpinningCore(pointspritebatch, Offset);
		}
	}
}
