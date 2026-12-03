using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class NemesisLogo : GameObject
{
	private LerpHandler_Float RightLerper;

	private LerpHandler_Float LeftLerper;

	private float Timer;

	private bool IsComplete;

	private bool Exiting;

	public NemesisLogo()
	{
		RightLerper = new LerpHandler_Float();
		RightLerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		LeftLerper = new LerpHandler_Float();
		vLocation = new Vector2(512f, 150f);
		scale = AssetContainer.TextScaleSix;
		Timer = 0.3f;
		IsComplete = false;
		scale = 3f;
		DrawRect = new Rectangle(136, 307, 87, 12);
		SetDrawOriginToCentre();
	}

	public bool UpdateNemesisLogo(float DeltaTime, Player player)
	{
		bool result = false;
		if (Timer > 0f)
		{
			Timer -= DeltaTime;
		}
		else
		{
			RightLerper.UpdateLerpHandler(DeltaTime);
			LeftLerper.UpdateLerpHandler(DeltaTime);
			if (RightLerper.Value == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && LeftLerper.TargetValue == 0f && !Exiting)
			{
				LeftLerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
				Exiting = true;
			}
		}
		if (!IsComplete && LeftLerper.Value < -1000f)
		{
			IsComplete = true;
			result = true;
		}
		return result;
	}

	public void DrawNemesisLogo(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(RightLerper.Value + LeftLerper.Value, 0f));
	}
}
