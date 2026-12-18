using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Purchase;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class HackSilverPurchaseLayout : BaseLayout
{
	private UITextButton backButton;

	private List<UIPanelIconAndLabelButton> purchaseButtons;

	private PanelContainer purchaseButtonContainer;

	private UIIconAndLabel coinsLabel;

	private UIIconAndLabel hacksilverLabel;

	public HackSilverPurchaseLayout()
	{
		purchaseButtons = PurchaseData.GetPurchaseOptions();
		purchaseButtonContainer = new PanelContainer();
		for (int i = 0; i < purchaseButtons.Count; i++)
		{
			purchaseButtonContainer.AddPanelButton(purchaseButtons[i]);
		}
		frameBox = new UITiledFramebox(purchaseButtonContainer.Width, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = Localization.GetText(1377);
		coinsLabel = new UIIconAndLabel(IconData.SPRITE.COINS);
		hacksilverLabel = new UIIconAndLabel(IconData.SPRITE.HACKSILVER_SMALL);
		yLerper.Value = (yLerper.TargetValue = frameBox.vLocation.Y);
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.SINGLE_BACK_BUTTON);
		backButton = buttons[0] as UITextButton;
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
		if (purchaseButtons == null)
		{
			return;
		}
		for (int i = 0; i < purchaseButtons.Count; i++)
		{
			UIPanelIconAndLabelButton button = purchaseButtons[i];
			if (button != null && button.bActive && button.scale > 0f)
			{
				targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(button, Vector2.Zero), button.vLocation, useReleaseTap: true, useMultiTouchTap: false));
			}
		}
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
		int gold = player.inventory.GetItemCount(LootType.Gold);
		coinsLabel.label = gold.ToString() ?? "";
		hacksilverLabel.label = player.inventory.Gipc().ToString();
		for (int j = 0; j < purchaseButtons.Count; j++)
		{
			purchaseButtons[j].bActive = gold >= PurchaseData.HACKSIVER_PURCHASE_OPTIONS[j].goldCost;
		}
		TouchInput touchinput = player.player.touchinput;
		if (lerpComplete)
		{
			if (backButton.IsClicked(touchinput, Vector2.Zero) || player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				return BUTTON_RESULT.BACK;
			}
			for (int i = 0; i < purchaseButtons.Count(); i++)
			{
				UIPanelIconAndLabelButton uIPanelIconAndLabelButton = purchaseButtons[i];
				if (uIPanelIconAndLabelButton.IsClicked(touchinput, Vector2.Zero))
				{
					int NonSaleAmmount = 0;
					int BonusPercentForSale = 0;
					LayoutSharedData.hacksilverToBePurchased = PurchaseData.HACKSIVER_PURCHASE_OPTIONS[i].GetHacksilverAmt(out NonSaleAmmount, out BonusPercentForSale);
					LayoutSharedData.realmoneyToBeSpent = PurchaseData.HACKSIVER_PURCHASE_OPTIONS[i].cost;
					return i switch
					{
						0 => BUTTON_RESULT.SPEND_REAL_MONEY_Pile_Of_HackSilver, 
						1 => BUTTON_RESULT.SPEND_REAL_MONEY_Sack_Of_Hack, 
						2 => BUTTON_RESULT.SPEND_REAL_MONEY_Stash_Of_Hacksilver, 
						3 => BUTTON_RESULT.SPEND_REAL_MONEY_Chest_Of_HackSilver, 
						4 => BUTTON_RESULT.SPEND_REAL_MONEY_GoldChest_ofHackSilver, 
						_ => BUTTON_RESULT.SPEND_REAL_MONEY_GoldChest_ofHackSilver, 
					};
				}
			}
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		if (!ShouldNotDraw())
		{
			frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
			float x = Sengine.ReferenceScreenRes.X * 0.5f;
			Vector2 vector = new Vector2(x, frameBox.GetTopScreenPos().Y + Sengine.ScreenRatioUpwardsMultiplier.Y * 100f);
			ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.SINGLE_BACK_BUTTON, buttons);
			purchaseButtonContainer.vLocation = frameBox.GetTopScreenPos() + CommonData.OffsetForPanelButtonInFramebox_HacksilverPurchase * Sengine.ScreenRatioUpwardsMultiplier.Y;
			purchaseButtonContainer.DrawPanel(pointspritebatch, Vector2.Zero);
		}
	}
}
