using Spring.Comms;
using SpringAdvert;

namespace TinyNiceVikings.Adverrtising;

internal class InternalLinksController
{
	private float WaitingForFillTimer;

	public bool CanPlayInternalAdvert;

	private bool IsForStamina;

	public bool PlayerWatchedAdvert;

	public InternalLinksController(bool _IsForStamina)
	{
		IsForStamina = _IsForStamina;
		WaitingForFillTimer = 0f;
		CanPlayInternalAdvert = false;
		PlayerWatchedAdvert = false;
	}

	public void PlayAdvert()
	{
		WaitingForFillTimer = -3f;
		CanPlayInternalAdvert = false;
		PlayerWatchedAdvert = true;
	}

	public void UpdateInternalLinksController(float DeltaTime, ref bool VideoComplete, Player player)
	{
		if (!IsForStamina || player.stam.GetCurrentStamina(QuickGet: true) >= 10 || !SpringCommManager.Singleton.IsSessionConnected)
		{
			return;
		}
		if (AdvertManager.ThereAreVideoAdsToShow())
		{
			WaitingForFillTimer = 0f;
			CanPlayInternalAdvert = false;
		}
		else
		{
			WaitingForFillTimer += DeltaTime;
			if (WaitingForFillTimer > 3f)
			{
				CanPlayInternalAdvert = true;
			}
		}
		if (PlayerWatchedAdvert)
		{
			VideoComplete = true;
			PlayerWatchedAdvert = false;
		}
	}
}
