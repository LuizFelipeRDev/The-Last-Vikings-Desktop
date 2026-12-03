using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UILabelAndCounter : GameObject
{
	public int currentCount = 0;

	public int totalCount = 0;

	public float iconScale = 1f;

	private string label;

	public UILabelAndCounter(string _label)
	{
		scale = SceneData.PixelScale;
		label = _label;
	}

	public void DrawIconAndCounter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Vector2 zero = Vector2.Zero;
		SpringFont frameTextFont = CommonData.FrameTextFont;
		string text = label + ": ";
		TextFunctions.DrawTextWithDropShadow(text, scale, vLocation + Offset, CommonData.FrameTextColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		string text2 = currentCount.ToString();
		zero.X += SpringFontUtil.MeasureString(text, frameTextFont).X * scale;
		TextFunctions.DrawTextWithDropShadow(text2, scale, vLocation + Offset + zero, (currentCount >= totalCount) ? CommonData.FrameTextGreenColor : CommonData.FrameTextRedColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		zero.X += SpringFontUtil.MeasureString(text2, frameTextFont).X * scale;
		TextFunctions.DrawTextWithDropShadow("/" + totalCount, scale, vLocation + Offset + zero, CommonData.FrameTextColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
