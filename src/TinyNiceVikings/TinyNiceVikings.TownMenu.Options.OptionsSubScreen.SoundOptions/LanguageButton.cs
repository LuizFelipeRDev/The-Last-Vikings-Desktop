using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class LanguageButton
{
	private UITextButton LANGUAGE;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private float Timer;

	public LanguageButton()
	{
		LANGUAGE = new UITextButton("Language".ToUpper());
		LANGUAGE.vLocation = new Vector2(768f, 625f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		Timer = 0f;
		Offset = new Vector2(0f, lerper.Value);
	}

	public void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 2f);
	}

	public void LerpIn()
	{
		lerper.SetLerp(SetStartingSize: false, -1024f, 0f, 2f);
	}

	public bool UpdateLanguageButton(float DeltaTime, Player player)
	{
		bool result = false;
		if (Timer < 0.4f)
		{
			Timer += DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Offset = new Vector2(0f, lerper.Value);
			if (lerper.Value == 0f)
			{
				result = LANGUAGE.IsClicked(player.player.touchinput, Vector2.Zero);
			}
		}
		return result;
	}

	public void DrawLanguageButton()
	{
		LANGUAGE.DrawButton(AssetContainer.pointspritebatch, Offset);
	}
}
