using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.NewWave;

internal class NewWaveTransitionManager
{
	public bool Active;

	private FullScreenEffect fullscreen;

	private NewWaveLogomanager newwavelogomanager;

	private bool HasCycled;

	public NewWaveTransitionManager()
	{
		Active = false;
	}

	public void DoNewWave()
	{
		Active = true;
		newwavelogomanager = new NewWaveLogomanager();
		fullscreen = new FullScreenEffect();
		HasCycled = false;
	}

	public bool UpdateNewWaveTransitionManager(float DeltaTime)
	{
		bool result = false;
		if (Active)
		{
			if (!HasCycled)
			{
				result = true;
				HasCycled = true;
			}
			fullscreen.UpdateFullScreenEffect(DeltaTime);
			newwavelogomanager.UpdateNewWaveLogomanager(DeltaTime);
			if (newwavelogomanager.IsComplete)
			{
				Active = false;
			}
		}
		return result;
	}

	public void DrawNewWaveTransitionManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			fullscreen.DrawFullScreenEffect(pointspritebatch);
			newwavelogomanager.DrawNewWaveLogomanager(pointspritebatch);
		}
	}
}
