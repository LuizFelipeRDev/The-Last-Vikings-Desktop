using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.Colossus;

internal class CollosalWater
{
	private List<Splash> splashes;

	private bool IsSinking;

	public CollosalWater()
	{
		splashes = new List<Splash>();
		for (int i = 0; i < 8; i++)
		{
			Splash item = new Splash(i);
			splashes.Add(item);
		}
		IsSinking = true;
	}

	public void StopSinking()
	{
		if (IsSinking)
		{
			for (int i = 0; i < splashes.Count; i++)
			{
				splashes[i].CollosusSinkDone();
			}
			IsSinking = false;
		}
	}

	public void UpdateCollosalWater(float DeltaTime)
	{
		for (int i = 0; i < splashes.Count; i++)
		{
			splashes[i].UpdateSplash(DeltaTime);
		}
	}

	public void DrawCollosalWater(SpriteBatch pointspritebatch, Vector2 MiddlePointOfCollosus)
	{
		for (int i = 0; i < splashes.Count; i++)
		{
			splashes[i].DrawSplash(pointspritebatch, MiddlePointOfCollosus);
		}
	}
}
