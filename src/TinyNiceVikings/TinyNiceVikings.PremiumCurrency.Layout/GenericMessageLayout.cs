using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class GenericMessageLayout : BaseLayout
{
	private UITextButton backButton;

	private FrameSpecialStringPlacementManager frameStrings;

	public GenericMessageLayout()
	{
		frameBox = new UITiledFramebox(5, 3, SceneData.PixelScale);
		frameBox.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frameBox.vLocation.Y = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "TITLE";
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.SINGLE_BACK_BUTTON);
		backButton = buttons[0] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
	}

	public void SetTitle(string title)
	{
		frameBox.title = title;
	}

	public void SetText(string[] strings)
	{
		List<SpecialString> list = new List<SpecialString>();
		foreach (string formattedString in strings)
		{
			list.Add(new SpecialString(formattedString, "center", CommonData.FrameTextColor));
		}
		frameStrings = new FrameSpecialStringPlacementManager(list, this, FrameSpecialStringPlacementManager.ALIGNMENT.CENTER);
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		if (backButton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			return BUTTON_RESULT.BACK;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		if (frameStrings != null)
		{
			frameStrings.DrawStrings(pointspritebatch);
		}
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.SINGLE_BACK_BUTTON, buttons);
	}
}
