using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.CloudSaveErrorScreen;

internal class CloudSaveErrorManager
{
	internal static ServerRequestErrorType errortype;

	internal static CloudSaveState stateerrororiginatedfrom;

	private UITextButton OKButton;

	private LerpHandler_Float lerper;

	private bool Exiting;

	public CloudSaveErrorManager(CloudSaveState cloudsavestate, ValkyrieWithTextBox valkyrie)
	{
		OKButton = ButtonGetter.GetOKButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
		Exiting = false;
		string text = Localization.GetText(1755);
		switch (errortype)
		{
		case ServerRequestErrorType.ServerTimeOut:
			text = Localization.GetText(1756);
			break;
		case ServerRequestErrorType.NoInternet:
			text = Localization.GetText(1757);
			break;
		case ServerRequestErrorType.NoCloudSaveWasFoundToDownload:
			text = Localization.GetText(1758);
			break;
		case ServerRequestErrorType.LocalGamesideTimeOut:
			text = Localization.GetText(1759);
			break;
		}
		valkyrie.SetTargetAndText(text, SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(300f, 250f));
	}

	public bool UpdateCloudSaveErrorManager(Player player, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (!Exiting && lerper.Value < 10f)
		{
			bool flag = OKButton.IsClicked(player.player.touchinput, new Vector2(lerper.Value, 0f));
			if (player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				flag = true;
			}
			if (flag)
			{
				lerper.SetLerp(SetStartingSize: true, 0f, 512f, 3f);
				Exiting = true;
			}
		}
		if (Exiting && lerper.Value > 400f)
		{
			result = true;
		}
		return result;
	}

	public void DrawCloudSaveErrorManager(SpriteBatch pointspritebatch)
	{
		OKButton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
