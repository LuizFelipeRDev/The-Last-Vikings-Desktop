using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class CommonData
{
	public static Color FrameTextColor = new Color(101, 95, 84);

	public static Color FrameTextOrangeColor = new Color(176, 135, 61);

	public static Color FrameTextRedColor = new Color(170, 35, 35);

	public static Color FrameTextGreenColor = new Color(61, 255, 61);

	public static SpringFont FrameTextFont = AssetContainer.PixelFont;

	public static string FrameTextColorTag = "[COLOR]0x655f54";

	public static string FrameTextOrangeColorTag = "[COLOR]0xb0873d";

	public static string FrameTextRedColorTag = "[COLOR]0xff3d3d";

	public static string FrameTextGreenColorTag = "[COLOR]0x3dff3d";

	public static Vector2 OffsetForPanelButtonInFramebox_HacksilverPurchase = new Vector2(0f, 180f);

	public static Vector2 OffsetForPanelButtonInFramebox_GoldPurchase = new Vector2(0f, 150f);

	public static Vector2 FrameboxInitialPosBottomOfScreen = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y * 1.5f);

	public static Vector2 FrameboxInitialPosTopOfScreen = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, (0f - Sengine.ReferenceScreenRes.Y) * 0.5f);
}
