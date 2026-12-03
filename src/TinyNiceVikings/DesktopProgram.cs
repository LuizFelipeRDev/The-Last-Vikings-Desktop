using System;
using AnalyticsWrapper;
using Spring.IAPHandling;
using SpringSocial;

namespace TinyNiceVikings;

/// <summary>
/// Desktop entry point. Mirrors the initialization that MainActivity performs
/// on Android, minus every platform service that has no desktop equivalent.
/// </summary>
internal static class DesktopProgram
{
	[STAThread]
	private static void Main(string[] args)
	{
		SpringCenterManager.OnCreate(null);
		SocialManagerMain.OnCreate_Android(null, UseFacebook: false, UseGooglePlayGames: false);
		SocialManagerMain.CloudSaveImage(null);
		new IAPHandling().SetUpIAP(null);
		AnalyticsWrapper.GameFlags.SetUpAnalyticsWrapper(ServiceType.None, ServiceType.None);
		AnalyticsInit.InitializeAnalyticsWrapper(null, null, enableANRWatching: false);

		Game1 game = new Game1();
		game.graphics.PreferredBackBufferWidth = 1280;
		game.graphics.PreferredBackBufferHeight = 720;
		game.graphics.IsFullScreen = false;
		game.graphics.ApplyChanges();
		game.Window.Title = "The Last Vikings";
		game.Window.AllowUserResizing = true;

		game.Run();
	}
}
