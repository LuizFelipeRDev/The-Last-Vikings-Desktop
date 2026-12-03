using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.GameBoat.WaterSplash;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class PVPBattleBoatManager
{
	public BoatArrivalManager boatarrivalmanager;

	public WaterSplashManager watersplashManager;

	public PVPBattleBoatManager(Player player)
	{
		boatarrivalmanager = new BoatArrivalManager(player);
		watersplashManager = new WaterSplashManager(boatarrivalmanager.GetBoatFromArrival(), _nightTime: true);
		watersplashManager.ForceAnimation(WaterSplashManager.ANIM_TYPE.CONSTANT_LOOP);
	}

	public void StartPVPBattle(bool IsNemesis)
	{
		boatarrivalmanager.StartPVPBattle(IsNemesis);
	}

	public void UpdateNemesisBattleManager(float DeltaTime)
	{
		boatarrivalmanager.UpdateBoatArrival_NemesisBattle(DeltaTime);
	}

	public void UpdatePVPBattleBoatManager(float DeltaTime, out bool isBoatDocked)
	{
		isBoatDocked = boatarrivalmanager.UpdateBoatArrivalManager(DeltaTime);
		if (isBoatDocked)
		{
			watersplashManager.PlayStoppingAnimation();
		}
		watersplashManager.UpdateWaterSplashManager(DeltaTime);
	}

	public void DrawPVPBattleBoatManager(SpriteBatch pointspritebatch)
	{
		boatarrivalmanager.DrawBoatArrivalManager(pointspritebatch);
		watersplashManager.DrawWaterSplashManager(pointspritebatch);
	}
}
