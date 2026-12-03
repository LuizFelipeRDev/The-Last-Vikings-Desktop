using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.SignInToGC;

internal class SignInToGCManager
{
	private SignInToGCButtonManager signinbutton;

	public SignInToGCManager()
	{
		signinbutton = new SignInToGCButtonManager();
	}

	public bool UpdateSignInToGCManager(Vector2 Offset, float DeltaTime, Player player, bool Exiting)
	{
		bool flag = false;
		flag = signinbutton.UpdateSignInToGCButtonManager(Offset, DeltaTime, player);
		if (Exiting)
		{
			flag = false;
		}
		return flag;
	}

	public void ExitScreen()
	{
		signinbutton.ExitScreen();
	}

	public void DrawSignInToGCManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		signinbutton.DrawSignInToGCButtonManager(pointspritebatch, Offset);
	}
}
