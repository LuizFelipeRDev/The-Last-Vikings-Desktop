using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class EnemySubSquads
{
	private List<SquadIcon> enemysquads;

	private LerpHandler_Float lerper;

	private SubWavePrimaryPowerIcon powericon;

	public EnemySubSquads()
	{
		enemysquads = new List<SquadIcon>();
		lerper = new LerpHandler_Float();
		SetUpStage();
	}

	private void SetUpStage()
	{
		lerper.SetLerp(SetStartingSize: true, 400f, 0f, 3f);
		enemysquads = new List<SquadIcon>();
		for (int i = 0; i < LandBattleLocationManager.TotalSquadsInThisStage; i++)
		{
			SquadIcon item = new SquadIcon(i, LandBattleLocationManager.TotalSquadsInThisStage);
			enemysquads.Add(item);
		}
		powericon = new SubWavePrimaryPowerIcon();
		powericon.SetUp(LandBattleLocationManager.SquadPrimaryPowers[0], enemysquads[0].vLocation);
	}

	public void PlayerJustKilledSquad()
	{
		if (LandBattleLocationManager.CurrentSquadIndex - 1 < enemysquads.Count)
		{
			enemysquads[LandBattleLocationManager.CurrentSquadIndex - 1].PlayerJustKilledThisSquad();
		}
		if (LandBattleLocationManager.CurrentSquadIndex < enemysquads.Count)
		{
			powericon.SetUp(LandBattleLocationManager.SquadPrimaryPowers[LandBattleLocationManager.CurrentSquadIndex], enemysquads[LandBattleLocationManager.CurrentSquadIndex].vLocation);
		}
		else
		{
			powericon.Kill();
		}
	}

	public void UpdateEnemySubSquads(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		for (int i = 0; i < enemysquads.Count; i++)
		{
			enemysquads[i].UpdateSquadIcon(DeltaTime);
		}
		powericon.UpdateSubWaveIcon(DeltaTime);
	}

	public void DrawEnemySubSquads(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		for (int i = 0; i < enemysquads.Count; i++)
		{
			enemysquads[i].DrawSquadIcon(pointspritebatch, new Vector2(0f, lerper.Value) + ExtraOffset);
		}
		powericon.DrawSubWaveIcon(pointspritebatch, new Vector2(0f, lerper.Value) + ExtraOffset);
	}
}
