using TinyNiceVikings.Icons;

namespace TinyNiceVikings.PremiumCurrency.Purchase;

internal class PurchaseObject
{
	public IconData.SPRITE icon;

	private int hacksilverAmt;

	public int goldCost;

	public string cost;

	public PurchaseObject(IconData.SPRITE _icon, int _hacksilverAmt, int _goldCost)
	{
		icon = _icon;
		hacksilverAmt = _hacksilverAmt;
		goldCost = _goldCost;
		cost = _goldCost.ToString("N0");
	}

	public int GetHacksilverAmt(out int NonSaleAmmount, out int BonusPercentForSale)
	{
		NonSaleAmmount = hacksilverAmt;
		BonusPercentForSale = 0;
		if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
		{
			if (hacksilverAmt == 495)
			{
				BonusPercentForSale = 40;
				return 695;
			}
			if (hacksilverAmt == 1040)
			{
				BonusPercentForSale = 45;
				return 1495;
			}
			if (hacksilverAmt == 2215)
			{
				BonusPercentForSale = 50;
				return 3315;
			}
			if (hacksilverAmt == 5925)
			{
				BonusPercentForSale = 55;
				return 9185;
			}
			if (hacksilverAmt == 12750)
			{
				BonusPercentForSale = 60;
				return 20400;
			}
		}
		return hacksilverAmt;
	}
}
