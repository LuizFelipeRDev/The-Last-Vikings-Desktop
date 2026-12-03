using System;
using System.Collections.Generic;
using SEngine;
using Spring.Comms;

namespace InAppPurchasing;

public class IAP
{
	public SpringCommManager SpringComms;

	private IAPHandlerBase iapHandler;

	public IAPDelegates.OnRetrieveProductsFromStore retrievedProductsCallback;

	public IAPDelegates.OnSuccessfulPurchase purchaseFinishedCallback;

	public IAPDelegates.OnPurchaseFinishedThroughConsumptionResult purchaseFinishedThroughConsumptionCallback;

	public IAPDelegates.OnSuccessfulConsumption consumedPurchaseCallback;

	public IAPDelegates.OnCancelledPurchase cancelPurchaseCallback;

	public static IAP Instance = new IAP();

	public bool IsGettingConsumables;

	public IAP()
	{
		SpringComms = SpringCommManager.Singleton;
	}

	public bool IAPCanBuy()
	{
		if (iapHandler == null)
		{
			Logger.Log("JAMES::", "IAP Handler Is Null");
			return false;
		}
		return iapHandler.IAPCanBuy();
	}

	public void InitaliseIAP(IAPHandlerBase _handler)
	{
		if (_handler == null)
		{
			throw new ArgumentException("IAP::InitaliseIAP: handler cannot be null!");
		}
		iapHandler = _handler;
	}

	public void GetAlreadyPurchasedConsumables()
	{
		if (iapHandler != null && !IsGettingConsumables)
		{
			IsGettingConsumables = true;
			iapHandler.GetAllPurchasedConsumables();
		}
	}

	public void GetAllProductsFromStore(List<string> iapIdentifiers, PurchaseType inType = PurchaseType.CONSUMABLE)
	{
		iapHandler.GetAllProductsFromStore(iapIdentifiers, inType);
	}

	public void ConsumeProduct(string purchaseToken)
	{
		iapHandler.ConsumePurchase(purchaseToken);
	}

	public void AttemptPurchase(string iapIdentifier, PurchaseType inType = PurchaseType.CONSUMABLE)
	{
		iapHandler.AttemptPurchase(iapIdentifier, inType);
	}

	public void CancelPurchase()
	{
	}
}
