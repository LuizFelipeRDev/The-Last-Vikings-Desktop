using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Purchase;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class GoldExchangeLayout : BaseLayout
{
	private UIIconAndLabel hacksilverLabel;

	private UIIconAndLabel goldLabel;

	private UITextButton backButton;

	private UIIconButton buyHacksilverButton;

	private List<UIPanelIconAndLabelButton> purchaseButtons;

	private PanelContainer purchaseButtonContainer;

	public GoldExchangeLayout()
	{
		purchaseButtons = PurchaseData.GetPurchaseOptions(PurchaseData.PURCHASE_OPTIONS.GOLD_PURCHASE);
		purchaseButtonContainer = new PanelContainer();
		foreach (UIPanelIconAndLabelButton purchaseButton in purchaseButtons)
		{
			purchaseButtonContainer.AddPanelButton(purchaseButton);
		}
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = "GOLD EXCHANGE";
		hacksilverLabel = new UIIconAndLabel(IconData.SPRITE.HACKSILVER_SMALL);
		goldLabel = new UIIconAndLabel(IconData.SPRITE.COINS);
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.SINGLE_BACK_BUTTON);
		backButton = buttons[0] as UITextButton;
		buyHacksilverButton = new UIIconButton(IconData.GetRectange(IconData.SPRITE.BUY_HACKSILVER), IconData.GetTexture(IconData.SPRITE.BUY_HACKSILVER));
		buyHacksilverButton.scaleVec.X *= 0.7f;
		initialYValue = frameBox.vLocation.Y;
	}

	private void DisableButtonIfPlayerCannotAfford(Player player)
	{
		foreach (UIPanelIconAndLabelButton purchaseButton in purchaseButtons)
		{
			if (int.Parse(purchaseButton.cost) > player.inventory.Gipc())
			{
				purchaseButton.bActive = false;
			}
			else
			{
				purchaseButton.bActive = true;
			}
		}
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		DisableButtonIfPlayerCannotAfford(player);
		goldLabel.label = player.inventory.GetItemCount(LootType.Gold).ToString();
		hacksilverLabel.label = player.inventory.Gipc().ToString();
		TouchInput touchinput = player.player.touchinput;
		if (lerpComplete)
		{
			if (backButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BACK;
			}
			if (buyHacksilverButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BUY_HACKSILVER;
			}
			foreach (UIPanelIconAndLabelButton purchaseButton in purchaseButtons)
			{
				if (purchaseButton.IsClicked(touchinput, Vector2.Zero))
				{
					LayoutSharedData.hacksilverToSpend = int.Parse(purchaseButton.cost);
					LayoutSharedData.goldToBeReceived = int.Parse(purchaseButton.purchasedAmount);
					return BUTTON_RESULT.CONFIRMATION_FOR_BUYING_SEATS;
				}
			}
		}
		return BUTTON_RESULT.NONE;
	}

	public List<UIPanelIconAndLabelButton> GetButtons()
	{
		return purchaseButtons;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn())
		{
			return;
		}
		base.AddKeyboardFocusTargets(targets);
		if (buyHacksilverButton != null && buyHacksilverButton.bActive && buyHacksilverButton.scale > 0f)
		{
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(buyHacksilverButton, Vector2.Zero), buyHacksilverButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
		if (purchaseButtons != null)
		{
			for (int i = 0; i < purchaseButtons.Count; i++)
			{
				UIPanelIconAndLabelButton button = purchaseButtons[i];
				if (button != null && button.bActive && button.scale > 0f)
				{
					targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(button, Vector2.Zero), button.vLocation, useReleaseTap: true, useMultiTouchTap: false));
				}
			}
		}
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		if (!ShouldNotDraw())
		{
			frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
			ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.SINGLE_BACK_BUTTON, buttons);
			purchaseButtonContainer.vLocation = frameBox.GetTopScreenPos() + CommonData.OffsetForPanelButtonInFramebox_GoldPurchase * Sengine.ScreenRatioUpwardsMultiplier.Y;
			purchaseButtonContainer.DrawPanel(pointspritebatch, Vector2.Zero);
			Vector2 topLeft = Vector2.Zero;
			Vector2 bottomright = Vector2.Zero;
			frameBox.GetCorners(out topLeft, out bottomright);
			buyHacksilverButton.vLocation.X = bottomright.X - 115f;
			buyHacksilverButton.vLocation.Y = topLeft.Y + 275f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			buyHacksilverButton.DrawButton(pointspritebatch, Vector2.Zero);
		}
	}
}
