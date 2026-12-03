using AnalyticsWrapper;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

internal class GetScreenStateAsString
{
	internal static string GetScreenStateToString(GameState gamestate)
	{
		if (gamestate == GameState.SplashSetUp || gamestate == GameState.SplashScreen)
		{
			return "SplashSceen";
		}
		if (gamestate == GameState.MenuSetUp || gamestate == GameState.Menu)
		{
			return "Menu";
		}
		if (gamestate == GameState.GameSetUp || gamestate == GameState.Game)
		{
			return "Game";
		}
		if (gamestate == GameState.BattleSetUp || gamestate == GameState.Battle)
		{
			return "Battle";
		}
		if (gamestate == GameState.HallOfLoot || gamestate == GameState.HallOfLootSetUp)
		{
			return "HallOfLoot";
		}
		if (gamestate == GameState.PVPRaidSetUp || gamestate == GameState.PVPRaid)
		{
			return "PVPRaid";
		}
		if (gamestate == GameState.RaceMode || gamestate == GameState.RaceModeSetUp)
		{
			return "RaceMode";
		}
		if (gamestate == GameState.Advertising || gamestate == GameState.AdvertisingSetUp)
		{
			return "Advertising";
		}
		if (gamestate == GameState.BoatRevalSetUp || gamestate == GameState.BoatReveal)
		{
			return "BoatReveal";
		}
		if (gamestate == GameState.Vallhalla_GameOverSetUp || gamestate == GameState.Vallhalla_GameOver)
		{
			return "Vallhalla_GameOver";
		}
		if (gamestate == GameState.Valhalla_CheatSetUp || gamestate == GameState.Valhalla_Cheat)
		{
			return "Valhalla_Cheat";
		}
		if (gamestate == GameState.MergeResultReveal || gamestate == GameState.MergeResultRevealSetUp)
		{
			return "SplashSceen";
		}
		if (gamestate == GameState.LevelUpHeroViewSetUp || gamestate == GameState.LevelUpHeroView)
		{
			return "LevelUpHeroView";
		}
		if (gamestate == GameState.MessageDisplaySystemSetUp || gamestate == GameState.MessageDisplaySystem)
		{
			return "MessageDisplaySystem";
		}
		if (gamestate == GameState.BlackHandGachaScreenSetUp || gamestate == GameState.BlackHandGachaScreen)
		{
			return "BlackHandGachaScreen";
		}
		if (gamestate == GameState.RelicSmashSetUp || gamestate == GameState.RelicSmash)
		{
			return "RelicSmash";
		}
		if (gamestate == GameState.LandBatttleSetUp || gamestate == GameState.LandBattle)
		{
			return "LandBattle";
		}
		if (gamestate == GameState.IntroCutSceneSetUp || gamestate == GameState.IntroCutScene)
		{
			return "IntroCutScene";
		}
		if (gamestate == GameState.EvolutionSetUp || gamestate == GameState.Evolution)
		{
			return "Evolution";
		}
		if (gamestate == GameState.CustomeAdvertsSetUp || gamestate == GameState.CustomAdverts)
		{
			return "CustomeAdvert";
		}
		return "UnknownState";
	}

	internal static void SetScreenView()
	{
		AnalyticsEventLog.SetScreenView(null, GetScreenStateToString(Game1.nextgamestate));
	}
}
