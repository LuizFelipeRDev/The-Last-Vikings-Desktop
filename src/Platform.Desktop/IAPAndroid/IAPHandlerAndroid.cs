using System;
using System.Collections.Generic;
using InAppPurchasing;
using InAppPurchasing.Purchasable;
using SEngine;

namespace IAPAndroid;

/// <summary>
/// Desktop billing backend. The game still talks to the same API surface as the
/// Android build, but there is no store: purchases are reported as unavailable.
/// </summary>
public class IAPHandlerAndroid : IAPHandlerBase
{
	private AndroidIAPDelegates.OnRetrieveUnConsumedConsumables retrieveUnconsumedCallback;

	public IAPHandlerAndroid(object activity, List<string> iapIdentifiers)
	{
		allProducts = new Dictionary<string, IAPObject>();
		Logger.Log("IAP::", "Desktop IAP handler created (no store available)");
	}

	public void SetRetriveUnConsumed(AndroidIAPDelegates.OnRetrieveUnConsumedConsumables callback)
	{
		retrieveUnconsumedCallback = callback;
	}

	public override bool IAPCanBuy()
	{
		return false;
	}

	public override void AttemptPurchase(string iapIdentifier, PurchaseType purType)
	{
		Logger.Log("IAP::", "AttemptPurchase ignored on desktop: " + iapIdentifier);
		OnPurchaseFlowCancelled();
	}

	public override void ConsumePurchase(string purchaseToken)
	{
		OnSuccessfulConsumptionOfIAP(true);
	}

	public override void GetAllProductsFromStore(List<string> iapIdentifiers, PurchaseType purType)
	{
		OnRetrieveProductDetailsFromStore(new Dictionary<string, IAPObject>());
	}

	public override void GetAllPurchasedConsumables()
	{
		IAP.Instance.IsGettingConsumables = false;
		retrieveUnconsumedCallback?.Invoke(new List<ReceiptData>());
	}

	public override void CancelPurchase()
	{
		OnPurchaseFlowCancelled();
	}

	public ReceiptData HandlePurchaseSuccess(string orderID, string productID, string packageName)
	{
		return new ReceiptData(orderID, productID, packageName, "");
	}
}

public class IAPBillingService
{
	public static int GoogleBillingIntentReturnCode = 555;
}
