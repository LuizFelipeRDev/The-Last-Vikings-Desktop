namespace TinyNiceVikings.TownMenu.RoutePicker.Mercenaries;

internal class WaitForActivationManager
{
	private bool playermadepurchase;

	public bool UpdateActivationManager()
	{
		return false;
	}

	public void PlayerCompletedPremiumOverLayView(bool PlayerMadePurchase, int PurchaseID)
	{
		playermadepurchase = true;
	}
}
