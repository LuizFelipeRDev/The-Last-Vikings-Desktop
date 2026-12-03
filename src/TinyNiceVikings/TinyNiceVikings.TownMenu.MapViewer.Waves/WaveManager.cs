using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Icons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves;

internal class WaveManager
{
	private List<Wave> waves;

	private Vector2 FrameTopLeft;

	internal static SelectedIcon selectedicon;

	public float FullHeight;

	public WaveManager(Player player, MapViewMode mapviewmode)
	{
		float WaveVerticalOrigin = 100f;
		float num = 0f;
		waves = new List<Wave>();
		bool flag = false;
		bool ChainIsBroken = false;
		player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: false, out var HighestWave);
		HighestWave++;
		if (HighestWave > player.trophy_andworldprogress.trophiesandprogress_FullWave.Count)
		{
			HighestWave = player.trophy_andworldprogress.trophiesandprogress_FullWave.Count;
		}
		for (int i = 0; i < HighestWave; i++)
		{
			Wave wave = new Wave(player.trophy_andworldprogress.trophiesandprogress_FullWave[i], i, ref ChainIsBroken, ref WaveVerticalOrigin, player, mapviewmode);
			if (ChainIsBroken && !flag && mapviewmode == MapViewMode.LeavingTownView)
			{
				wave.AutoSelectFirstValid();
				flag = true;
			}
			waves.Add(wave);
		}
		Wave item = new Wave(waves.Count);
		waves.Add(item);
		FullHeight = WaveVerticalOrigin;
		FrameTopLeft = new Vector2((Sengine.ReferenceScreenRes.X - PositionSetUp.IconLayoutMaxWidth) * 0.5f, 0f);
		selectedicon = new SelectedIcon();
	}

	public void UpdateWaveManager(float DeltaTime, Player player, Vector2 FullOffset, ref HSData hsdata)
	{
		for (int i = 0; i < waves.Count; i++)
		{
			if (!waves[i].UpdateWave(DeltaTime, FullOffset + FrameTopLeft, player, ref hsdata))
			{
				continue;
			}
			for (int j = 0; j < waves.Count; j++)
			{
				if (j != i)
				{
					waves[j].CancelAllSelections();
				}
			}
		}
		selectedicon.UpdateSelectedIcon(DeltaTime);
	}

	public void DrawWaveManager(SpriteBatch pointspritebatch, Vector2 FullOffset, MapViewMode mapviewmode)
	{
		for (int i = 0; i < waves.Count; i++)
		{
			waves[i].DrawWave(pointspritebatch, FullOffset + FrameTopLeft, mapviewmode);
		}
	}
}
