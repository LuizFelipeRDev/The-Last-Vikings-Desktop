using System.Collections.Generic;
using InAppPurchasing.Purchasable;
using SEngine;

namespace InAppPurchasing;

public abstract class IAPHandlerBase
{
	public Dictionary<string, IAPObject> allProducts;

	public abstract void AttemptPurchase(string iapIdentifier, PurchaseType purType);

	public abstract void ConsumePurchase(string purchaseToken);

	public abstract void GetAllProductsFromStore(List<string> iapIdentifiers, PurchaseType purType);

	public abstract void GetAllPurchasedConsumables();

	public abstract void CancelPurchase();

	public IAPObject GetIAPObject(string iapIdentifier)
	{
		return allProducts[iapIdentifier];
	}

	public virtual bool IAPCanBuy()
	{
		return false;
	}

	public virtual void OnRetrieveProductDetailsFromStore(Dictionary<string, IAPObject> objectsReturned)
	{
		allProducts = objectsReturned;
		Logger.Log("SAM::", "Callback time");
		IAPDelegates.OnRetrieveProductsFromStore retrievedProductsCallback = IAP.Instance.retrievedProductsCallback;
		if (retrievedProductsCallback != null)
		{
			Logger.Log("SAM::", "There Is A Callback");
			retrievedProductsCallback(allProducts);
		}
	}

	public virtual void OnFinishPurchaseFromConsumption(ServerPurchaseResult wasPurchaseSuccessful, string inSKU, string inPurchaseToken, string inRecieptID)
	{
		if (wasPurchaseSuccessful == ServerPurchaseResult.SUCCED)
		{
			Logger.Log("SAM::", "Purchase completed successfully");
		}
		else
		{
			Logger.Log("SAM::", "Purchase did not complete");
		}
		IAP.Instance.purchaseFinishedThroughConsumptionCallback?.Invoke(wasPurchaseSuccessful, inSKU, inPurchaseToken, inRecieptID);
	}

	public virtual void OnFinishPurchaseFlow(ServerPurchaseResult wasPurchaseSuccessful, string inSKU, string inPurchaseToken, string inRecieptID)
	{
		if (wasPurchaseSuccessful == ServerPurchaseResult.SUCCED)
		{
			Logger.Log("SAM::", "Purchase completed successfully");
		}
		else
		{
			Logger.Log("SAM::", "Purchase did not complete");
		}
		IAP.Instance.purchaseFinishedCallback?.Invoke(wasPurchaseSuccessful, inSKU, inPurchaseToken, inRecieptID);
	}

	public virtual void OnPurchaseFlowCancelled()
	{
		IAP.Instance.cancelPurchaseCallback?.Invoke();
	}

	public virtual void OnSuccessfulConsumptionOfIAP(bool wasConsumptionSuccessful)
	{
		if (wasConsumptionSuccessful)
		{
			Logger.Log("SAM::", "Purchase consumed successfully");
		}
		else
		{
			Logger.Log("SAM::", "Purchase not consumed");
		}
		IAP.Instance.consumedPurchaseCallback?.Invoke(wasConsumptionSuccessful);
	}
}
