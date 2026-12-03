using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class WaveDisplay
{
	private LerpHandler_Float lerper;

	private GameObject TxtObject;

	private bool IsAvtive;

	public WaveDisplay()
	{
		TxtObject = new GameObject();
		TxtObject.scale = AssetContainer.TextScaleSix;
		TxtObject.vLocation = new Vector2(900f, 700f);
		TxtObject.SetAllColours(0.9f, 0.9f, 0.9f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 300f, 0f, 3f);
	}

	public void StartedWave(int Stage)
	{
		IsAvtive = true;
		LandBattleUnitWave wave = LandBattleWaveData.GetWave((TownName)RouteSelectionManager.GetIndexForTown(), Stage, RouteSelectionManager.CurrentWave);
		LandBattleLocationManager.TotalSquadsInThisStage = wave.Squads.Count;
		LandBattleLocationManager.SquadPrimaryPowers = new List<HeroSkillPrimaryType>();
		for (int i = 0; i < wave.Squads.Count; i++)
		{
			LandBattleLocationManager.SquadPrimaryPowers.Add(EnemyArmyManager.GetSquadToPrimaryPower(wave.Squads[i]));
		}
	}

	public void CompletedBattleAgainstSquad()
	{
	}

	public void UpdateWaveDisplay(float DeltaTime)
	{
		if (IsAvtive)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
	}

	public void DrawWaveDisplay(SpriteBatch pointspritebarch)
	{
		if (IsAvtive)
		{
			TextFunctions.DrawTextWithDropShadow(LandBattleLocationManager.CurrentStageInLandBattle + 1 + "/" + LandBattleLocationManager.TotalSubLevelsInThisStage, TxtObject.scale, TxtObject.vLocation, TxtObject.GetColour(), TxtObject.fAlpha, AssetContainer.PixelFont, pointspritebarch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
