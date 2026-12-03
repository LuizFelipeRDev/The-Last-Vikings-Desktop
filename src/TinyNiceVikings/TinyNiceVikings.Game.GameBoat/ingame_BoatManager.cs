using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.GameBoat.Fire;
using TinyNiceVikings.Game.GameBoat.WaterSplash;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.GameBoat;

internal class ingame_BoatManager
{
	public inGameBoatPositionController ingameboatpositioncontroller;

	public BoatArmyManager boatarmymanager;

	private WaterSplashManager watersplashmanager;

	private ExplodingWoodManager explodingwoodmanager;

	private WaterTrailManager watertrailmanager;

	private BoatFireManager boatfiremanager;

	public ingame_BoatManager(Player player)
	{
		ingameboatpositioncontroller = new inGameBoatPositionController(player);
		boatarmymanager = new BoatArmyManager(ingameboatpositioncontroller.getSeatPosaitions(), ingameboatpositioncontroller.boat.BoatPosition, player);
		watersplashmanager = new WaterSplashManager(ingameboatpositioncontroller.boat);
		explodingwoodmanager = new ExplodingWoodManager();
		watertrailmanager = new WaterTrailManager(WaterTrailManager.TRAIL_TYPE.BOAT_BASE);
		boatfiremanager = new BoatFireManager(ingameboatpositioncontroller.boat);
		if (HeroActiveSpecialsData.BoatStartingSpeed_Boost > 0f)
		{
			watertrailmanager.StartSpraying(spray: true, 3.5f, 2f, TRAILCOLOURTYPE.PurpleHeroEffect);
		}
	}

	public void SpawnExplodingWood(Vector2 position)
	{
		explodingwoodmanager.Spawn(position, ingameboatpositioncontroller.boat.BoatPosition.Y, 10);
		boatfiremanager.SpawnFire(position.X);
	}

	public void StartSinking()
	{
		if (!ingameboatpositioncontroller.boat.boatsinkingmanager.isSinking)
		{
			watertrailmanager.StartSpraying(spray: false);
			ingameboatpositioncontroller.StartSinking();
			watersplashmanager.PlaySinkingAnimation();
			boatfiremanager.waterLevel = ingameboatpositioncontroller.boat.BoatPosition.Y;
		}
	}

	public Vector2 GetRandomOccupiedSeatLocation(ref int ArrayIndexForTarget)
	{
		Vector2 PositionOfRownerInWorldSpace;
		return boatarmymanager.GetRandomOccupiedSeatLocation(ref ArrayIndexForTarget, out PositionOfRownerInWorldSpace);
	}

	public Vector2 GetOccupiedSeatLocation(int _SeatIndex)
	{
		return boatarmymanager.GetOccupiedSeatLocation(_SeatIndex);
	}

	public void DoAction(TargetZone targetzone, BarGameplayProgressRecord preogressrecord, bool StartBoostNow, bool newButtonTouch)
	{
		if (targetzone != TargetZone.None)
		{
			ingameboatpositioncontroller.DoAction(targetzone, preogressrecord, StartBoostNow);
		}
		if (targetzone == TargetZone.PerfectRow || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			if (StartBoostNow)
			{
				watertrailmanager.StartSpraying(spray: true, 1.5f, 2f, TRAILCOLOURTYPE.OrangeBoost);
			}
			else
			{
				watertrailmanager.StartSpraying(spray: true, 0.5f);
			}
		}
		boatarmymanager.DoAction(targetzone, preogressrecord, StartBoostNow, newButtonTouch);
		watersplashmanager.DoAction(targetzone, StartBoostNow);
	}

	public void Updateingame_BoatManager(float DeltaTime, Player player)
	{
		ingameboatpositioncontroller.UpdateinGameBoatPositionController(DeltaTime, player);
		boatarmymanager.UpdateBoatArmyManager(DeltaTime);
		watersplashmanager.UpdateWaterSplashManager(DeltaTime);
		explodingwoodmanager.UpdateExplodingWoodManager(DeltaTime);
		watertrailmanager.UpdateWaterTrailManager(DeltaTime, ingameboatpositioncontroller.boat);
		boatfiremanager.UpdateBoatFireManager(DeltaTime);
	}

	public void PreDrawInGameBoatManager(SpriteBatch pointspritebatch)
	{
		ingameboatpositioncontroller.PreDrawBoat(pointspritebatch);
		boatarmymanager.PredrawBoatArmyManager(pointspritebatch, ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
		watertrailmanager.DrawWaterTrailManager(pointspritebatch);
	}

	public void DrawInGameBoatManager(SpriteBatch pointspritebatch)
	{
		ingameboatpositioncontroller.DrawBoat(pointspritebatch);
		boatfiremanager.DrawBoatFireManager(pointspritebatch);
		watersplashmanager.DrawWaterSplashManager(pointspritebatch);
		boatarmymanager.DrawBoatArmyManager(pointspritebatch, ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
		explodingwoodmanager.DrawExplodingWoodManager(pointspritebatch);
	}
}
