using System.Collections.Generic;

namespace IAPAndroid;

public static class AndroidIAPDelegates
{
	public delegate void OnRetrieveUnConsumedConsumables(List<ReceiptData> receipts);
}
