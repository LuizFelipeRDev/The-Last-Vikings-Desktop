using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class CurrencyDisplay : GameObject
{
	private Vector2 TEXTOFFSET = new Vector2(0f, 17f);

	private Vector2 ICONOFFSET = new Vector2(215f, 26f);

	private int currencyAmount = 0;

	private string currencyType = "";

	private GameObject background;

	private Vector2 backgroundScale;

	private BaseLayout layoutRef;

	private UIIconAndLabel numberDisplay;

	private GameObject icon;

	private IconData.SPRITE iconType;

	private string label;

	public CurrencyDisplay(IconData.SPRITE _iconType, BaseLayout _layoutRef, string _label = "")
	{
		if (_label != "")
		{
			label = _label;
		}
		else
		{
			label = Localization.GetText(1569);
		}
		scale = SceneData.PixelScale;
		iconType = _iconType;
		icon = IconData.MakeIcon(iconType);
		icon.scale = scale;
		layoutRef = _layoutRef;
		background = new GameObject();
		background.DrawRect = Game1.WHitePixelRect;
		background.DrawOrigin.X = (float)background.DrawRect.Width / 2f;
		background.DrawOrigin.Y = 0f;
		background.SetAllColours(10f / 51f, 0.1764706f, 12f / 85f);
		backgroundScale = new Vector2(layoutRef.frameBox.GetTotalWidth() - 98f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		numberDisplay = new UIIconAndLabel(IconData.SPRITE.NONE);
		numberDisplay.vLocation.X = 60f;
		numberDisplay.vLocation.Y = 7f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TEXTOFFSET.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		ICONOFFSET.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateCurrencyDisplay(int amt)
	{
		currencyAmount = amt;
		numberDisplay.label = currencyAmount.ToString();
	}

	public void DrawCurrencyDisplay(SpriteBatch pointspritenbatch, Vector2 offset)
	{
		background.Draw(pointspritenbatch, AssetContainer.SpriteSheet, vLocation + offset, backgroundScale);
		TextFunctions.DrawTextWithDropShadow(label, scale, vLocation + offset + TEXTOFFSET, CommonData.FrameTextOrangeColor, 1f, CommonData.FrameTextFont, pointspritenbatch, DrawWithDropShadow: false, RightJustified: false);
		numberDisplay.DrawIconAndLabel(pointspritenbatch, vLocation + offset);
		icon.Draw(pointspritenbatch, IconData.GetTexture(iconType), vLocation + offset + ICONOFFSET);
	}
}
