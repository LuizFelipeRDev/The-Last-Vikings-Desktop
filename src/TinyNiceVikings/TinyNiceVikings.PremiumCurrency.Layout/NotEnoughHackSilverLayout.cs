using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class NotEnoughHackSilverLayout : BaseLayout
{
	private UITextButton backButton;

	private UIIconButton hacksilverButton;

	private FrameSpecialStringPlacementManager frameSpecialStringsManager;

	public NotEnoughHackSilverLayout(string title, string[] description)
	{
		frameBox = new UITiledFramebox(5, 3, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = title;
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.SINGLE_BACK_BUTTON);
		backButton = buttons[0] as UITextButton;
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		ProcessSpecialString(description);
		hacksilverButton = new UIIconButton(IconData.GetRectange(IconData.SPRITE.BUY_HACKSILVER), IconData.GetTexture(IconData.SPRITE.BUY_HACKSILVER));
		hacksilverButton.scaleVec.X *= 0.7f;
	}

	public void ProcessSpecialString(string[] description)
	{
		List<SpecialString> list = new List<SpecialString>();
		foreach (string formattedString in description)
		{
			list.Add(new SpecialString(formattedString, "center", CommonData.FrameTextColor));
		}
		frameSpecialStringsManager = new FrameSpecialStringPlacementManager(list, this, FrameSpecialStringPlacementManager.ALIGNMENT.CENTER);
	}

	public void SetTitle(string _title)
	{
		frameBox.title = _title;
	}

	public void SetDescription(string[] description)
	{
		ProcessSpecialString(description);
	}

	public override void LerpIn()
	{
		base.LerpIn();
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
			if (backButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BACK;
			}
			if (hacksilverButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BUY_HACKSILVER;
			}
		}
		return BUTTON_RESULT.NONE;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn())
		{
			return;
		}
		base.AddKeyboardFocusTargets(targets);
		if (hacksilverButton != null && hacksilverButton.bActive && hacksilverButton.scale > 0f)
		{
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(hacksilverButton, Vector2.Zero), hacksilverButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		if (!ShouldNotDraw())
		{
			frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
			frameSpecialStringsManager.DrawStrings(pointspritebatch);
			Vector2 topScreenPos = frameBox.GetTopScreenPos();
			hacksilverButton.vLocation.X = topScreenPos.X;
			hacksilverButton.vLocation.Y = topScreenPos.Y + 180f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			hacksilverButton.DrawButton(pointspritebatch, Vector2.Zero);
			ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.SINGLE_BACK_BUTTON, buttons);
		}
	}
}
