using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.World.Ocean;

internal class OceanRenderer
{
	private List<OceanLayer> oceanlayers;

	public OceanRenderer()
	{
		int num = 15;
		oceanlayers = new List<OceanLayer>();
		float YPos = -100f;
		for (int i = 0; i < num; i++)
		{
			OceanLayer item = new OceanLayer(i, ref YPos, num);
			oceanlayers.Add(item);
		}
	}

	public void UpdateOceanRenderer(float DeltaTime)
	{
		foreach (OceanLayer oceanlayer in oceanlayers)
		{
			oceanlayer.UpdateOceanLayer(DeltaTime);
		}
	}

	public void SetUpForNewWave()
	{
	}

	public void DoNewWaveNow()
	{
	}

	public void DrawOceanRenderer(SpriteBatch pointspritebatch)
	{
		foreach (OceanLayer oceanlayer in oceanlayers)
		{
			oceanlayer.DrawOceanLayer(pointspritebatch);
		}
	}
}
