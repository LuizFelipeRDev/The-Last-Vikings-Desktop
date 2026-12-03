using System.Collections.Generic;

namespace InAppPurchasing;

public static class IAPDelegates
{
	public delegate void OnSuccessfulConsumption(bool wasConsumptionSuccessful);

	public delegate void OnRetrieveProductsFromStore(Dictionary<string, Purchasable.IAPObject> _allProducts);

	public delegate void OnSuccessfulPurchase(ServerPurchaseResult inPurchaseResult, string inSKU, string inPurchaseToken, string inRecieptID);

	public delegate bool OnPurchaseFinishedThroughConsumptionResult(ServerPurchaseResult inPurchaseResult, string inSKU, string inPurchaseToken, string inRecieptID);

	public delegate void OnCancelledPurchase();
}
