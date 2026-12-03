using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Lose;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.VictoryGacha;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;

internal class ResultsBannerManager
{
	private ResultsBanner resultsbanner;

	private LoseDisplayManager losedisplaymanager;

	private DrawDisplayHandler StaleMatedisplayhandler;

	public VictoryDisplayHandler victorydisplayhandler;

	private BattleResult battleresult;

	private bool IsForLandBattle;

	private bool ShowingRewards;

	private bool HasSetEnd;

	public ResultsBannerManager(bool PlayerWon, bool WasADraw, bool _IsForLandBattle)
	{
		HasSetEnd = false;
		IsForLandBattle = _IsForLandBattle;
		resultsbanner = new ResultsBanner(PlayerWon, WasADraw);
		if (IsForLandBattle && PlayerWon && LandBattleLocationManager.IsFinalSquadInFanalSubLevel)
		{
			MusicManager.playsong(SongTitle.GameOverWin, ref Game1.MusicMngr, restart: true);
		}
		battleresult = BattleResult.Win;
		if (WasADraw)
		{
			battleresult = BattleResult.Draw;
		}
		else if (!PlayerWon)
		{
			battleresult = BattleResult.Loss;
		}
		ShowingRewards = false;
	}

	public void UpdateResultsBannerManager(float DeltaTime, Player player, out bool FullyExitNow, DarkeBar darkbar, out bool StartDetonatingLootNow, GachaGen gachagen)
	{
		FullyExitNow = false;
		StartDetonatingLootNow = false;
		if (resultsbanner.UpdateResultsBanner(DeltaTime))
		{
			ShowingRewards = true;
			switch (battleresult)
			{
			case BattleResult.Draw:
				StaleMatedisplayhandler = new DrawDisplayHandler();
				break;
			case BattleResult.Loss:
				losedisplaymanager = new LoseDisplayManager();
				break;
			case BattleResult.Win:
				victorydisplayhandler = new VictoryDisplayHandler(gachagen, IsForLandBattle);
				break;
			}
		}
		if (!ShowingRewards)
		{
			return;
		}
		bool flag = false;
		switch (battleresult)
		{
		case BattleResult.Draw:
			flag = StaleMatedisplayhandler.UpdateDrawDisplayHandler(DeltaTime, player, out FullyExitNow);
			break;
		case BattleResult.Loss:
			flag = losedisplaymanager.UpdateLoseDisplayManager(DeltaTime, player, out FullyExitNow);
			if (IsForLandBattle & FullyExitNow)
			{
				StartDetonatingLootNow = true;
			}
			break;
		case BattleResult.Win:
			if (gachagen.LootCount <= 0 && RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer && !HasSetEnd)
			{
				HasSetEnd = true;
				player.pvp_ticketsystem.PVPBattleStarted_SetTime(PlayerWonButBotNothing: true, WasNemesis: false, WasDraw: false, player, IsPostBattle: true);
			}
			if (victorydisplayhandler.UpdateVictoryDisplayHandler(DeltaTime, player.player.touchinput, out StartDetonatingLootNow, out FullyExitNow, gachagen, IsForLandBattle))
			{
				resultsbanner.LerpOff();
				darkbar.SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
			}
			break;
		}
		if (flag)
		{
			resultsbanner.LerpOff();
			darkbar.SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
		}
	}

	public void DrawResultsBannerManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		resultsbanner.DrawResultsBanner(pointspritebatch, ExtraOffset);
		if (!ShowingRewards)
		{
			return;
		}
		switch (battleresult)
		{
		case BattleResult.Draw:
			if (!IsForLandBattle)
			{
				StaleMatedisplayhandler.DrawDrawDisplayHandler(pointspritebatch, ExtraOffset.Y);
			}
			break;
		case BattleResult.Loss:
			if (!IsForLandBattle)
			{
				losedisplaymanager.DrawLoseDisplayManager(pointspritebatch, ExtraOffset);
			}
			break;
		case BattleResult.Win:
			victorydisplayhandler.DrawVictoryDisplayHandler(pointspritebatch, IsForLandBattle, ExtraOffset);
			break;
		}
	}
}
