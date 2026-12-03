using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TownMenu.Recruitment;
using TinyNiceVikings.TownMenu.Vault;

namespace TinyNiceVikings.TownMenu;

internal class KillSechOnTownFolk
{
	internal static void KillSpeech(MainMenuManager mainmenumanager, PierManager piermanager, RecruitmanetManager recruitmentmanager, BoatYardManager boatyardmanager, OptionsManager optionsmanager, LootVaultManager lootvaultmanager)
	{
		if (menuStateManager.menustate == MenuState.CampFire)
		{
			boatyardmanager?.KillSpeech();
			recruitmentmanager?.KillSpeech();
		}
		if (menuStateManager.menustate == MenuState.BoatYard)
		{
			mainmenumanager?.KillSpeech();
			piermanager?.KillSpeech();
		}
		if (menuStateManager.menustate == MenuState.Pier)
		{
			boatyardmanager?.KillSpeech();
		}
		if (menuStateManager.menustate == MenuState.TownHub)
		{
			mainmenumanager?.KillSpeech();
			optionsmanager?.KillSpeech();
		}
		if (menuStateManager.menustate == MenuState.Options)
		{
			lootvaultmanager?.KillSpeech();
			recruitmentmanager?.KillSpeech();
		}
		if (menuStateManager.menustate == MenuState.Vault)
		{
			optionsmanager?.KillSpeech();
		}
	}
}
