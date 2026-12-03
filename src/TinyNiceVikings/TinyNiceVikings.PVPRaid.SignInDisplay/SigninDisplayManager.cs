using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

namespace TinyNiceVikings.PVPRaid.SignInDisplay;

internal class SigninDisplayManager
{
	private PixonaSignInManager pixonasigninmanager;

	public SigninDisplayManager(Player player)
	{
		pixonasigninmanager = new PixonaSignInManager(player, _UseBlackOverlay: true);
	}

	public bool UpdateSigninDisplayManager(float DeltaTime, TouchInput touchinput, Player player)
	{
		pixonasigninmanager.UpdatePixonaSignInManager(DeltaTime, out var FullyExitNow, player, out var _);
		return FullyExitNow;
	}

	public void DrawSigninDisplayManager(SpriteBatch pointspritebatch)
	{
		pixonasigninmanager.DrawPixonaSignInManager(pointspritebatch, Vector2.Zero);
	}
}
