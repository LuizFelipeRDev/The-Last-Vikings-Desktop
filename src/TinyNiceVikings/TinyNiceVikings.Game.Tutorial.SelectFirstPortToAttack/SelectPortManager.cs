using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.Game.Tutorial.SelectFirstPortToAttack;

internal class SelectPortManager
{
	private ValkyrieWithTextBox valkyriewithtextbox;

	private float Timer;

	private bool GetReadyToPause;

	private bool OnTeachSkipFirstCheckPointBlock;

	public SelectPortManager()
	{
		string text = Localization.GetText(308);
		if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachSkipFirstCheckPoint)
		{
			text = Localization.GetText(309);
			OnTeachSkipFirstCheckPointBlock = true;
		}
		valkyriewithtextbox = new ValkyrieWithTextBox(text, new Vector2(-100f, -100f), new Vector2(300f, 200f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
		valkyriewithtextbox.BlockUpdate = true;
		GetReadyToPause = false;
	}

	public void UpdateSelectPortManager(ref float DeltaTime, Player player)
	{
		valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime);
		if (Sengine.WorldOriginandScale.Z < 1f)
		{
			valkyriewithtextbox.BlockUpdate = false;
		}
		if (!(Sengine.WorldOriginandScale.X > 3500f))
		{
			return;
		}
		Timer += DeltaTime;
		if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachSkipFirstCheckPoint)
		{
			if (Timer > 0.5f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && OnTeachSkipFirstCheckPointBlock)
			{
				valkyriewithtextbox.FlyOff();
				OnTeachSkipFirstCheckPointBlock = false;
			}
			if (OnTeachSkipFirstCheckPointBlock)
			{
				DeltaTime = 0f;
			}
		}
		else
		{
			DeltaTime = 0f;
		}
	}

	public void DrawSelectPortManager(SpriteBatch pointspritebatch)
	{
		valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
