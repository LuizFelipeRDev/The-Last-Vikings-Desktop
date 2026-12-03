using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Pier.BoatInfoBox;
using TinyNiceVikings.TownMenu.Pier.RateOurGame;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

namespace TinyNiceVikings.TownMenu.Pier;

internal class PierUIManager
{
	private bool UsingInfoTab;

	private BoatInfoBoxManager boatinfobox;

	private RateOurGameManager rateourgamemanager;

	public PierUIManager(Player player)
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		screenOriginForThisScreenType += new Vector2(-100f, 0f);
		screenOriginForThisScreenType.Y = -250f;
		screenOriginForThisScreenType.X -= 400f;
		screenOriginForThisScreenType.Y += 100f;
		UsingInfoTab = false;
		if (BoatInfoData.DoesBoatHaveInfoTab(player))
		{
			boatinfobox = new BoatInfoBoxManager();
			UsingInfoTab = true;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			rateourgamemanager = new RateOurGameManager();
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.RateGame;
		}
	}

	public bool UpdatePierUIManager(float DeltaTime, Player player, bool IsPlayingExitAnimation, HeroManager heromanger, PierGuy pierguy)
	{
		bool result = false;
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			rateourgamemanager.UpdateRateOurGameManager(DeltaTime, player, pierguy);
		}
		if (heromanger.LastButtonPressed == ButtonType.Yes)
		{
			result = true;
		}
		if (!IsPlayingExitAnimation && UsingInfoTab)
		{
			boatinfobox.UpdateBoatInfoBoxManager(DeltaTime, player);
		}
		return result;
	}

	public void DrawPierUIManager(SpriteBatch pointspritebatch, bool RaidAnimationPlaying)
	{
		if (!RaidAnimationPlaying)
		{
		}
		if (UsingInfoTab)
		{
			boatinfobox.DrawBoatInfoBoxManager(pointspritebatch);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			rateourgamemanager.DrawRateOurGameManager(pointspritebatch);
		}
	}
}
