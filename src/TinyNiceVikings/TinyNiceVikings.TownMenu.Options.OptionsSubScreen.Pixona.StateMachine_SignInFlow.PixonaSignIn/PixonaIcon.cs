using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

internal class PixonaIcon : GameObject
{
	public PixonaIcon(bool IsBig = false)
	{
		DrawRect = new Rectangle(128, 125, 16, 16);
		if (IsBig)
		{
			scale = 3f;
			DrawRect = new Rectangle(621, 288, 32, 32);
		}
		SetDrawOriginToCentre();
	}
}
