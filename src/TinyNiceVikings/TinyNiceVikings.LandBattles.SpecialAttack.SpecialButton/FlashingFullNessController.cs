using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class FlashingFullNessController
{
	public bool DrawFlashingBar;

	private int Cntr;

	private float Timer;

	private static float DefTime = 0.2f;

	public void StartNewFlash()
	{
		Cntr = 6;
		Timer = DefTime;
		DrawFlashingBar = true;
	}

	public void UpdateFlashingFullNessController(float DeltaTime)
	{
		if (Cntr <= 0 && !landBattkleTutorialManager.ShowFlashingManaBar)
		{
			return;
		}
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			DrawFlashingBar = false;
		}
		if (Timer < -0.1f)
		{
			Cntr--;
			Timer = DefTime;
			if (Cntr > 0 || landBattkleTutorialManager.ShowFlashingManaBar)
			{
				DrawFlashingBar = true;
			}
		}
	}

	public void DrawNewFlash(SpriteBatch pointspritebatch)
	{
	}
}
