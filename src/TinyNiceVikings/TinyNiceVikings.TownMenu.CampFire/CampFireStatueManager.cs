using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.CampFire.CampFireStatue;

namespace TinyNiceVikings.TownMenu.CampFire;

internal class CampFireStatueManager
{
	internal static bool RebuildStatueNow;

	private List<StatuePiece> statuebits;

	private bool WillDraw;

	public CampFireStatueManager(Player player)
	{
		if (statuebits == null || RebuildStatueNow)
		{
			DoNew(player);
		}
	}

	private void DoNew(Player player)
	{
		RebuildStatueNow = false;
		statuebits = new List<StatuePiece>();
		for (int i = 0; i < player.stats.HighestWaveEverReached; i++)
		{
			if (i < 13)
			{
				StatuePiece item = new StatuePiece(i);
				statuebits.Add(item);
			}
		}
	}

	public void UpdateCampFireStatueManager(Player player)
	{
		if (RebuildStatueNow)
		{
			DoNew(player);
			RebuildStatueNow = false;
		}
		WillDraw = true;
	}

	public void DrawCampFireStatueManager(SpriteBatch pointspritebatch)
	{
		if (WillDraw)
		{
			for (int i = 0; i < statuebits.Count; i++)
			{
				statuebits[i].DrawStatuePiece(pointspritebatch);
			}
			WillDraw = false;
		}
	}
}
