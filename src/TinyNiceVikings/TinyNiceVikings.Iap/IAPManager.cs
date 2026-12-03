using System.Collections.Generic;
using InAppPurchasing;
using SEngine;

namespace TinyNiceVikings.Iap;

internal class IAPManager
{
	internal static int Ix;

	public static Dictionary<VikingsPType, string> IAPNames = new Dictionary<VikingsPType, string>();

	internal static bool AlreadyTryingToPurchase = false;

	public float WaitingTime = 0f;

	public IAPManager()
	{
		IAP.Instance.purchaseFinishedCallback = OnPurchaseResult;
		IAP.Instance.purchaseFinishedThroughConsumptionCallback = OnPurchaseValidateResult;
		IAP.Instance.cancelPurchaseCallback = OnPurchaseCancelled;
	}

	public bool GetCanPurchase()
	{
		return true;
	}

	public bool GetBillingWorks()
	{
		return IAP.Instance.IAPCanBuy();
	}

	public void CancelPurchase()
	{
		AlreadyTryingToPurchase = false;
	}

	public void VallidatePurchaseWithSpringServer(string reciept, VikingsPType purchasetype)
	{
	}

	public bool StartPurchase(VikingsPType purchasetype, bool DisplayScreen = true)
	{
		bool result = false;
		Logger.Log("SAM::", "Bill" + GetBillingWorks());
		Logger.Log("SAM::", "SERVER::" + GetCanPurchase());
		if (!GetBillingWorks() || !GetCanPurchase())
		{
			return result;
		}
		if (!AlreadyTryingToPurchase)
		{
			Ix = 0 - purchasetype;
			AlreadyTryingToPurchase = true;
			if (DisplayScreen)
			{
				Game1.purchaseoverlay.StartPurchase();
			}
			IAP.Instance.AttemptPurchase(IAPNames[purchasetype]);
			result = true;
		}
		return result;
	}

	public void OnPurchaseCancelled()
	{
		Player.Bx = false;
		AlreadyTryingToPurchase = false;
		Game1.purchaseoverlay.EndPPurchase(WasSuccess: false);
	}

	public void TryToGetUncosumedIAP_AndroidOnly()
	{
		if (!AlreadyTryingToPurchase)
		{
			WaitingTime = 0f;
			if (GetCanPurchase())
			{
				IAP.Instance.GetAlreadyPurchasedConsumables();
			}
		}
	}

	public void OnSuccessfulConsumption(bool wasConsumptionSuccessful)
	{
		IAP.Instance.IsGettingConsumables = false;
		IAP.Instance.consumedPurchaseCallback = null;
	}

	public bool OnPurchaseValidateResult(ServerPurchaseResult inServerPurchaseResult, string inSKU, string inPurchaseToken, string inRecieptID)
	{
		IAP.Instance.consumedPurchaseCallback = OnSuccessfulConsumption;
		Logger.Log("SAM::", "Game Consumer Purchase Result Recieved");
		Logger.Log("SAM::", inSKU);
		Logger.Log("SAM::", inPurchaseToken);
		Logger.Log("SAM::", inRecieptID);
		VikingsPType vikingsPType = VikingsPType.None;
		foreach (VikingsPType key in IAPNames.Keys)
		{
			if (IAPNames[key].IndexOf(inSKU) >= 0)
			{
				vikingsPType = key;
				break;
			}
		}
		if (vikingsPType == VikingsPType.None)
		{
			return false;
		}
		if (inServerPurchaseResult == ServerPurchaseResult.SUCCED)
		{
			Logger.Log("SAM::", inSKU);
			Ix = 0 - vikingsPType;
			Logger.Log("SAM::", "Gonna Do the purchase");
			Game1.purchaseoverlay.StartPurchase();
			Player.Bx = true;
			Game1.purchaseoverlay.EndPPurchase(WasSuccess: true);
		}
		return true;
	}

	public void OnPurchaseResult(ServerPurchaseResult inServerPurchaseResult, string inSKU, string inPurchaseToken, string inRecieptID)
	{
		AlreadyTryingToPurchase = false;
		Logger.Log("SAM::", "PURCHASE RETURNED");
		Logger.Log("SAM::", inSKU);
		Logger.Log("SAM::", inPurchaseToken);
		Logger.Log("SAM::", inRecieptID);
		if (inServerPurchaseResult == ServerPurchaseResult.SUCCED)
		{
			Player.Bx = true;
			Game1.purchaseoverlay.EndPPurchase(WasSuccess: true);
		}
		else
		{
			Logger.Log("SAM::", inSKU);
			Player.Bx = false;
			Game1.purchaseoverlay.EndPPurchase(WasSuccess: false);
		}
	}
}
