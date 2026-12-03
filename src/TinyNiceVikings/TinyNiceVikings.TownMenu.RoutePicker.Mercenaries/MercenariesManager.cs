using TinyNiceVikings.PremiumCurrency;

namespace TinyNiceVikings.TownMenu.RoutePicker.Mercenaries;

internal class MercenariesManager
{
	private bool waitingforactivationmanager;

	private bool FrameSkip_becauseActivationDoesntOccurUntilNextLoop;

	public MercenariesManager()
	{
		waitingforactivationmanager = true;
		FrameSkip_becauseActivationDoesntOccurUntilNextLoop = true;
	}

	public bool UpdateMercenariesManager(out bool PlayerConfirmedPurchase)
	{
		bool result = false;
		PlayerConfirmedPurchase = false;
		if (FlagSettings.UseNewGacha)
		{
			PlayerConfirmedPurchase = true;
		}
		if (FrameSkip_becauseActivationDoesntOccurUntilNextLoop)
		{
			FrameSkip_becauseActivationDoesntOccurUntilNextLoop = false;
		}
		else if (waitingforactivationmanager && !PremiumCurrencyManager.PremiumOverlayactive)
		{
			result = true;
			if (PremiumCurrencyResult.PlayerPurchasedMercenaries)
			{
				PlayerConfirmedPurchase = true;
				PremiumCurrencyResult.PlayerPurchasedMercenaries = false;
			}
		}
		return result;
	}

	public void DrawMercenariesManager()
	{
	}
}
