using System;
using System.Collections.Generic;
using InAppPurchasing.Purchasable;

namespace Spring.IAPHandling;

public static class IAPIdentifiers
{
	public static List<string> IAPSKUList = new List<string> { "com.springloaded.mobile.thelastvikings.google.t05_hard", "com.springloaded.mobile.thelastvikings.google.t10_hard", "com.springloaded.mobile.thelastvikings.google.t20_hard", "com.springloaded.mobile.thelastvikings.google.t50_hard", "com.springloaded.mobile.thelastvikings.google.t60_hard", "com.springloaded.mobile.thelastvikings.google.ftb.t10_hard", "com.springloaded.mobile.thelastvikings.google.ftb.t09_hard" };

	public static Dictionary<string, IAPObject> IAPProducts;

	public static bool receivedPricesFromStore = false;

	public static string GetPriceForThisIAP(string IAP)
	{
		if (IAPProducts != null && IAPProducts.ContainsKey(IAP))
		{
			return IAPProducts[IAP].Price;
		}
		Console.WriteLine("THERE IS NO IAP BY THAT NAME IN THE LIST!!!");
		return "ERROR";
	}

	public static void GetIAPDetails()
	{
	}

	public static void OnReceiveIAPDetailsFromStore(Dictionary<string, IAPObject> _products)
	{
		IAPProducts = new Dictionary<string, IAPObject>();
		IAPProducts = _products;
	}
}
