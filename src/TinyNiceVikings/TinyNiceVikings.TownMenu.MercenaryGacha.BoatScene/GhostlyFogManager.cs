using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BoatScene;

internal class GhostlyFogManager
{
	private List<GhostlyFog> ghostlyfoglist;

	public GhostlyFogManager()
	{
		ghostlyfoglist = new List<GhostlyFog>();
		GhostlyFog item = new GhostlyFog();
		ghostlyfoglist.Add(item);
	}

	public void UpdateGhostlyFogManager(float DeltaTime)
	{
		for (int i = 0; i < ghostlyfoglist.Count; i++)
		{
			ghostlyfoglist[i].UpdateGhostlyFog(DeltaTime);
		}
	}

	public void PreDrawGhostlyFogManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < ghostlyfoglist.Count; i++)
		{
			ghostlyfoglist[i].PreDrawGhostlyFog(pointspritebatch);
		}
	}

	public void DrawGhostlyFogManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < ghostlyfoglist.Count; i++)
		{
			ghostlyfoglist[i].DrawGhhostlyFog(pointspritebatch);
		}
	}
}
