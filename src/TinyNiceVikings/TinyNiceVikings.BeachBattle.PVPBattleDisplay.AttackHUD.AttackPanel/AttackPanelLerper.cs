using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;

internal class AttackPanelLerper
{
	private float TimerBeforeStarting;

	public CrashLerper lerper;

	private bool LerpingOff;

	public AttackPanelLerper()
	{
		TimerBeforeStarting = AttackHUDManager.DelayBeforeNextPhase;
		lerper = new CrashLerper();
		lerper.SetCrashLerper();
	}

	public void LerpOff()
	{
		lerper.SetCrashLerper(SetStartingPosition: false, 50f, 1f, 0f);
		LerpingOff = true;
	}

	public void UpdateAttackPanelLerper(float DeltaTime, ref int PhaseOfIntro)
	{
		if (TimerBeforeStarting > 0f)
		{
			TimerBeforeStarting -= DeltaTime;
		}
		else if (lerper.UpdateCrashLerper(DeltaTime) && !LerpingOff)
		{
			CameraShake.BeginCameraShake(Game1.Rnd);
			PhaseOfIntro++;
		}
	}

	public void DrwAttackPanelLerper(SpriteBatch pointspritebatch)
	{
	}
}
