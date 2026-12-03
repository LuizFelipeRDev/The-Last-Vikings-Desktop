namespace IAPAndroid;

public class ReceiptData
{
	public string orderID;

	public string productID;

	public string packageName;

	public string purchaseToken;

	public ReceiptData(string _orderID, string _productID, string _packName, string _purToken)
	{
		orderID = _orderID;
		productID = _productID;
		packageName = _packName;
		purchaseToken = _purToken;
	}
}
