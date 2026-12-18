using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;

namespace TinyNiceVikings.PremiumCurrency.Layout.SubLayout;

internal class NeedMoreGoldSubLayoutShort : BaseSubLayout
{
	private const float ADDITIONAL_FRAME_TOP_OFFSET = 75f;

	private ButtonTopLabel buttonTopLabel;

	private UIIconButton getMoreButton;

	public NeedMoreGoldSubLayoutShort(BaseLayout layout, float height = 100f)
		: base(layout, height)
	{
		getMoreButton = new UIIconButton(IconData.GetRectange(IconData.SPRITE.BUY_GOLD), IconData.GetTexture(IconData.SPRITE.BUY_GOLD));
		getMoreButton.vLocation.X = 0f;
		getMoreButton.vLocation.Y = 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		getMoreButton.scaleVec.X *= 0.7f;
		buttonTopLabel = new ButtonTopLabel(new string[2] { "get more gold", "instantly" }, getMoreButton);
	}

	public void SetRequiredGold(int gold)
	{
	}

	public override void Update(Player player)
	{
	}

	public override BUTTON_RESULT UpdateButtons(Player player)
	{
		if (getMoreButton.IsClicked(player.player.touchinput, vLocation) && !FlagSettings.BlockConvertingCurrenyToGold)
		{
			return BUTTON_RESULT.GET_MORE_GOLD;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!FlagSettings.BlockConvertingCurrenyToGold && getMoreButton != null && getMoreButton.bActive && getMoreButton.scale > 0f)
		{
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(getMoreButton, vLocation), vLocation + getMoreButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		base.Draw(pointspritebatch);
		vLocation.Y += 75f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		buttonTopLabel.DrawButtonTopLabel(pointspritebatch, vLocation);
		getMoreButton.DrawButton(pointspritebatch, vLocation);
	}
}
