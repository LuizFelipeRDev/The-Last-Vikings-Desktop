using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class ButtonManager
{
	public static List<UIButton> CreateButtons(BUTTON_LAYOUT layout)
	{
		List<UIButton> list = new List<UIButton>();
		switch (layout)
		{
		case BUTTON_LAYOUT.YES_AND_NO:
			list.Add(new UITextButton(Localization.GetText(1492)));
			list.Add(new UITextButton(Localization.GetText(962)));
			break;
		case BUTTON_LAYOUT.SINGLE_BACK_BUTTON:
			list.Add(new UITextButton(Localization.GetText(432)));
			break;
		case BUTTON_LAYOUT.MERCENARIES_BUTTONS:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(1393)));
			list.Add(new UIIconButton(IconData.GetRectange(IconData.SPRITE.BUY_HACKSILVER), IconData.GetTexture(IconData.SPRITE.BUY_HACKSILVER)));
			break;
		case BUTTON_LAYOUT.BACK_AND_REPAIR:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(1394)));
			break;
		case BUTTON_LAYOUT.BACK_AND_MERGE:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(1)));
			break;
		case BUTTON_LAYOUT.BACK_AND_MERGE_AND_SELL:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(1384)));
			list.Add(new UITextButton(Localization.GetText(1)));
			break;
		case BUTTON_LAYOUT.BACK_AND_SELL:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(1384)));
			break;
		case BUTTON_LAYOUT.BACK_AND_YES:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UITextButton(Localization.GetText(962)));
			break;
		case BUTTON_LAYOUT.BACK_AND_GOLDEXCHANGE:
			list.Add(new UITextButton(Localization.GetText(432)));
			list.Add(new UIIconButton(IconData.GetRectange(IconData.SPRITE.COINS), IconData.GetTexture(IconData.SPRITE.COINS)));
			break;
		}
		return list;
	}

	public static void Draw(UITiledFramebox framebox, SpriteBatch pointspritebatch, BUTTON_LAYOUT layout, List<UIButton> buttonList)
	{
		switch (layout)
		{
		case BUTTON_LAYOUT.YES_AND_NO:
		{
			float x14 = framebox.GetTopScreenPos().X;
			float y8 = framebox.GetBottomRightScreenPos().Y - Sengine.ScreenRatioUpwardsMultiplier.Y * 40f;
			buttonList[0].vLocation = new Vector2(x14 - 115f, y8);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x14 + 115f, y8);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.SINGLE_BACK_BUTTON:
		{
			float y7 = framebox.GetBottomRightScreenPos().Y;
			float x13 = framebox.GetTopLeftScreenPos().X;
			buttonList[0].vLocation = new Vector2(x13 + 130f, y7 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.MERCENARIES_BUTTONS:
		{
			Vector2 vector = new Vector2(framebox.GetTopScreenPos().X, framebox.GetBottomRightScreenPos().Y - 120f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].vLocation = vector - new Vector2(160f, 0f);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = vector;
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[2].vLocation = vector + new Vector2(160f, 0f);
			buttonList[2].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_REPAIR:
		{
			float y6 = framebox.GetBottomRightScreenPos().Y;
			float x11 = framebox.GetTopLeftScreenPos().X;
			float x12 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x11 + 130f, y6 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x12 - 140f, y6 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_MERGE:
		{
			float y5 = framebox.GetBottomRightScreenPos().Y;
			float x9 = framebox.GetTopLeftScreenPos().X;
			float x10 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x9 + 130f, y5 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x10 - 140f, y5 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_MERGE_AND_SELL:
		{
			float y4 = framebox.GetBottomRightScreenPos().Y;
			float x7 = framebox.GetTopLeftScreenPos().X;
			float x8 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x7 + 130f, y4 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x7 - 6f + (x8 - x7) / 2f, y4 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[2].vLocation = new Vector2(x8 - 140f, y4 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[2].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_SELL:
		{
			float y3 = framebox.GetBottomRightScreenPos().Y;
			float x5 = framebox.GetTopLeftScreenPos().X;
			float x6 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x5 + 130f, y3 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x6 - 130f, y3 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_YES:
		{
			float y2 = framebox.GetBottomRightScreenPos().Y;
			float x3 = framebox.GetTopLeftScreenPos().X;
			float x4 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x3 + 130f, y2 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x4 - 130f, y2 - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		case BUTTON_LAYOUT.BACK_AND_GOLDEXCHANGE:
		{
			float y = framebox.GetBottomRightScreenPos().Y;
			float x = framebox.GetTopLeftScreenPos().X;
			float x2 = framebox.GetBottomRightScreenPos().X;
			buttonList[0].vLocation = new Vector2(x + 130f, y - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[0].DrawButton(pointspritebatch, Vector2.Zero);
			buttonList[1].vLocation = new Vector2(x2 - 130f, y - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			buttonList[1].DrawButton(pointspritebatch, Vector2.Zero);
			break;
		}
		}
	}
}
