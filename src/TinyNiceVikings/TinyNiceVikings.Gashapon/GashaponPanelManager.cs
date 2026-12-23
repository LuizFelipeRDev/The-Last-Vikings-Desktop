using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.Gashapon;

internal class GashaponPanelManager
{
	private GashaponPositionManager gashaponpositionmanager;

	private GashaponFrame gashaponframe;

	public bool Exiting = false;

	private GachaGen gachagen;

	private float PopTimer;

	private bool WillAutoComplete;

	private bool FIanlHasBeenSkipped;

	public GashaponPanelManager(Player player, int TownIndex, int Wave, bool IsForLandBattle = false, HEROTYPE herotypefound = HEROTYPE.None, bool IsHeroStone = false, PETTYPE pettypefound = PETTYPE.None, int _HeroSTonesFound = 0, bool BrokeBarricadeForFirstTime = false)
	{
		gachagen = new GachaGen();
		gachagen.GenerateGacha(player, TownIndex, Wave);
		if (BrokeBarricadeForFirstTime)
		{
			gachagen.MoneyCount *= FirstBarricadeBreakGoldReward.GoldMultiplier;
		}
		gashaponpositionmanager = new GashaponPositionManager();
		gashaponpositionmanager.LerpOn();
		if (IsForLandBattle)
		{
			gachagen.OverrideForLandBattle(herotypefound, IsHeroStone, pettypefound, _HeroSTonesFound);
		}
		if (IsForLandBattle)
		{
			int landBattleVictories = LandBattleVictoriesInCity(player, TownIndex, Wave);
			if (landBattleVictories == 1)
			{
				gachagen.CaptureHackSilver = FirstCaptureHackSilverReward.Roll();
			}
			else if (landBattleVictories >= 2)
			{
				gachagen.CaptureHackSilver = FirstCaptureHackSilverReward.RollForRepeatVictory();
			}
		}
		gashaponframe = new GashaponFrame(gachagen);
		if (IsForLandBattle)
		{
			player.BattleCompleteGiveGacha(gachagen, Wave, TownIndex);
			if (gachagen.CaptureHackSilver > 0)
			{
				player.inventory.Gipc(gachagen.CaptureHackSilver, PCSource.CompletingWave);
			}
			return;
		}
		player.achievements.BeatenStage(TownIndex, Wave);
		player.LevelCompleteCheckTargetRewards(Wave, TownIndex);
		player.BattleCompleteGiveGacha(gachagen, Wave, TownIndex);
		player.stats.TryToUnlockPVP(TownIndex, Wave);
	}

	public bool UpdateGashaponPanelManager(float DeltaTime, Player player)
	{
		gashaponpositionmanager.UpdateGashaponPositionManager(DeltaTime);
		gashaponframe.UpdateGashaponFrame(player.player.touchinput.MultiTouchTapArray, DeltaTime, gashaponpositionmanager.Offset);
		bool result = false;
		PopTimer -= DeltaTime;
		if (!Exiting && gashaponpositionmanager.Offset.Y == 0f && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
		{
			player.inputmap.ConsumBackButton();
			if (gashaponframe.TryToActivateTypeFromTap())
			{
				if (PopTimer > -0.4f)
				{
					FIanlHasBeenSkipped = true;
				}
				else
				{
					Finish();
				}
			}
			if (!FIanlHasBeenSkipped)
			{
				PopTimer = 0f;
			}
		}
		player.inputmap.ConsumBackButton();
		if (Exiting && gashaponpositionmanager.OffscreenPos == gashaponpositionmanager.Offset.Y && !Game1.screenfade.FadeActive)
		{
			result = true;
		}
		return result;
	}

	private static int LandBattleVictoriesInCity(Player player, int TownIndex, int Wave)
	{
		if (Wave < 0 || Wave >= player.trophy_andworldprogress.trophiesandprogress_FullWave.Count)
		{
			return 0;
		}
		RelicStatus[] relicstatuses = player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses;
		if (TownIndex < 0 || TownIndex >= relicstatuses.Length)
		{
			return 0;
		}
		return relicstatuses[TownIndex].TimesThisLandBattleBeaten;
	}

	private void Finish()
	{
		Exiting = true;
		gashaponpositionmanager.LerpOn(LerpOff: true);
	}

	public void DrawGashaponPanelManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		gashaponframe.DrawGashaponFrame(gashaponpositionmanager.Offset + ExtraOffset, pointspritebatch);
	}
}
