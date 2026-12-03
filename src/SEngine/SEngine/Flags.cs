using Microsoft.Xna.Framework;

namespace SEngine;

public class Flags
{
	public static bool BlockOrientationChange = false;

	public static bool Platform_DualScreen = false;

	public static bool PlatformIs3DS = false;

	public static bool PlatformIsHalf_NativeSplitScreen = false;

	public static bool PlatformIsWiiU = false;

	public static bool PlatformIsWindows = false;

	public static bool PlatformIsAndroid = false;

	public static bool PlatformIsMobile = false;

	public static bool PlatformIsSteam = false;

	public static bool PlatformIsIOS = false;

	public static bool PlatformIsDefaultPortrait = true;

	public static bool PlatformIsSwitch = false;

	public static bool PlatformIsPS4 = false;

	public static bool PlatformIsMac = false;

	public static bool PlatformUsesAsyncSaveLoad = false;

	public static Vector2 ScreenOffset;

	public static bool UseTextRatioMultiplier = true;

	public static int WindowsScreenResZoom_For3DS = 1;

	public static void SetPlatformOrientationForReferenceScreenRes(bool IsPortrait)
	{
		PlatformIsDefaultPortrait = IsPortrait;
		Sengine.ReferenceScreenRes = new Vector2(1024f, 768f);
	}

	internal static void SetPlatform()
	{
		// Desktop port: this build targets Windows (DesktopGL).
		PlatformIsWindows = true;
		PlatformIsMobile = false;
		PlatformIsAndroid = false;
	}

	public static PlatformName GetActivePlatform()
	{
		return PlatformName.WINDOWS_DevelopmentBuild;
	}
}
