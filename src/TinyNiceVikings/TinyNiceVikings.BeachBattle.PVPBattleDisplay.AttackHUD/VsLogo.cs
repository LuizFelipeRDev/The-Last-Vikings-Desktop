using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class VsLogo : GameObject
{
	private CrashLerper lerper;

	private float TimerBeforeStarting;

	private bool LerpingOff;

	private bool Active;

	public VsLogo()
	{
		DrawRect = new Rectangle(85, 584, 26, 12);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 300f);
		Active = true;
		lerper = new CrashLerper();
		lerper.SetCrashLerper();
		TimerBeforeStarting = AttackHUDManager.DelayBeforeNextPhase;
	}

	public void LerpOff()
	{
		lerper.SetCrashLerper(SetStartingPosition: false, 50f, 1f, 0f);
		LerpingOff = true;
	}

	public void UpdateVsLogo(float DeltaTime, ref int PhaseOfIntro)
	{
		if (!Active)
		{
			return;
		}
		if (TimerBeforeStarting > 0f)
		{
			TimerBeforeStarting -= DeltaTime;
		}
		else if (lerper.UpdateCrashLerper(DeltaTime))
		{
			if (LerpingOff)
			{
				Active = false;
				return;
			}
			PhaseOfIntro++;
			CameraShake.BeginCameraShake(Game1.Rnd);
		}
	}

	public void DrawVsLogo(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		if (Active)
		{
			vLocation = new Vector2(512f, 200f);
			Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, (1f - lerper.CurrentValue) * -400f) + ExtraOffset);
		}
	}
}
