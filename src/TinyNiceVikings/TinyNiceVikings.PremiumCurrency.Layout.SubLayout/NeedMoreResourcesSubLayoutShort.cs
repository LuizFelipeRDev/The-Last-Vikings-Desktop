using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PremiumCurrency.Layout.SubLayout;

internal class NeedMoreResourcesSubLayoutShort : BaseSubLayout
{
	private const float ADDITIONAL_FRAME_TOP_OFFSET = 225f;

	private ButtonTopLabel buttonTopLabel;

	private UITextButton getMoreButton;

	public NeedMoreResourcesSubLayoutShort(BaseLayout layout, float height = 105f)
		: base(layout, height)
	{
		getMoreButton = new UITextButton("GHOST MERCHANT", 0.5f);
		getMoreButton.vLocation.X = 0f;
		getMoreButton.vLocation.Y = 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		buttonTopLabel = new ButtonTopLabel(new string[2] { "get more resources", "instantly" }, getMoreButton);
	}

	public override void Update(Player player)
	{
	}

	public override BUTTON_RESULT UpdateButtons(Player player)
	{
		if (getMoreButton.IsClicked(player.player.touchinput, vLocation))
		{
			return BUTTON_RESULT.GO_TO_BLACKHAND;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (getMoreButton != null && getMoreButton.bActive && getMoreButton.scale > 0f)
		{
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(getMoreButton, vLocation), vLocation + getMoreButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		base.Draw(pointspritebatch);
		vLocation.Y += 225f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		buttonTopLabel.DrawButtonTopLabel(pointspritebatch, vLocation);
		getMoreButton.DrawButton(pointspritebatch, vLocation);
	}
}
