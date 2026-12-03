using System.Collections.Generic;
using System.Linq;
using InAppPurchasing;
using InAppPurchasing.Purchasable;
using SEngine;

namespace TinyNiceVikings.Iap;

internal class IAP_RealMoneyCostHolder
{
	public string[] Costs;

	public bool CostsAreFromServer;

	private bool WaitingForCosts;

	public List<string> SkuNames = null;

	public IAP_RealMoneyCostHolder()
	{
		Logger.Log("SAM::", "Initialized");
		WaitingForCosts = false;
		IAP.Instance.retrievedProductsCallback = OnReceiveIAPDetailsFromStore;
		Costs = new string[7];
		Costs[0] = "...";
		Costs[1] = "...";
		Costs[2] = "...";
		Costs[3] = "...";
		Costs[4] = "...";
		Costs[5] = "...";
		Costs[6] = "...";
		CostsAreFromServer = false;
		SetUpCosts();
	}

	public void OnReceiveIAPDetailsFromStore(Dictionary<string, IAPObject> _products)
	{
		Logger.Log("SAM::", "GOT_IAP DATA");
		Logger.Log("SAM::", _products.Count + "Products");
		foreach (string key in _products.Keys)
		{
			IAPObject iAPObject = _products[key];
			if (key == IAPManager.IAPNames[VikingsPType.Pile_Of_HackSilver])
			{
				Costs[0] = iAPObject.Price;
				Logger.Log("SAM::", "PileHackSilver" + iAPObject.Price);
				CallBackCoctsHaveBeenGot();
			}
			else if (key == IAPManager.IAPNames[VikingsPType.Sack_Of_Hack])
			{
				Costs[1] = iAPObject.Price;
				Logger.Log("SAM::", "SackHackSilver" + iAPObject.Price);
			}
			else if (key == IAPManager.IAPNames[VikingsPType.Stash_Of_Hacksilver])
			{
				Costs[2] = iAPObject.Price;
				Logger.Log("SAM::", "StashHackSilver" + iAPObject.Price);
			}
			else if (key == IAPManager.IAPNames[VikingsPType.Chest_Of_HackSilver])
			{
				Costs[3] = iAPObject.Price;
				Logger.Log("SAM::", "ChestHackSilver" + iAPObject.Price);
			}
			else if (key == IAPManager.IAPNames[VikingsPType.GoldChest_ofHackSilver])
			{
				Costs[4] = iAPObject.Price;
				Logger.Log("SAM::", "GoldChestHackSilver" + iAPObject.Price);
			}
			else if (key == IAPManager.IAPNames[VikingsPType.FirstTimeBuyerPack_t05])
			{
				Costs[5] = iAPObject.Price;
				Logger.Log("SAM::", "FirstTime" + iAPObject.Price);
			}
			else if (key == IAPManager.IAPNames[VikingsPType.SecondTimeBuyerPack_t09])
			{
				Costs[6] = iAPObject.Price;
				Logger.Log("SAM::", "FirstTime" + iAPObject.Price);
			}
			else
			{
				CallBackCoctsHaveBeenGot(WasSuccess: false);
			}
		}
	}

	public void SetUpCosts()
	{
		if (SkuNames == null)
		{
			if (IAPManager.IAPNames.Values.Count <= 0)
			{
				return;
			}
			SkuNames = IAPManager.IAPNames.Values.ToList();
			Logger.Log("SAM::", "Count Of IAPNames" + IAPManager.IAPNames.Values.Count);
		}
		if (!WaitingForCosts)
		{
			bool flag = IAP.Instance.IAPCanBuy();
			Logger.Log("SAM::", "Try get Request");
			if (flag)
			{
				Logger.Log("SAM::", "REQUEST IAP DATA DATA");
				IAP.Instance.GetAllProductsFromStore(SkuNames);
				WaitingForCosts = true;
			}
		}
	}

	public void CallBackCoctsHaveBeenGot(bool WasSuccess = true)
	{
		WaitingForCosts = false;
		if (WasSuccess)
		{
			CostsAreFromServer = true;
		}
	}

	public void CheckCosts()
	{
		if (!CostsAreFromServer)
		{
			SetUpCosts();
		}
	}
}
