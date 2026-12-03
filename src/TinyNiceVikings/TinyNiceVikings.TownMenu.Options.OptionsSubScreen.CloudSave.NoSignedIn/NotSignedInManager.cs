using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.NoSignedIn;

internal class NotSignedInManager
{
	private bool IsExiting;

	public bool ExitNow;

	private float ExitTimer_Hack;

	private LerpHandler_Float lerper;

	private UITextButton backbutton;

	public NotSignedInManager(ValkyrieWithTextBox valkyriewithtextbox)
	{
		valkyriewithtextbox.SetTargetAndText(Localization.GetText(1746), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(200f, 300f));
		IsExiting = false;
		ExitNow = false;
		ExitTimer_Hack = 0f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -300f, 0f, 3f);
		backbutton = ButtonGetter.GetBackButton();
	}

	public bool UpdateNotSignedInManager(Player player, ValkyrieWithTextBox valkyriewithtextbox, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (!IsExiting)
		{
			if (lerper.Value == 0f && (backbutton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped))
			{
				player.inputmap.ConsumBackButton();
				IsExiting = true;
				result = true;
				valkyriewithtextbox.FlyOff();
				lerper.SetLerp(SetStartingSize: false, 0f, -300f, 3f);
			}
		}
		else
		{
			ExitTimer_Hack += DeltaTime;
			if (Sengine.WorldOriginandScale.Y > -340f || ExitTimer_Hack > 1f)
			{
				ExitNow = true;
			}
		}
		return result;
	}

	public void DrawNotSignedInManager(SpriteBatch pointspritebatch)
	{
		backbutton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
