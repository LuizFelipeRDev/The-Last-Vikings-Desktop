using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.HeroGacha;
using TinyNiceVikings.Gashapon.PetG;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.LandBattles.Gacha;

internal class LandBattleGachaManager
{
	public GashaponPanelManager gashaponmanageer;

	private HEROTYPE herotypefound;

	private PETTYPE pettypefound;

	private bool Exiting;

	private bool LerpingOffVictoryText;

	private PetCoinGacha petcoingacha;

	private ResultsBanner victorytext;

	private bool IsHeroStone;

	private int HeroStones;

	public LandBattleGachaManager(Player player)
	{
		LerpingOffVictoryText = false;
		petcoingacha = new PetCoinGacha();
		victorytext = new ResultsBanner(Won: true, Draw: false);
		victorytext.SetComplete();
		Exiting = false;
		herotypefound = heroGachaCalculator.GetTypeOfHeroForThisBeach((TownName)RouteSelectionManager.GetIndexForTown(), player, RouteSelectionManager.CurrentWave, out IsHeroStone, out HeroStones);
		pettypefound = petcoingacha.getpetdroponforthislandbattle(RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave, player);
		if (herotypefound != HEROTYPE.None && pettypefound != PETTYPE.None)
		{
			if (IsHeroStone)
			{
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					herotypefound = HEROTYPE.None;
					IsHeroStone = false;
				}
				else
				{
					pettypefound = PETTYPE.None;
				}
			}
			else
			{
				pettypefound = PETTYPE.None;
			}
		}
		if (herotypefound != HEROTYPE.None && !IsHeroStone)
		{
			player.herostatusinfo.NewHeroFound(herotypefound, player);
		}
		else if (herotypefound != HEROTYPE.None && IsHeroStone)
		{
			player.herostatusinfo.AddHeroSTone();
			player.inventory.GiveHeroSouls(HeroStones);
		}
		gashaponmanageer = new GashaponPanelManager(player, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave, IsForLandBattle: true, herotypefound, IsHeroStone, pettypefound, HeroStones);
	}

	public bool UpdateLandBattleGachaManager(float DeltaTime, Player player)
	{
		victorytext.UpdateResultsBanner(DeltaTime);
		bool flag = gashaponmanageer.UpdateGashaponPanelManager(DeltaTime, player);
		if (gashaponmanageer.Exiting && !LerpingOffVictoryText)
		{
			LerpingOffVictoryText = true;
			victorytext.LerpOff();
		}
		if (flag && !Exiting)
		{
			Exiting = true;
			return true;
		}
		return false;
	}

	public void DrawLandBattleGachaManager(SpriteBatch pointspritebatch)
	{
		victorytext.DrawResultsBanner(pointspritebatch, new Vector2(0f, -100f));
		gashaponmanageer.DrawGashaponPanelManager(pointspritebatch, new Vector2(0f, 100f));
	}
}
