using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

internal class CriticalDisplayHandler
{
	private static List<CritcalDisplayEntry> criticaldisplayentries;

	public CriticalDisplayHandler()
	{
		if (criticaldisplayentries == null)
		{
			criticaldisplayentries = new List<CritcalDisplayEntry>();
		}
		for (int i = 0; i < criticaldisplayentries.Count; i++)
		{
			criticaldisplayentries[i].bActive = false;
		}
	}

	public void AddDamage(Vector2 Position, int DamageValue, CriticalType criticaltype)
	{
		bool flag = false;
		for (int i = 0; i < criticaldisplayentries.Count; i++)
		{
			if (!flag && !criticaldisplayentries[i].bActive)
			{
				flag = true;
				criticaldisplayentries[i].Spawn(Position, DamageValue, criticaltype);
				return;
			}
		}
		if (!flag)
		{
			CritcalDisplayEntry critcalDisplayEntry = new CritcalDisplayEntry();
			critcalDisplayEntry.Spawn(Position, DamageValue, criticaltype);
			criticaldisplayentries.Add(critcalDisplayEntry);
		}
	}

	public void UpdateDisplayHandler(float DeltaTime)
	{
		for (int i = 0; i < criticaldisplayentries.Count; i++)
		{
			criticaldisplayentries[i].UpdateCritcalDisplayEntry(DeltaTime);
		}
	}

	public void DrawCriticalDisplayHandler(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < criticaldisplayentries.Count; i++)
		{
			criticaldisplayentries[i].DrawCritcalDisplayEntry(pointspritebatch);
		}
	}
}
