namespace InAppPurchasing.Purchasable;

public class IAPObject
{
	protected string sku;

	protected string price;

	protected string title;

	protected string purchaseInfo;

	public string SKU => sku;

	public string Title => title;

	public string Price => price;

	public string PurchaseInfo => purchaseInfo;

	public IAPObject(string _sku, string _price, string _title)
	{
		sku = _sku;
		price = _price;
		title = _title;
	}
}
