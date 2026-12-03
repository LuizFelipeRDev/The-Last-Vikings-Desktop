using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.DiceRoller;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha;

internal class HeroGachaManager
{
	private GridViewManager heroviewmanager;

	private heroInfoTab heroinfotab;

	private bool ShowingHeroTab;

	private DiceRollManager dicerollmanager;

	private bool ShowingDiceRoller;

	private LerpHandler_Float SidewaysLerperForSubScreen;

	public HeroGachaManager(Player player, TravellingSalesmanScheduler travellingSalesmanScheduler)
	{
		heroviewmanager = new GridViewManager(player, travellingSalesmanScheduler);
		ShowingHeroTab = false;
		SidewaysLerperForSubScreen = new LerpHandler_Float();
	}

	public bool UpdateHeroGachaManager(float DeltaTime, Player player, TravellingSalesmanScheduler travellingSalesmanScheduler, HSData hsdata)
	{
		bool ExitNow = false;
		SidewaysLerperForSubScreen.UpdateLerpHandler(DeltaTime);
		if (ShowingHeroTab)
		{
			bool StartedExit = false;
			bool flag = heroinfotab.UpdateheroInfoTab(DeltaTime, player, out StartedExit);
			if (StartedExit)
			{
				SidewaysLerperForSubScreen.SetLerp(SetStartingSize: false, 0f, 0f, 3f, ForceResetSpeed: true);
			}
			if (flag)
			{
				ShowingHeroTab = false;
				heroviewmanager.HeroTabClosed();
			}
		}
		else if (ShowingDiceRoller)
		{
			bool ResetViewAndLerpNow;
			bool GachaFullyComplete;
			bool RollStopped;
			int num = dicerollmanager.UpdateDiceRollManager(DeltaTime, SidewaysLerperForSubScreen.Value, player, out ResetViewAndLerpNow, out GachaFullyComplete, travellingSalesmanScheduler, out RollStopped, hsdata);
			if (num != -1)
			{
				heroviewmanager.SetValue(num, RollStopped);
			}
			if (ResetViewAndLerpNow)
			{
				heroviewmanager.ResetAfterGachaUnlock(travellingSalesmanScheduler, player);
				TravellingMerchantGuy.GachaDropComplete = true;
				SidewaysLerperForSubScreen.SetLerp(SetStartingSize: true, 0f, 0f, 3f);
				Sengine.TargetWorldOriginandScale.X = 0f;
				Sengine.WorldOriginandScale.X = 0f;
			}
			if (GachaFullyComplete)
			{
				ShowingDiceRoller = false;
			}
			heroviewmanager.UpdateDuringDiceRoll(DeltaTime);
		}
		else
		{
			bool PressedBuy;
			bool ServerTimeResetSynch;
			HEROTYPE hEROTYPE = heroviewmanager.UpdateGridViewManager(DeltaTime, player, Vector2.Zero, out ExitNow, out PressedBuy, travellingSalesmanScheduler, out ServerTimeResetSynch);
			if (PressedBuy)
			{
				dicerollmanager = new DiceRollManager();
				ShowingDiceRoller = true;
				SidewaysLerperForSubScreen.SetLerp(SetStartingSize: false, 0f, -1024f, 3f, ForceResetSpeed: true);
			}
			if (hEROTYPE != HEROTYPE.None)
			{
				heroinfotab = new heroInfoTab(hEROTYPE, HeroOrWeaponGrid.LevelOfLastThingSelected, player, player.herostatusinfo.herostatuses[(int)hEROTYPE].GetEvolutionLevel());
				ShowingHeroTab = true;
				SidewaysLerperForSubScreen.SetLerp(SetStartingSize: false, 0f, -1024f, 3f, ForceResetSpeed: true);
			}
			if (ServerTimeResetSynch)
			{
				ExitNow = true;
				TravellingMerchantGuy.ForceReset = true;
			}
		}
		return ExitNow;
	}

	public void DrawHeroGachaManager(SpriteBatch pointspritebatch, MainMenuManager mainmenumanager)
	{
		Vector2 zero = Vector2.Zero;
		zero.X = SidewaysLerperForSubScreen.Value;
		if (ShowingHeroTab)
		{
		}
		heroviewmanager.DrawGridViewManager(pointspritebatch, zero, ShowingDiceRoller);
		if (ShowingDiceRoller)
		{
			dicerollmanager.DrawDiceRollManager(pointspritebatch, new Vector2(SidewaysLerperForSubScreen.Value + 1024f, 0f));
		}
		mainmenumanager?.DrawMainMenuManager(pointspritebatch);
		if (ShowingHeroTab)
		{
			heroinfotab.DrawheroInfoTab(pointspritebatch, new Vector2(SidewaysLerperForSubScreen.Value + 1024f, 0f));
		}
		if (ShowingDiceRoller)
		{
			dicerollmanager.PostDraw(pointspritebatch);
		}
	}
}
