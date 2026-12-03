using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Title;

internal class WaveTitle : GameObject
{
	private WaveTitleString wavetitlestring;

	public float Height;

	public WaveTitle(int WaveNumber)
	{
		wavetitlestring = new WaveTitleString(WaveNumber);
		Height = 58f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateWaveTitle()
	{
	}

	public void DrawWaveTitle(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		wavetitlestring.DrawWaveTitleString(pointspritebatch, Offset);
	}
}
