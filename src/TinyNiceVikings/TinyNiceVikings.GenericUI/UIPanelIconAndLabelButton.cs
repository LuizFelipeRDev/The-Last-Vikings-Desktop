using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.GenericUI;

internal class UIPanelIconAndLabelButton : UIButton
{
	private Rectangle PANEL_RECT = new Rectangle(146, 125, 47, 59);

	private Vector2 TOP_LABEL_OFFSET = new Vector2(0f, -20f);

	private Vector2 BOTTOM_LABEL_OFFSET = new Vector2(0f, 16f);

	private Vector2 ICON_OFFSET = new Vector2(0f, 4f);

	public string topLabel = "BUY XX";

	public string topLabel2 = "HACKSILVER";

	public SpecialString bottomLabel = new SpecialString(" ", "center", CommonData.FrameTextOrangeColor);

	private string _cost = "";

	private string _purchasedAmount = "";

	private GameObject icon;

	private GameObject drawer;

	private Texture2D iconTexture;

	private Vector2 panelDrawOrigin;

	private Texture2D PanelTexture;

	public float Width => (float)PANEL_RECT.Width * scale;

	public string cost
	{
		get
		{
			return _cost;
		}
		set
		{
			_cost = value;
			bottomLabel.GetTokenByIndex(0).stringObj = _cost;
		}
	}

	public string purchasedAmount
	{
		get
		{
			return _purchasedAmount;
		}
		set
		{
			_purchasedAmount = value;
			topLabel = Localization.GetText(430) + _purchasedAmount;
		}
	}

	public UIPanelIconAndLabelButton(IconData.SPRITE icontype, int ThisButtonIndex)
	{
		PanelTexture = AssetContainer.UISheet;
		panelDrawOrigin = new Vector2((float)PANEL_RECT.Width * 0.5f, (float)PANEL_RECT.Height * 0.5f);
		drawer = new GameObject();
		drawer.DrawRect = PANEL_RECT;
		icon = new GameObject();
		icon.DrawRect = IconData.GetRectange(icontype);
		if ((icontype == IconData.SPRITE.HACKSILVER || icontype == IconData.SPRITE.HACKSILVER_NUMEROUS || icontype == IconData.SPRITE.HACKSILVER_BIG_BAG || icontype == IconData.SPRITE.HACKSILVER_SMALL) && (GameFlags.IsCNY || GameFlags.IsCNYTwo))
		{
			PanelTexture = AssetContainer.UISheetTwo;
			drawer.DrawRect = new Rectangle(733, 949, 49, 75);
			panelDrawOrigin.Y += 6f;
			switch (icontype)
			{
			case IconData.SPRITE.HACKSILVER:
				icon.DrawRect = new Rectangle(156, 581, 16, 15);
				break;
			case IconData.SPRITE.HACKSILVER_SMALL:
				icon.DrawRect = new Rectangle(156, 581, 16, 15);
				break;
			case IconData.SPRITE.HACKSILVER_BIG_BAG:
				icon.DrawRect = new Rectangle(117, 991, 22, 18);
				break;
			case IconData.SPRITE.HACKSILVER_NUMEROUS:
				icon.DrawRect = new Rectangle(108, 715, 21, 18);
				if (ThisButtonIndex == 2)
				{
					icon.DrawRect = new Rectangle(82, 991, 34, 24);
				}
				break;
			}
			switch (ThisButtonIndex)
			{
			case 0:
				drawer.DrawRect = new Rectangle(739, 873, 49, 75);
				break;
			case 1:
				drawer.DrawRect = new Rectangle(689, 873, 49, 75);
				break;
			case 2:
				drawer.DrawRect = new Rectangle(733, 949, 49, 75);
				break;
			case 3:
				drawer.DrawRect = new Rectangle(458, 650, 49, 75);
				break;
			case 4:
				drawer.DrawRect = new Rectangle(415, 180, 49, 75);
				break;
			}
			icon.SetDrawOriginToCentre();
		}
		iconTexture = IconData.GetTexture(icontype);
		icon.SetDrawOriginToCentre();
		icon.scale = scale;
		TOP_LABEL_OFFSET *= scale;
		BOTTOM_LABEL_OFFSET *= scale;
		ICON_OFFSET *= scale;
		DrawRect = PANEL_RECT;
	}

	public override void DrawButton(SpriteBatch pointspritebatch, Vector2 offset, float Alpha = 1f)
	{
		float alpha = 1f;
		if (!bActive)
		{
			alpha = 0.25f;
		}
		drawer.Draw(pointspritebatch, PanelTexture, vLocation, scale, 0f, DrawInToRectangle: true, drawer.DrawRect, alpha, Color.White, panelDrawOrigin);
		icon.vLocation = vLocation + ICON_OFFSET * Sengine.ScreenRatioUpwardsMultiplier.Y;
		icon.fAlpha = alpha;
		icon.Draw(pointspritebatch, iconTexture);
		TextFunctions.DrawJustifiedText(topLabel, scale, vLocation + TOP_LABEL_OFFSET * Sengine.ScreenRatioUpwardsMultiplier.Y, CommonData.FrameTextColor, alpha, CommonData.FrameTextFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(topLabel2, scale, vLocation + (TOP_LABEL_OFFSET + new Vector2(0f, 22f)) * Sengine.ScreenRatioUpwardsMultiplier.Y, CommonData.FrameTextColor, alpha, CommonData.FrameTextFont, pointspritebatch);
		bottomLabel.Alpha = alpha;
		bottomLabel.DrawString(pointspritebatch, vLocation + BOTTOM_LABEL_OFFSET * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}
}
