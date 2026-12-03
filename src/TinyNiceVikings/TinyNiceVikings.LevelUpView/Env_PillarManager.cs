using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LevelUpView.Environment;

namespace TinyNiceVikings.LevelUpView;

internal class Env_PillarManager
{
	public PillarThing pillarthing;

	private float Timer;

	public PillarState pillarstate;

	public Env_PillarManager()
	{
		pillarthing = new PillarThing();
		pillarstate = PillarState.None;
	}

	public void UpdateEnv_PillarManager(float DeltaTime, bool HeroHasReachTargetLocation, bool LightningIsComplete)
	{
		pillarthing.UpdatePillarThing(DeltaTime, pillarstate);
		if (pillarstate == PillarState.None && HeroHasReachTargetLocation)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f)
			{
				pillarstate = PillarState.Rising;
				CameraShake.BeginCameraShake(Game1.Rnd);
				Timer = 0f;
			}
		}
		else if (pillarstate == PillarState.Rising && pillarthing.PillarHasReachedTop)
		{
			Timer += DeltaTime;
			if (Timer > 1f)
			{
				Timer = 0f;
				pillarstate = PillarState.RiseComplete;
			}
		}
		if (pillarstate == PillarState.RiseComplete && LightningIsComplete)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f)
			{
				Timer = 0f;
				pillarstate = PillarState.DeactivatingLights;
				pillarthing.DeactivateLightBeams();
			}
		}
		if (pillarstate != PillarState.DeactivatingLights)
		{
		}
	}

	public void DrawPillarManager(SpriteBatch pointspritebatch, bool LightningWhiteFlashIsOn)
	{
		pillarthing.DrawPillarThing(pointspritebatch, LightningWhiteFlashIsOn);
	}
}
