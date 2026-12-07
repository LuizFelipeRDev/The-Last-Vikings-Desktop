using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Iap;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Purchase;

internal class PurchaseData
{
	public enum PURCHASE_OPTIONS
	{
		HACKSILVER_PURCHASE,
		GOLD_PURCHASE
	}

	public static PurchaseObject[] HACKSIVER_PURCHASE_OPTIONS = new PurchaseObject[5]
	{
		new PurchaseObject(IconData.SPRITE.HACKSILVER, 495, 12500),
		new PurchaseObject(IconData.SPRITE.HACKSILVER_NUMEROUS, 1040, 25000),
		new PurchaseObject(IconData.SPRITE.HACKSILVER_NUMEROUS, 2215, 50000),
		new PurchaseObject(IconData.SPRITE.HACKSILVER_BIG_BAG, 5925, 125000),
		new PurchaseObject(IconData.SPRITE.HACKSILVER_BIG_BAG, 12750, 250000)
	};

	public static List<UIPanelIconAndLabelButton> GetPurchaseOptions(PURCHASE_OPTIONS type = PURCHASE_OPTIONS.HACKSILVER_PURCHASE)
	{
		List<UIPanelIconAndLabelButton> list = new List<UIPanelIconAndLabelButton>();
		switch (type)
		{
		case PURCHASE_OPTIONS.HACKSILVER_PURCHASE:
		{
			int hacksilverAmt = HACKSIVER_PURCHASE_OPTIONS[0].GetHacksilverAmt(out var NonSaleAmmount, out var BonusPercentForSale);
			list.Add(MakeButtonForHacksilverPurchase(IconData.SPRITE.HACKSILVER, hacksilverAmt, HACKSIVER_PURCHASE_OPTIONS[0].cost, VikingsPType.Pile_Of_HackSilver));
			hacksilverAmt = HACKSIVER_PURCHASE_OPTIONS[1].GetHacksilverAmt(out NonSaleAmmount, out BonusPercentForSale);
			list.Add(MakeButtonForHacksilverPurchase(IconData.SPRITE.HACKSILVER_NUMEROUS, hacksilverAmt, HACKSIVER_PURCHASE_OPTIONS[1].cost, VikingsPType.Sack_Of_Hack));
			hacksilverAmt = HACKSIVER_PURCHASE_OPTIONS[2].GetHacksilverAmt(out NonSaleAmmount, out BonusPercentForSale);
			list.Add(MakeButtonForHacksilverPurchase(IconData.SPRITE.HACKSILVER_NUMEROUS, hacksilverAmt, HACKSIVER_PURCHASE_OPTIONS[2].cost, VikingsPType.Stash_Of_Hacksilver));
			hacksilverAmt = HACKSIVER_PURCHASE_OPTIONS[3].GetHacksilverAmt(out NonSaleAmmount, out BonusPercentForSale);
			list.Add(MakeButtonForHacksilverPurchase(IconData.SPRITE.HACKSILVER_BIG_BAG, hacksilverAmt, HACKSIVER_PURCHASE_OPTIONS[3].cost, VikingsPType.Chest_Of_HackSilver));
			hacksilverAmt = HACKSIVER_PURCHASE_OPTIONS[4].GetHacksilverAmt(out NonSaleAmmount, out BonusPercentForSale);
			list.Add(MakeButtonForHacksilverPurchase(IconData.SPRITE.HACKSILVER_BIG_BAG, hacksilverAmt, HACKSIVER_PURCHASE_OPTIONS[4].cost, VikingsPType.GoldChest_ofHackSilver));
			break;
		}
		case PURCHASE_OPTIONS.GOLD_PURCHASE:
			list.Add(MakeButtonForGoldPurchase(IconData.SPRITE.ONE_GOLD, 3500, "1", VikingsPType.None));
			list.Add(MakeButtonForGoldPurchase(IconData.SPRITE.MORE_COINS, 20000, "10", VikingsPType.None));
			list.Add(MakeButtonForGoldPurchase(IconData.SPRITE.GOLD_SACK, 100000, "50", VikingsPType.None));
			break;
		}
		return list;
	}

	public static int GetGoldCost(VikingsPType vikingpurchasetype)
	{
		return vikingpurchasetype switch
		{
			VikingsPType.Pile_Of_HackSilver => HACKSIVER_PURCHASE_OPTIONS[0].goldCost,
			VikingsPType.Sack_Of_Hack => HACKSIVER_PURCHASE_OPTIONS[1].goldCost,
			VikingsPType.Stash_Of_Hacksilver => HACKSIVER_PURCHASE_OPTIONS[2].goldCost,
			VikingsPType.Chest_Of_HackSilver => HACKSIVER_PURCHASE_OPTIONS[3].goldCost,
			VikingsPType.GoldChest_ofHackSilver => HACKSIVER_PURCHASE_OPTIONS[4].goldCost,
			_ => int.MaxValue
		};
	}

	internal static UIPanelIconAndLabelButton MakeButtonForHacksilverPurchase(IconData.SPRITE iconType, int hacksilverCount, string cost, VikingsPType vikingiaptype)
	{
		UIPanelIconAndLabelButton uIPanelIconAndLabelButton = new UIPanelIconAndLabelButton(iconType, (int)vikingiaptype);
		uIPanelIconAndLabelButton.topLabel = Localization.GetText(430) + hacksilverCount;
		uIPanelIconAndLabelButton.topLabel2 = Localization.GetText(414);
		uIPanelIconAndLabelButton.bottomLabel = new SpecialString(cost + " [ICON]", "center", CommonData.FrameTextOrangeColor, IconData.SPRITE.ONE_GOLD);
		uIPanelIconAndLabelButton.cost = cost;
		uIPanelIconAndLabelButton.purchasedAmount = hacksilverCount.ToString();
		return uIPanelIconAndLabelButton;
	}

	private static UIPanelIconAndLabelButton MakeButtonForGoldPurchase(IconData.SPRITE iconType, int goldCount, string cost, VikingsPType vikingpurchasetype)
	{
		UIPanelIconAndLabelButton uIPanelIconAndLabelButton = new UIPanelIconAndLabelButton(iconType, (int)vikingpurchasetype);
		uIPanelIconAndLabelButton.topLabel = Localization.GetText(430) + goldCount;
		uIPanelIconAndLabelButton.topLabel2 = Localization.GetText(1209);
		uIPanelIconAndLabelButton.bottomLabel = new SpecialString(cost + " [ICON]", "center", CommonData.FrameTextOrangeColor, IconData.SPRITE.HACKSILVER_SMALL);
		uIPanelIconAndLabelButton.cost = cost;
		uIPanelIconAndLabelButton.purchasedAmount = goldCount.ToString();
		return uIPanelIconAndLabelButton;
	}
}
