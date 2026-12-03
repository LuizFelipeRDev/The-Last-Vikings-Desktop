using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.BeachBattle.NotACheckpoint;

internal class TutorialForFirstBeach
{
	private ValkyrieWithTextBox valkyriewithtextbox;

	private bool Exiting;

	public TutorialForFirstBeach()
	{
		valkyriewithtextbox = new ValkyrieWithTextBox(Localization.GetText(155), new Vector2(800f, 1200f), new Vector2(100f, 200f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
	}

	public bool UpdateTutorialForFirstBeach(float DeltaTime, Player player)
	{
		bool result = valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime);
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !Exiting && valkyriewithtextbox.AutoCompletText())
		{
			Exiting = true;
			valkyriewithtextbox.FlyOff();
		}
		return result;
	}

	public void DrawTutorialForFirstBeach(SpriteBatch pointspritebatch)
	{
		valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
