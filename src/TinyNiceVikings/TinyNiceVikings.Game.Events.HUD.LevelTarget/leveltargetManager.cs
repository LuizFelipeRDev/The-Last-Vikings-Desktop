using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.Events.HUD.LevelTarget;

internal class leveltargetManager
{
	public int Targets;

	private int VehiclesKilledInTotal;

	private int ProjectilesKilledTotal;

	private bool ProjectilesCounted;

	private bool EnemyVehiclesCounted;

	private SquadIcon squadicon;

	private GameObject TextItem;

	private GameObject MiniTextHeading;

	private string Remaining;

	private string Heading;

	private GameObject BG;

	private Vector2 BGScale;

	private int DefaultTgts;

	private int ExtraPerWave;

	private int MaxCap;

	internal static float BGAlphs = 0.7f;

	public leveltargetManager(EventHolder eventholder, bool _ProjectilesCounted, bool _EnemyVehiclesCounted, Player player)
	{
		MaxCap = eventholder.Converted_EnemiesInAWave_Cap;
		DefaultTgts = eventholder.Coverted_WaveBasedMonsterRush_NumberOfThingsToKillPerWave;
		ExtraPerWave = eventholder.Coverted_WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;
		ProjectilesKilledTotal = 0;
		ProjectilesCounted = _ProjectilesCounted;
		EnemyVehiclesCounted = _EnemyVehiclesCounted;
		squadicon = new SquadIcon(0, 1);
		squadicon.vLocation.X = 20f;
		squadicon.vLocation.Y = 120f + (Sengine.ScreenRatioUpwardsMultiplier.Y * 100f - 100f);
		TextItem = new GameObject();
		TextItem.SetAllColours(ColourData.GoldTextColour);
		TextItem.scale = AssetContainer.TextScaleFour;
		TextItem.vLocation = new Vector2(squadicon.vLocation.X + 30f, squadicon.vLocation.Y);
		TextItem.vLocation.Y -= 15f * Sengine.ScreenRatioUpwardsMultiplier.Y - 15f;
		MiniTextHeading = new GameObject();
		MiniTextHeading.scale = AssetContainer.TextScaleTwo;
		MiniTextHeading.vLocation = squadicon.vLocation;
		MiniTextHeading.vLocation.Y -= 20f;
		MiniTextHeading.vLocation.X += 30f;
		Heading = Localization.GetText(356);
		Remaining = "x";
		BG = new GameObject();
		BG.SetAllColours(0f, 0f, 0f);
		BG.DrawRect = Game1.WHitePixelRect;
		BG.DrawOrigin = new Vector2(0f, 0.5f);
		BG.SetAlpha(BGAlphs);
		BGScale = new Vector2(280f, 54f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BG.vLocation.Y = squadicon.vLocation.Y;
		Targets = GetTargets(player);
	}

	public void SetNewLevel(Player player, EventHolder eventholder)
	{
		Targets = GetTargets(player);
		float helthMult = 10f;
		int baeseAdd = 50;
		float spawnMult = 0.7f;
		float vehicleDamageMult = 10f;
		int vehicleHealthExtra = 30;
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			helthMult = eventholder.Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave;
			baeseAdd = eventholder.Coverted_WaveBasedMonsterRush_HealthToAddPerWave;
			spawnMult = eventholder.Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave;
			vehicleDamageMult = eventholder.Converted_VehicleHealthMultiplier;
			vehicleHealthExtra = eventholder.Converted_vehicleHealthToAdd;
		}
		WaveWrapManager.NewWave_Event(player.livestats.EvSubLvl, baeseAdd, helthMult, spawnMult, vehicleDamageMult, vehicleHealthExtra);
	}

	public bool UpdateleveltargetManager(Player player, float DeltaTime, bool GameOver)
	{
		bool flag = false;
		bool flag2 = false;
		if (EnemyVehicleManager.DeadEnemies != VehiclesKilledInTotal && EnemyVehiclesCounted)
		{
			Targets -= EnemyVehicleManager.DeadEnemies - VehiclesKilledInTotal;
			VehiclesKilledInTotal = EnemyVehicleManager.DeadEnemies;
			if (Targets <= 0)
			{
				flag2 = true;
			}
			flag = true;
		}
		if (ProjectilesKilledTotal != player.livestats.EnemyProjectilesDestroyed && ProjectilesCounted)
		{
			Targets -= player.livestats.EnemyProjectilesDestroyed - ProjectilesKilledTotal;
			ProjectilesKilledTotal = player.livestats.EnemyProjectilesDestroyed;
			if (Targets <= 0)
			{
				flag2 = true;
			}
			flag = true;
		}
		if (Targets < 0)
		{
		}
		if (flag)
		{
			TextItem.SetColours(TargetColoursOnly: false, 1f, ColourData.MainGreen.X, ColourData.MainGreen.Y, ColourData.MainGreen.Z, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		}
		if (flag2 && !GameOver)
		{
			player.livestats.NewLevel = true;
			player.livestats.EvSubLvl++;
			Targets = GetTargets(player);
		}
		TextItem.UpdateColours(DeltaTime);
		return flag2;
	}

	private int GetTargets(Player player)
	{
		int num = ExtraPerWave * (player.livestats.EvSubLvl - 1);
		num += DefaultTgts;
		if (num > MaxCap)
		{
			num = MaxCap;
		}
		return num;
	}

	public void DrawleveltargetManager(SpriteBatch pointspritebatch)
	{
		BG.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, BGScale);
		squadicon.DrawSquadIcon(pointspritebatch, Vector2.Zero);
		TextFunctions.DrawTextWithDropShadow(Remaining + Targets, TextItem.scale, TextItem.vLocation, TextItem.GetColour(), TextItem.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false, ConvertToUpper: false, 0f, 0);
		TextFunctions.DrawTextWithDropShadow(Heading, MiniTextHeading.scale, MiniTextHeading.vLocation, MiniTextHeading.GetColour(), MiniTextHeading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
