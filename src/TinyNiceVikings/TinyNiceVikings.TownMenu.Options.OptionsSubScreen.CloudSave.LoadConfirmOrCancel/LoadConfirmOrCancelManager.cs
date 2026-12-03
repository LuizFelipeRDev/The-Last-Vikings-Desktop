using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.LoadConfirmOrCancel;

internal class LoadConfirmOrCancelManager
{
	private LerpHandler_Float lerper;

	private UITextButton backbutton;

	private bool IsExiting;

	public LoadConfirmOrCancelManager(bool DidLoad, ValkyrieWithTextBox valkyriewithtextbox)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		backbutton = ButtonGetter.GetOKButton();
		string text = Localization.GetText(1747);
		if (!DidLoad)
		{
			text = Localization.GetText(1748);
		}
		valkyriewithtextbox.SetTargetAndText(text, SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(130f, 300f));
		valkyriewithtextbox.LerpingOff = false;
	}

	public bool UpdateLoadConfirmOrCancelManager(float DeltaTime, Player player, ValkyrieWithTextBox valkyriewithtextbox, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			bool flag = backbutton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			if (player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				flag = true;
			}
			if (flag && !IsExiting)
			{
				StartedExit = true;
				IsExiting = true;
				valkyriewithtextbox.FlyOff();
				lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			}
		}
		if (IsExiting && lerper.Value <= -1024f)
		{
			result = true;
		}
		return result;
	}

	public void DrawLoadConfirmOrCancelManager(SpriteBatch pointspritebatch)
	{
		backbutton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
