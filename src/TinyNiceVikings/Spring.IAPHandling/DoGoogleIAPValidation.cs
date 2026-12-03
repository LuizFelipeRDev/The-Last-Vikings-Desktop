using System;
using SEngine;
using Spring.Comms;
using Spring.Comms.Response;

namespace Spring.IAPHandling;

internal class DoGoogleIAPValidation
{
	public delegate void PurchaseFinish(IAP_GoogleCheckResponse resp, string inSKU, string inPurchaseToken, string inRecieptID, bool inNoInternet = false);

	private PurchaseFinish delegateCallback;

	private IAP_GoogleCheck requestCall;

	public int SuccesiveRetry = 2;

	public static string GooglePlayPackageID = "com.springloaded.thelastvikings";

	public static string GooglePlayApplicationID = "com.springloaded.mobile.thelastvikings";

	private static Random rnd = new Random();

	public DoGoogleIAPValidation(PurchaseFinish inDelegateCall)
	{
		delegateCallback = inDelegateCall;
	}

	public void DoRequest(string inPackageName, string inPurchaseToken, string inSKU, string inRecieptID)
	{
		requestCall = new IAP_GoogleCheck
		{
			PToken = inPackageName
		};
		requestCall.PToken = inPurchaseToken;
		requestCall.PID = inSKU;
		requestCall.PName = inPackageName;
		requestCall.UID = inRecieptID;
		if (!SpringCommManager.Singleton.DoGoogleIAPValidation(requestCall, CallToDelegate))
		{
			Logger.Log("SAM::", "FAIL IAP NO CONNECTION");
			if (LocalCheckInstead())
			{
				Logger.Log("SAM::", "LOCAL SUCCED");
				delegateCallback(new IAP_GoogleCheckResponse
				{
					SUCCED = true
				}, requestCall.PID, requestCall.PToken, requestCall.UID);
			}
			else
			{
				Logger.Log("SAM::", "FAIL IAP");
				delegateCallback(null, requestCall.PID, requestCall.PToken, requestCall.UID, inNoInternet: true);
			}
		}
		else
		{
			Logger.Log("SAM::", "DO REQUEST");
		}
	}

	private void RetryRequest()
	{
		if (!SpringCommManager.Singleton.DoGoogleIAPValidation(requestCall, CallToDelegate))
		{
			Logger.Log("SAM::", "FAIL IAP NO CONNECTION");
			if (LocalCheckInstead())
			{
				Logger.Log("SAM::", "LOCAL SUCCED");
				delegateCallback(new IAP_GoogleCheckResponse
				{
					SUCCED = true
				}, requestCall.PID, requestCall.PToken, requestCall.UID);
			}
			else
			{
				Logger.Log("SAM::", "FAIL IAP");
				delegateCallback(null, requestCall.PID, requestCall.PToken, requestCall.UID, inNoInternet: true);
			}
		}
		else
		{
			Logger.Log("SAM::", "RETRY REQUEST");
		}
	}

	private bool LocalCheckInstead()
	{
		if (!requestCall.PName.Contains(GooglePlayPackageID))
		{
			return false;
		}
		if (!requestCall.PID.Contains(GooglePlayApplicationID))
		{
			return false;
		}
		return true;
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is IAP_GoogleCheckResponse resp))
		{
			SuccesiveRetry--;
			if (SuccesiveRetry <= 0)
			{
				if (LocalCheckInstead())
				{
					Logger.Log("SAM::", "LOCAL SUCCED");
					delegateCallback(new IAP_GoogleCheckResponse
					{
						SUCCED = true
					}, requestCall.PID, requestCall.PToken, requestCall.UID);
				}
				else
				{
					Logger.Log("SAM::", "FAIL IAP");
					delegateCallback(null, requestCall.PID, requestCall.PToken, requestCall.UID);
				}
			}
			else
			{
				RetryRequest();
			}
		}
		else
		{
			Logger.Log("SAM::", "SUCCED IAP");
			delegateCallback(resp, requestCall.PID, requestCall.PToken, requestCall.UID);
		}
	}
}
