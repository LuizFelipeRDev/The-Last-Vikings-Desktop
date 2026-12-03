using Microsoft.Xna.Framework.Graphics;
using SpringAdvert;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

internal class VideoCheatManager
{
	private squirrelGuy Ratatoskr;

	private bool LinksAreACtive;

	private VideoPortalManager videoportalmanager;

	private SkipToTownButton skiptotownbuttin;

	private bool Exiting;

	public bool ShowingVideoButton;

	private bool DidRevive;

	public VideoCheatManager(Player player)
	{
		Ratatoskr = new squirrelGuy();
		videoportalmanager = new VideoPortalManager();
		skiptotownbuttin = new SkipToTownButton(player);
		LinksAreACtive = false;
		Exiting = false;
		ShowingVideoButton = AdvertManager.ThereAreVideoAdsToShow();
		DidRevive = false;
	}

	public bool VideoIsComplete(Player player)
	{
		bool result = false;
		Ratatoskr.VideoIsComplete();
		skiptotownbuttin = new SkipToTownButton(player);
		if (AdvertManager.GetAdvertResult() != AdvertResult.CompletedSuccessfully)
		{
			if (AdvertManager.GetAdvertResult() == AdvertResult.Cancelled)
			{
				videoportalmanager = new VideoPortalManager();
			}
			else
			{
				DidRevive = true;
				ShowingVideoButton = false;
			}
		}
		else
		{
			ShowingVideoButton = false;
			result = true;
		}
		return result;
	}

	public bool UpdateVideoCheatManager(float DeltaTime, Player player)
	{
		bool result = false;
		Ratatoskr.UpdatesquirrelGuy(DeltaTime, out LinksAreACtive, player);
		if ((LinksAreACtive && !Exiting) || (DidRevive && !Exiting))
		{
			if (ShowingVideoButton && videoportalmanager.UpdateVideoPortalManager(DeltaTime, player))
			{
				VallhallaGameOverManager.TryToPlayVideo_HorribleUpwardsFunctionCall();
			}
			if (skiptotownbuttin.UpdateSkipToTownButton(DeltaTime, player))
			{
				Exiting = true;
				result = true;
			}
		}
		return result;
	}

	public void DrawVideoCheatManager(SpriteBatch pointspritebatch)
	{
		if (LinksAreACtive)
		{
			if (ShowingVideoButton)
			{
				videoportalmanager.DrawVideoPortalManager(pointspritebatch);
			}
			skiptotownbuttin.DrawSkipToTownButton(pointspritebatch);
		}
		Ratatoskr.DrawsquirrelGuy(pointspritebatch);
	}
}
