using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.ConfirmComplete;

internal class CLoudConfirmationManager
{
	private LerpHandler_Float lerper;

	private UITextButton OKButton;

	private Vector2 Offset;

	private bool Exiting;

	public CLoudConfirmationManager(ValkyrieWithTextBox valkyriewithtextbox, CloudSaveState cloudsavestate)
	{
		OKButton = ButtonGetter.GetOKButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
		Exiting = false;
		switch (cloudsavestate)
		{
		case CloudSaveState.CompareLoadSetUp:
			valkyriewithtextbox.SetTargetAndText(Localization.GetText(1753), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(100f, 200f));
			break;
		case CloudSaveState.SaveComplete:
			valkyriewithtextbox.SetTargetAndText(Localization.GetText(1754), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(100f, 200f));
			break;
		}
	}

	public bool UpdateCLoudConfirmationManager(float DeltaTime, Player player, out bool StartedExit)
	{
		StartedExit = false;
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		if (Offset.X < 10f && !Exiting)
		{
			bool flag = OKButton.IsClicked(player.player.touchinput, Offset);
			if (player.inputmap.BackTapped)
			{
				flag = true;
				player.inputmap.ConsumBackButton();
			}
			if (flag)
			{
				StartedExit = true;
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
			}
		}
		if (Exiting && lerper.Value > 470f)
		{
			result = true;
		}
		return result;
	}

	public void DRawCLoudConfirmationManager(SpriteBatch pointspritebatch)
	{
		OKButton.DrawButton(pointspritebatch, Offset);
	}
}
