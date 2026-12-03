using System.Globalization;
using System.Threading.Tasks;
using AnalyticsWrapper;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.Graphics;
using Android.OS;
using Android.Views;
using GooglePlayServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using SEngine;
using SEngine.Events;
using Spring.IAPHandling;
using SpringAdvert;
using SpringSocial;
using SpringSocial.CloudSave;
using Xamarin.Facebook;

namespace TinyNiceVikings;

[Activity(Label = "The Last Vikings", Name = "tinynicevikings.MainActivity", MainLauncher = true, Icon = "@mipmap/ic_launcher", LaunchMode = LaunchMode.SingleTask, ScreenOrientation = ScreenOrientation.Landscape, ConfigurationChanges = (ConfigChanges.Density | ConfigChanges.FontScale | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.LayoutDirection | ConfigChanges.Locale | ConfigChanges.Mcc | ConfigChanges.Mnc | ConfigChanges.Navigation | ConfigChanges.Orientation | ConfigChanges.ScreenLayout | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize | ConfigChanges.Touchscreen | ConfigChanges.UiMode))]
public class MainActivity : AndroidGameActivity
{
	private Game1 game;

	private ChatReciever cReciever;

	public static AnnalyticEventsToSend m_AnnalyticEventSender;

	private const string HOCKEYAPP_APPID = "c35e2bf025fdbe83d6ff4e22086d62f5";

	private const string APPCENTER_SECRET = "c35e2bf0-25fd-be83-d6ff-4e22086d62f5";

	public const string ADMOB_APP_ID = "ca-app-pub-9653467661167700~7734300475";

	public const string ADMOB_VIDEO_ID = "ca-app-pub-9653467661167700/9211033675";

	private const string IRONSOURCE_APPKEY = "3b53e9b9";

	private IAPHandling iapHandler = null;

	public static Bitmap saveBitmap1;

	private bool bSystemLowMemory = false;

	private bool resumedAtLeastOnce = false;

	public void PopEmail()
	{
		Intent intent = new Intent("android.intent.action.SEND");
		intent.PutExtra("android.intent.extra.EMAIL", new string[1] { "support@springloadedsoftware.com" });
		intent.PutExtra("android.intent.extra.SUBJECT", "The Last Vikings - Enquiry");
		intent.PutExtra("android.intent.extra.TEXT", "Hi Springloaded, \n\nPlayer Information: \n Device Model: " + DeviceInfo.GetDeviceModel() + "\nOS version: " + DeviceInfo.GetDeviceOSVersion() + "\nRegion: " + GetDeviceRegion() + "\nApp Version: " + GetVersionCode() + "\n\nI have something I'd like to ask about this game... perhaps I want advice on how to get Viking Hero Thor!, or maybe I need some help resolving an issue, or I just want to tell you how I feel about the game! Anyway my question is as follows:\n\n\"");
		intent.SetType("message/rfc822");
		StartActivity(intent);
	}

	public string GetVersionCode()
	{
		return Application.Context.ApplicationContext.PackageManager.GetPackageInfo(Application.Context.PackageName, (PackageInfoFlags)0).VersionCode.ToString();
	}

	public string GetDeviceRegion()
	{
		return CultureInfo.CurrentCulture.ToString();
	}

	public void HandleChatRegister()
	{
		cReciever = new ChatReciever();
		IntentFilter filter = new IntentFilter("SpringLoaded.ChatRecieved")
		{
			Priority = 1000
		};
		RegisterReceiver(cReciever, filter);
	}

	private void InitCrashReporting()
	{
	}

	protected override void OnCreate(Bundle bundle)
	{
		Window.AddFlags(WindowManagerFlags.Fullscreen);
		iapHandler = new IAPHandling();
		iapHandler.SetUpIAP(this);
		base.OnCreate(bundle);
		SpringCenterManager.OnCreate(this);
		FacebookSdk.ApplicationName = "The Last Vikings";
		FacebookSdk.ApplicationId = "1591794847742833";
		DebugFlags.UsingFBFriendslist = true;
		SocialManagerMain.OnCreate_Android(this, UseFacebook: true, UseGooglePlayGames: false);
		game = new Game1();
		game.graphics.IsFullScreen = true;
		game.graphics.PreferredBackBufferHeight = game.Window.ClientBounds.Width;
		game.graphics.PreferredBackBufferWidth = game.Window.ClientBounds.Height;
		game.graphics.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
		game.graphics.ApplyChanges();
		SetContentView((View)game.Services.GetService(typeof(View)));
		InitAdvertising();
		game.Run();
		Window.DecorView.SetFitsSystemWindows(fitSystemWindows: false);
		Window.DecorView.SystemUiVisibility = (StatusBarVisibility)4102;
		GraphicsDeviceManager graphicsDeviceManager = (GraphicsDeviceManager)game.Services.GetService(typeof(IGraphicsDeviceManager));
		if (graphicsDeviceManager != null)
		{
			graphicsDeviceManager.IsFullScreen = true;
			AnalyticsWrapper.GameFlags.SetUpAnalyticsWrapper(ServiceType.AppCenter, ServiceType.FireBase, "c35e2bf0-25fd-be83-d6ff-4e22086d62f5");
			AnalyticsInit.InitializeAnalyticsWrapper(this, this, enableANRWatching: true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	protected override void OnRestart()
	{
		if (!IsFinishing)
		{
			Game1.ForceGameQuit = false;
		}
		base.OnRestart();
	}

	protected override void OnStart()
	{
		saveBitmap1 = BitmapFactory.DecodeResource(Resources, 2131099732);
		SocialManagerMain.CloudSaveImage(saveBitmap1);
		if (bSystemLowMemory)
		{
			ContentManager.ReloadGraphicsContent();
			bSystemLowMemory = false;
		}
		base.OnStart();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnResume()
	{
		AdvertManager.OnAppResume();
		CloudSaveManager.OnAppResume();
		Window.DecorView.SetFitsSystemWindows(fitSystemWindows: false);
		Window.DecorView.SystemUiVisibility = (StatusBarVisibility)4102;
		GraphicsDeviceManager graphicsDeviceManager = (GraphicsDeviceManager)game.Services.GetService(typeof(IGraphicsDeviceManager));
		if (graphicsDeviceManager == null)
		{
			base.OnResume();
			return;
		}
		graphicsDeviceManager.IsFullScreen = true;
		game.graphics.IsFullScreen = true;
		game.graphics.PreferredBackBufferHeight = game.Window.ClientBounds.Width;
		game.graphics.PreferredBackBufferWidth = game.Window.ClientBounds.Height;
		if (bSystemLowMemory)
		{
			ContentManager.ReloadGraphicsContent();
			bSystemLowMemory = false;
		}
		base.OnResume();
	}

	protected override void OnPause()
	{
		AdvertManager.OnAppPause();
		CloudSaveManager.OnAppPause();
		Game1.ForceGamePause = true;
		base.OnPause();
	}

	public override void OnConfigurationChanged(Configuration newConfig)
	{
		base.OnConfigurationChanged(newConfig);
	}

	public override void OnTrimMemory(TrimMemory level)
	{
		if (level >= TrimMemory.Background)
		{
			bSystemLowMemory = true;
			ContentManager.ReloadGraphicsContent();
		}
	}

	public async Task CallActivityAfterTime()
	{
	}

	private void InitAdvertising()
	{
		AdvertManager.Initialize(this, "3b53e9b9");
		AdvertManager.FetchVideoAds();
	}

	public override bool OnKeyDown(Keycode keyCode, KeyEvent e)
	{
		if (keyCode == Keycode.Back)
		{
			Finish();
			return true;
		}
		return base.OnKeyDown(keyCode, e);
	}

	protected override void OnActivityResult(int _requestCode, Result _resultCode, Intent _intent)
	{
		base.OnActivityResult(_requestCode, _resultCode, _intent);
		GooglePlayServicesManager.instance.OnActivityResult(_requestCode, _resultCode, _intent);
		SocialManagerMain.OnActivityResult(_requestCode, _resultCode, _intent);
		if (iapHandler != null)
		{
			iapHandler.OnActivityResult(_requestCode, _resultCode, _intent);
		}
	}

	protected override void OnPostResume()
	{
		if (resumedAtLeastOnce)
		{
			SystemResume.OnSystemResumeFromSuspended();
		}
		resumedAtLeastOnce = true;
		base.OnPostResume();
	}

	protected override void OnSaveInstanceState(Bundle outState)
	{
		SystemResume.OnSystemEnterBackground();
		base.OnSaveInstanceState(outState);
	}
}
