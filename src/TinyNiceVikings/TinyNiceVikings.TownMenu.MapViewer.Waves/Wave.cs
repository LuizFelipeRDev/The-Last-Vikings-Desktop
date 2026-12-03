using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Title;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves;

internal class Wave
{
	private bool IsLockedWave;

	private IconLayoutManager iconlayoutmanager;

	private Vector2 OriginForThisWave;

	private Vector2 HeightOfThisWave;

	private WaveTitle wavetitle;

	private WaveFrame waveframe;

	public Wave(TrophyCollection trophycollectionforthisWave, int WaveIndex, ref bool ChainIsBroken, ref float WaveVerticalOrigin, Player player, MapViewMode mapviewmode)
	{
		IsLockedWave = false;
		OriginForThisWave.Y = WaveVerticalOrigin;
		wavetitle = new WaveTitle(WaveIndex);
		iconlayoutmanager = new IconLayoutManager(trophycollectionforthisWave, ref OriginForThisWave, ref ChainIsBroken, ref WaveVerticalOrigin, wavetitle.Height, WaveIndex, player, mapviewmode);
		HeightOfThisWave.Y = WaveVerticalOrigin - OriginForThisWave.Y;
		if (WaveIndex == 1)
		{
		}
		waveframe = new WaveFrame(HeightOfThisWave.Y);
	}

	public void AutoSelectFirstValid()
	{
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.GoToFirstLandBattle)
		{
			iconlayoutmanager.AutoSelectFirstValid();
		}
	}

	public Wave(int WaveIndex)
	{
		IsLockedWave = true;
	}

	public bool UpdateWave(float DeltaTime, Vector2 Offset, Player player, ref HSData hsdata)
	{
		bool result = false;
		Offset += OriginForThisWave;
		if (!(Offset.Y > Sengine.ReferenceScreenRes.Y) && !IsLockedWave)
		{
			result = iconlayoutmanager.UpdateIconLayoutManager(DeltaTime, player, Offset, ref hsdata);
		}
		return result;
	}

	public void CancelAllSelections()
	{
		if (iconlayoutmanager != null)
		{
			iconlayoutmanager.CancelAllSelections();
		}
	}

	public void DrawWave(SpriteBatch pointspritebatch, Vector2 Offset, MapViewMode mapviewmode)
	{
		Offset += OriginForThisWave;
		if (!(Offset.Y > Sengine.ReferenceScreenRes.Y) && !(Offset.Y < 0f - Sengine.ReferenceScreenRes.Y) && !IsLockedWave)
		{
			waveframe.DrawWaveFrame(pointspritebatch, Offset);
			iconlayoutmanager.DrawIconLayoutManager(pointspritebatch, Offset, mapviewmode);
			wavetitle.DrawWaveTitle(pointspritebatch, Offset);
		}
	}
}
