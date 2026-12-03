using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class ConfirmationLayout : BaseLayout
{
	private UITextButton yesButton;

	private UITextButton noButton;

	public string additionalLine = " ";

	private List<SpecialString> displayStrings;

	private bool notEnoughHacksilver = false;

	public ConfirmationLayout(string _additionalLine)
	{
		additionalLine = _additionalLine;
		frameBox = new UITiledFramebox(5, 3, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = "CONFIRM";
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.YES_AND_NO);
		noButton = buttons[0] as UITextButton;
		yesButton = buttons[1] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		displayStrings = new List<SpecialString>
		{
			new SpecialString("ARE YOU SURE YOU WANT TO SPEND", "center", CommonData.FrameTextColor),
			null,
			null
		};
	}

	public override void LerpIn()
	{
		base.LerpIn();
		displayStrings[1] = new SpecialString(LayoutSharedData.hacksilverToSpend + " [ICON]", "center", CommonData.FrameTextOrangeColor, IconData.SPRITE.HACKSILVER_SMALL);
		displayStrings[2] = new SpecialString(additionalLine, "center", CommonData.FrameTextColor);
	}

	public override void LerpOut()
	{
		base.LerpOut();
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		TouchInput touchinput = player.player.touchinput;
		if (lerpComplete)
		{
			if (yesButton.IsClicked(touchinput, Vector2.Zero))
			{
				if (!notEnoughHacksilver)
				{
					return BUTTON_RESULT.SPEND_PREMIUM_MONEY;
				}
				return BUTTON_RESULT.BUY_HACKSILVER;
			}
			if (noButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.NO;
			}
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		if (ShouldNotDraw())
		{
			return;
		}
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		float x = Sengine.ReferenceScreenRes.X * 0.5f;
		Vector2 offset = new Vector2(x, frameBox.GetTopScreenPos().Y + Sengine.ScreenRatioUpwardsMultiplier.Y * 90f);
		float num = 30f;
		foreach (SpecialString displayString in displayStrings)
		{
			displayString.DrawString(pointspritebatch, offset);
			offset.Y += num * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.YES_AND_NO, buttons);
	}
}
