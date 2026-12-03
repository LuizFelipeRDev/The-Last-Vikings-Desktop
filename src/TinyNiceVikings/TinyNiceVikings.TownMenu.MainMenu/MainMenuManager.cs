using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.MainMenu;

internal class MainMenuManager
{
	internal static TravellingMerchantRevealManager merchantreveal;

	private TravellingMerchantGuy travellingmerchantguy;

	internal static CampFireStatueManager campfirestatue;

	public MainMenuManager(Player player)
	{
		campfirestatue = new CampFireStatueManager(player);
		if (merchantreveal == null)
		{
			merchantreveal = new TravellingMerchantRevealManager();
		}
		menuStateManager.menustate = MenuState.CampFire;
		travellingmerchantguy = new TravellingMerchantGuy(player);
	}

	public void KillSpeech()
	{
	}

	public void UpdteMainMenuManager(float DeltaTime, Player player, HSData hsdata)
	{
		campfirestatue.UpdateCampFireStatueManager(player);
		merchantreveal.UpdateTravellingMerchantRevealManager(DeltaTime, player, travellingmerchantguy, hsdata);
		travellingmerchantguy.UpdateTravellingMerchantGuy(DeltaTime, player, merchantreveal);
	}

	public void DrawMainMenuManager(SpriteBatch pointspritebatch)
	{
		travellingmerchantguy.DrawTravellingMerchantGuy(pointspritebatch);
	}
}
