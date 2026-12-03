using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UIIconAndLabel : GameObject
{
	private Rectangle TEXTFIELD_RECT = new Rectangle(100, 176, 43, 13);

	private Vector2 LABEL_OFFSET;

	public string label = "00";

	private IconData.SPRITE iconType;

	private GameObject icon = null;

	public float Width => (float)TEXTFIELD_RECT.Width * scale;

	public UIIconAndLabel(IconData.SPRITE _iconType)
	{
		iconType = _iconType;
		LABEL_OFFSET = new Vector2(38f, 2f);
		scale = SceneData.PixelScale;
		LABEL_OFFSET *= scale;
		if (iconType != IconData.SPRITE.NONE)
		{
			icon = new GameObject();
			icon.DrawRect = IconData.GetRectange(iconType);
			icon.SetDrawOriginToCentre();
			icon.scale = scale;
		}
	}

	public void DrawIconAndLabel(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, vLocation + Offset, new Vector2(scale, scale), 0f, TEXTFIELD_RECT, 1f, Color.White);
		if (icon != null)
		{
			icon.Draw(pointspritebatch, IconData.GetTexture(iconType), vLocation + Offset + new Vector2((3f + (float)icon.DrawRect.Width / 2f) * scale, (float)TEXTFIELD_RECT.Height / 2f * scale));
		}
		TextFunctions.DrawTextWithDropShadow(label, scale, vLocation + LABEL_OFFSET * Sengine.ScreenRationReductionMultiplier + Offset, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}
