using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IAPAndroid;
using InAppPurchasing;
using InAppPurchasing.Purchasable;
using SEngine;
using Spring.Comms.Response;
using TinyNiceVikings.Iap;
using TinyNiceVikings.PremiumCurrency.Purchase;

namespace Spring.IAPHandling;

public class IAPHandling
{
	private IAPHandlerAndroid iapHandler;

	public static readonly int googleResolutionResultConst = 555;

	private bool TryingToGetItem = false;

	private bool WaitingForResponse = false;

	private bool GotItem = false;

	public void SetUpIAP(object inActivity)
	{
		IAPManager.IAPNames[VikingsPType.Pile_Of_HackSilver] = IAPIdentifiers.IAPSKUList[0];
		IAPManager.IAPNames[VikingsPType.Sack_Of_Hack] = IAPIdentifiers.IAPSKUList[1];
		IAPManager.IAPNames[VikingsPType.Stash_Of_Hacksilver] = IAPIdentifiers.IAPSKUList[2];
		IAPManager.IAPNames[VikingsPType.Chest_Of_HackSilver] = IAPIdentifiers.IAPSKUList[3];
		IAPManager.IAPNames[VikingsPType.GoldChest_ofHackSilver] = IAPIdentifiers.IAPSKUList[4];
		IAPManager.IAPNames[VikingsPType.FirstTimeBuyerPack_t05] = IAPIdentifiers.IAPSKUList[5];
		IAPManager.IAPNames[VikingsPType.SecondTimeBuyerPack_t09] = IAPIdentifiers.IAPSKUList[6];
		iapHandler = new IAPHandlerAndroid(inActivity, IAPIdentifiers.IAPSKUList);
		IAP.Instance.InitaliseIAP(iapHandler);
		iapHandler.SetRetriveUnConsumed(UnconsumedConsumablesReturned);
	}

	public void UnconsumedConsumablesReturned(List<ReceiptData> receipts)
	{
		Logger.Log("SAM::", "Unconsumed purchases retured!");
		if (receipts.Count > 0)
		{
			Logger.Log("SAM::", "Unconsumed purchases obtained!");
			using List<ReceiptData>.Enumerator enumerator = receipts.GetEnumerator();
			if (enumerator.MoveNext())
			{
				ReceiptData current = enumerator.Current;
				DoGoogleIAPValidation doGoogleIAPValidation = new DoGoogleIAPValidation(PurchaseFinishFromConsumption);
				doGoogleIAPValidation.DoRequest(current.packageName, current.purchaseToken, current.productID, current.orderID);
			}
			return;
		}
		IAP.Instance.IsGettingConsumables = false;
	}

	public void TryGetItems()
	{
		if (TryingToGetItem)
		{
			return;
		}
		TryingToGetItem = true;
		Task task = new Task(delegate
		{
			Thread.Sleep(10000);
			while (true)
			{
				Thread.Sleep(3000);
				if (GotItem)
				{
					break;
				}
				if (!WaitingForResponse)
				{
					bool flag = IAP.Instance.IAPCanBuy();
					TryingToGetItem = false;
					if (flag)
					{
						WaitingForResponse = true;
						Logger.Log("SAM::", "REQUEST_IAP DATA FROM STORE");
					}
				}
			}
		});
		task.Start();
	}

	public void OnReceiveIAPDetailsFromStore(Dictionary<string, IAPObject> _products)
	{
		Logger.Log("SAM::", "GOT_IAP DATA");
		Logger.Log("SAM::", _products.Count + "Products");
		GotItem = true;
		for (int i = 0; i < PurchaseData.HACKSIVER_PURCHASE_OPTIONS.Length; i++)
		{
			PurchaseObject purchaseObject = PurchaseData.HACKSIVER_PURCHASE_OPTIONS[i];
			string key = IAPIdentifiers.IAPSKUList[i];
			if (_products.ContainsKey(key))
			{
				IAPObject iAPObject = _products[key];
				purchaseObject.cost = iAPObject.Price;
			}
			else
			{
				purchaseObject.cost = "??";
			}
		}
	}

	public void CheckForConsumables()
	{
		iapHandler.GetAllPurchasedConsumables();
	}

	private void PurchaseFinishFromConsumption(IAP_GoogleCheckResponse dataResponse, string inSKU, string inPurchaseToken, string inRecieptID, bool inNoInternet)
	{
		if (dataResponse == null)
		{
			Logger.Log("SAM::", "FAIL CONSUMPTION IAP");
			if (inNoInternet)
			{
			}
			IAP.Instance.IsGettingConsumables = false;
		}
		else if (dataResponse.SUCCED)
		{
			Logger.Log("SAM::", "SUCCED CONSUMPTION IAP");
			iapHandler.OnFinishPurchaseFromConsumption(ServerPurchaseResult.SUCCED, inSKU, inPurchaseToken, inRecieptID);
			IAP.Instance.ConsumeProduct(inPurchaseToken);
		}
		else
		{
			Logger.Log("SAM::", "FAILED CONSUMPTION IAP");
			iapHandler.OnFinishPurchaseFromConsumption(ServerPurchaseResult.FAILED, inSKU, inPurchaseToken, inRecieptID);
			IAP.Instance.IsGettingConsumables = false;
		}
	}

	private void PurchaseFinish(IAP_GoogleCheckResponse dataResponse, string inSKU, string inPurchaseToken, string inRecieptID, bool inNoInternet)
	{
		if (dataResponse == null)
		{
			Logger.Log("SAM::", "FAIL NORMAL IAP");
			if (inNoInternet)
			{
				iapHandler.OnFinishPurchaseFlow(ServerPurchaseResult.NO_CONNECTION, inSKU, inPurchaseToken, inRecieptID);
			}
			else
			{
				iapHandler.OnFinishPurchaseFlow(ServerPurchaseResult.FAILED, inSKU, inPurchaseToken, inRecieptID);
			}
			return;
		}
		Logger.Log("SAM::", "SUCCED NORMAL IAP");
		if (dataResponse.SUCCED)
		{
			iapHandler.OnFinishPurchaseFlow(ServerPurchaseResult.SUCCED, inSKU, inPurchaseToken, inRecieptID);
			iapHandler.ConsumePurchase(inPurchaseToken);
		}
		else
		{
			iapHandler.OnFinishPurchaseFlow(ServerPurchaseResult.FAILED, inSKU, inPurchaseToken, inRecieptID);
		}
	}
}
