using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.TownMenu.HeadingsManager;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class PixonaManager
{
	private bool Exiting;

	private PixonaSignInManager signinmanager;

	private PixonaIsNotOutYet_Manager pixonalaunchmessage;

	private bool ShowSpecialLaunchMessage;

	public PixonaManager(Player player)
	{
		ScreenHeadingManager.ForceOffScreen = true;
		Exiting = false;
		signinmanager = new PixonaSignInManager(player, _UseBlackOverlay: false);
		MenuCameraManager.SetCameraForCredits();
		if (FlagSettings.BlockPixona)
		{
			ShowSpecialLaunchMessage = true;
		}
		if (ShowSpecialLaunchMessage)
		{
			pixonalaunchmessage = new PixonaIsNotOutYet_Manager();
		}
	}

	public bool UpdatePixonaManager(TouchInput touchinput, float DeltaTime, out bool StartedExit, Player player)
	{
		bool result = false;
		StartedExit = false;
		bool FullyExitNow = false;
		bool flag = false;
		if (ShowSpecialLaunchMessage)
		{
			FullyExitNow = pixonalaunchmessage.UpdateixonaIsNotOutYet_Manager(DeltaTime, player, ref StartedExit);
		}
		else
		{
			flag = signinmanager.UpdatePixonaSignInManager(DeltaTime, out FullyExitNow, player, out StartedExit);
		}
		if (!Exiting && flag)
		{
			MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
			StartedExit = true;
			ScreenHeadingManager.ForceOnScreen = true;
			touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			Exiting = true;
		}
		if (FullyExitNow)
		{
			result = true;
		}
		return result;
	}

	public void DrawPixonaManager(SpriteBatch pointspritebatch)
	{
		if (ShowSpecialLaunchMessage)
		{
			pixonalaunchmessage.DrawPixonaIsNotOutYet_Manager(pointspritebatch);
		}
		else
		{
			signinmanager.DrawPixonaSignInManager(pointspritebatch, Vector2.Zero);
		}
	}
}
