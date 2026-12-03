using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.ConfirmLoadOrSave;

internal class ConfirmLoadOrSaveManager
{
	private LerpHandler_Float lerper;

	private UITextButton BackButton;

	private UITextButton ConfirmButton;

	private bool Exiting;

	private CloudSaveState currentcloudsavestate;

	public ConfirmLoadOrSaveManager(CloudSaveState cloudsavestate, ValkyrieWithTextBox valkyrie)
	{
		currentcloudsavestate = cloudsavestate;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		BackButton = ButtonGetter.GetBackButton();
		string text = Localization.GetText(1749);
		switch (cloudsavestate)
		{
		case CloudSaveState.ConfirmSave:
			valkyrie.SetTargetAndText(Localization.GetText(1750), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(200f, 230f));
			break;
		case CloudSaveState.ConfirmLoad:
			text = Localization.GetText(1751);
			valkyrie.SetTargetAndText(Localization.GetText(1752), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(210f, 200f));
			break;
		}
		ConfirmButton = new UITextButton(text, 0.6666f);
		ConfirmButton.vLocation = new Vector2(512f, 430f);
	}

	public bool UpdateConfirmLoadOrSaveManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		bool flag = ConfirmButton.IsClicked(player.player.touchinput, new Vector2(0f, lerper.Value));
		bool flag2 = BackButton.IsClicked(player.player.touchinput, new Vector2(lerper.Value, 0f));
		if (player.inputmap.BackTapped && lerper.Value == 0f)
		{
			flag2 = true;
			player.inputmap.ConsumBackButton();
		}
		if (!Exiting && (flag2 || flag))
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			Exiting = true;
			if (flag)
			{
				if (currentcloudsavestate == CloudSaveState.ConfirmLoad)
				{
					CloudSaveManager.nextcloudsavestate = CloudSaveState.WaitingForLoad;
				}
				else if (currentcloudsavestate == CloudSaveState.ConfirmSave)
				{
					CloudSaveManager.nextcloudsavestate = CloudSaveState.WaitingForSave;
				}
			}
			else
			{
				CloudSaveManager.nextcloudsavestate = CloudSaveState.SelectSaveOrLoad;
			}
		}
		if (Exiting && lerper.Value < 1000f)
		{
			result = true;
		}
		return result;
	}

	public void DRawConfirmLoadOrSaveManager(SpriteBatch pointspritebatch)
	{
		ConfirmButton.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
		BackButton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
