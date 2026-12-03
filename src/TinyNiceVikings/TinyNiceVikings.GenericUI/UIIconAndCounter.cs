using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UIIconAndCounter : GameObject
{
	public new Vector2 vLocation = Vector2.Zero;

	public int currentCount = 0;

	public int totalCount = 0;

	public float iconScale = 1f;

	private IconData.SPRITE iconType;

	private Vector2 counterOffset;

	private Vector2 iconDrawOrigin;

	public UIIconAndCounter(IconData.SPRITE _iconType)
	{
		scale = SceneData.PixelScale;
		iconType = _iconType;
		counterOffset.X = 30f;
		counterOffset.Y = -10f;
		Rectangle rectange = IconData.GetRectange(iconType);
		iconDrawOrigin = new Vector2((float)rectange.Width / 2f, (float)rectange.Height / 2f);
	}

	public void DrawIconAndCounter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, IconData.GetTexture(iconType), vLocation + Offset, scale * iconScale, 0f, DrawInToRectangle: true, IconData.GetRectange(iconType), 1f, Color.White, iconDrawOrigin);
		Vector2 zero = Vector2.Zero;
		SpringFont frameTextFont = CommonData.FrameTextFont;
		TextFunctions.DrawTextWithDropShadow(": ", scale, vLocation + counterOffset + Offset, CommonData.FrameTextColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		string text = currentCount.ToString();
		zero.X += SpringFontUtil.MeasureString(": ", frameTextFont).X * scale;
		TextFunctions.DrawTextWithDropShadow(text, scale, vLocation + counterOffset + Offset + zero, (currentCount >= totalCount) ? CommonData.FrameTextGreenColor : CommonData.FrameTextRedColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		zero.X += SpringFontUtil.MeasureString(text, frameTextFont).X * scale;
		TextFunctions.DrawTextWithDropShadow("/" + totalCount, scale, vLocation + counterOffset + Offset + zero, CommonData.FrameTextColor, 1f, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
