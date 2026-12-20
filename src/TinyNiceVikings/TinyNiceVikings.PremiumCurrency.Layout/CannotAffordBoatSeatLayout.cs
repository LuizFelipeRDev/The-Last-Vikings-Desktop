using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout.SubLayout;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class CannotAffordBoatSeatLayout : BaseLayout
{
	public static string FrameTitle = "";

	private UITextButton backButton;

	private FrameStringPlacementManager frameText;

	private UIIconAndLabel hacksilverLabel = null;

	private List<BaseSubLayout> subLayouts;

	public CannotAffordBoatSeatLayout(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		bool flag = false;
		bool flag2 = false;
		if (PremiumCurrencyManager.iaptype == IAPType.CannotAffordBoat)
		{
			BoatType nextboattype;
			CostInfo nextBoatCosts = BoatCosts.GetNextBoatCosts(mostRecentlySelectedBoatData, out nextboattype);
			flag = !LayoutUtil.HasEnoughGoldForBoat(player, nextBoatCosts.GetAsLootList());
			flag2 = !LayoutUtil.HasEnoughResourcesForBoat(player, nextBoatCosts.GetAsLootList());
		}
		else
		{
			CostInfo costForSeat = BoatCosts.GetCostForSeat(mostRecentlySelectedBoatData.ThisBoatType);
			flag = !LayoutUtil.HasEnoughGoldForBoat(player, costForSeat.GetAsLootList());
			flag2 = !LayoutUtil.HasEnoughResourcesForBoat(player, costForSeat.GetAsLootList());
		}
		flag2 = true;
		flag = false;
		if (flag && flag2)
		{
			frameBox = new UITiledFramebox(6, 5, SceneData.PixelScale);
		}
		else
		{
			frameBox = new UITiledFramebox(5, 3, SceneData.PixelScale);
		}
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = FrameTitle;
		int itemCount = EconomyData.GetCostForBoatSeat(BoatType.BasicStartingBoat).GetItemCount(LootType.Gold);
		subLayouts = new List<BaseSubLayout>();
		List<string> list = null;
		if (flag && flag2)
		{
			list = StringData.CANNOT_AFFORD_BOAT_SEATS_NO_GOLD_AND_RESOURCES.ToList();
			NeedMoreGoldSubLayoutShort needMoreGoldSubLayoutShort = new NeedMoreGoldSubLayoutShort(this);
			needMoreGoldSubLayoutShort.SetRequiredGold(itemCount);
			subLayouts.Add(needMoreGoldSubLayoutShort);
			if (GhostMerchantDesktopRules.IsAvailable(player))
			{
				NeedMoreResourcesSubLayoutShort item = new NeedMoreResourcesSubLayoutShort(this);
				subLayouts.Add(item);
			}
		}
		else if (flag)
		{
			list = StringData.CANNOT_AFFORD_BOAT_SEATS_NO_GOLD.ToList();
			NeedMoreGoldSubLayout needMoreGoldSubLayout = new NeedMoreGoldSubLayout(this);
			needMoreGoldSubLayout.SetRequiredGold(itemCount);
			subLayouts.Add(needMoreGoldSubLayout);
		}
		else
		{
			list = StringData.CANNOT_AFFORD_BOAT_SEATS_NO_RESOURCES.ToList();
			hacksilverLabel = new UIIconAndLabel(IconData.SPRITE.HACKSILVER_SMALL);
			if (GhostMerchantDesktopRules.IsAvailable(player))
			{
				NeedMoreResourcesSubLayout item2 = new NeedMoreResourcesSubLayout(this);
				subLayouts.Add(item2);
			}
		}
		frameText = new FrameStringPlacementManager(list, this, FrameStringPlacementManager.ALIGNMENT.CENTER);
		frameText.textColor = CommonData.FrameTextRedColor;
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.SINGLE_BACK_BUTTON);
		backButton = buttons[0] as UITextButton;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn())
		{
			return;
		}
		base.AddKeyboardFocusTargets(targets);
		if (subLayouts == null)
		{
			return;
		}
		for (int i = 0; i < subLayouts.Count; i++)
		{
			subLayouts[i].AddKeyboardFocusTargets(targets);
		}
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		if (hacksilverLabel != null)
		{
			hacksilverLabel.label = player.inventory.Gipc().ToString();
		}
		TouchInput touchinput = player.player.touchinput;
		if (lerpComplete)
		{
			if (backButton.IsClicked(touchinput, Vector2.Zero) || player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				return BUTTON_RESULT.BACK;
			}
			foreach (BaseSubLayout subLayout in subLayouts)
			{
				BUTTON_RESULT bUTTON_RESULT = subLayout.UpdateButtons(player);
				if (bUTTON_RESULT != BUTTON_RESULT.NONE)
				{
					return bUTTON_RESULT;
				}
			}
		}
		foreach (BaseSubLayout subLayout2 in subLayouts)
		{
			subLayout2.Update(player);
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
		frameText.DrawStrings(pointspritebatch);
		foreach (BaseSubLayout subLayout in subLayouts)
		{
			subLayout.Draw(pointspritebatch);
		}
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.SINGLE_BACK_BUTTON, buttons);
	}
}
