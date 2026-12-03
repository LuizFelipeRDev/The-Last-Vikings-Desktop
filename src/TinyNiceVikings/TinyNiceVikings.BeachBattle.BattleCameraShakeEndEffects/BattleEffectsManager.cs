using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.Barricade;

namespace TinyNiceVikings.BeachBattle.BattleCameraShakeEndEffects;

internal class BattleEffectsManager
{
	private int NumberOfEvents;

	private float EventTimer;

	private float MinimumCompletionTimer;

	public BattleEffectsManager()
	{
		MinimumCompletionTimer = 1.5f;
		NumberOfEvents = Game1.Rnd.Next(2, 5);
		EventTimer = 0f;
	}

	public bool UpdateBattleEffectsManager(float DeltaTime)
	{
		bool result = false;
		EventTimer -= DeltaTime;
		if (EventTimer < 0f && NumberOfEvents > 0)
		{
			if (!BarricadeRenderManager.BarricadeIsActive)
			{
				CameraShake.BeginCameraShake(Game1.Rnd, (int)((float)Game1.Rnd.Next(90, 150) * 0.01f), (int)((float)Game1.Rnd.Next(90, 150) * 0.01f), Vertical: true, Lateral: true, (float)Game1.Rnd.Next(90, 150) * 0.01f);
			}
			EventTimer = Game1.Rnd.Next(10, 100);
			EventTimer *= 0.01f;
			NumberOfEvents--;
			if (NumberOfEvents <= 0)
			{
				result = true;
			}
		}
		if (MinimumCompletionTimer > 0f)
		{
			result = false;
			MinimumCompletionTimer -= DeltaTime;
		}
		else if (NumberOfEvents <= 0)
		{
			result = true;
		}
		return result;
	}

	public void DrawBattleEffectsManager(SpriteBatch pointspritebatch)
	{
	}
}
