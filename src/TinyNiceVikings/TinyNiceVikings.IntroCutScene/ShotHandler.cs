using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.IntroCutScene;

internal class ShotHandler
{
	private bool IsExiting;

	private ShotSubTitles shotsubs;

	private float Timer;

	public ShotHandler(CurrentShot shot)
	{
		IsExiting = false;
		shotsubs = new ShotSubTitles(shot);
	}

	public bool UpdateShotHandler(Player player, bool IsLastShot, out bool StartedExit, bool FadeIsActive, float DeltaTime)
	{
		StartedExit = false;
		bool result = false;
		if (!Game1.screenfade.FadeActive && !IsExiting && !FadeIsActive)
		{
			Timer += DeltaTime;
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped || Timer > 5f)
			{
				player.inputmap.ConsumBackButton();
				if (IsLastShot)
				{
					StartedExit = true;
				}
				else
				{
					IntroCutSceneManager.screenfade.BeginFade(FadeToBlack: true);
				}
				IsExiting = true;
			}
		}
		if (IsExiting && IntroCutSceneManager.screenfade.FadeToBlackComplete)
		{
			result = true;
		}
		return result;
	}

	public void DrawShotHandler(SpriteBatch pointspritebatch)
	{
		shotsubs.DrawShotSubTitles(pointspritebatch);
	}
}
