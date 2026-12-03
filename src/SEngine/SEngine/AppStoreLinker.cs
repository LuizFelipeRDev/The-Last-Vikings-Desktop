using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace SEngine;

public class AppStoreLinker
{
	public static void OpenAppStore(ExternalLinks link, bool IsRatingPopup = false)
	{
		switch (link)
		{
		case ExternalLinks.SpringloadedWebsite:
			LaunchBrowser("http://www.springloadedsoftware.com");
			break;
		case ExternalLinks.SpringloadedFacebook:
		case ExternalLinks.SpringloadedFacebookInNativeApp:
			LaunchBrowser("https://www.facebook.com/pages/Tiny-Dice-Dungeon/584499001560255");
			break;
		case ExternalLinks.HiraganaPixelParty:
			LaunchBrowser("http://hiraganapixelparty.com/");
			break;
		case ExternalLinks.TinyDiceDungeon:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.kongregate.mobile.tinydicedungeon.google");
			break;
		case ExternalLinks.TheLastVikings:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.springloaded.thelastvikings");
			break;
		case ExternalLinks.CampaignClicker:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.springloaded.campaignclicker");
			break;
		case ExternalLinks.DesertIslandFishing:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.springloaded.desertislandfishing");
			break;
		case ExternalLinks.PrisonPlanet:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.springloaded.prisonplanet");
			break;
		case ExternalLinks.TinyDecksAndDungeons:
			LaunchBrowser("https://play.google.com/store/apps/details?id=com.springloaded.dnd");
			break;
		case ExternalLinks.MoreGames:
			LaunchBrowser("https://play.google.com/store/apps/developer?id=Springloaded+Ltd.");
			break;
		default:
			_ = 10;
			break;
		case ExternalLinks.Nuclien:
		case ExternalLinks.SpaceLift:
		case ExternalLinks.AtomicTestPilot:
		case ExternalLinks.NuclienRush:
			break;
		}
	}

	public static void LaunchBrowser(string URL)
	{
		if (string.IsNullOrEmpty(URL))
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(URL) { UseShellExecute = true });
		}
		catch (Exception ex)
		{
			Logger.Print("LaunchBrowser failed: " + ex.Message);
		}
	}
}
