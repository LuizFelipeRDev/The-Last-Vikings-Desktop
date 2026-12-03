using Microsoft.Xna.Framework;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.CoreEmitterPositionManager;

internal class CorePositionData
{
	internal static CorePositionInfo getCoreData(HEROSKILL heroskill, int HeroLevel)
	{
		CorePositionInfo corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(412f, 384f));
		switch (heroskill)
		{
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(200f, 790f));
			corePositionInfo.SetUpSetOsicllator(0.5f, 0.9f, 0f, 0f, 0f, 30f, 30f, 0f, 0f, 1f);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(-20f, 384f));
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(-20f, 560f));
			break;
		case HEROSKILL.MeteeorStorm_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(200f, -100f));
			break;
		case HEROSKILL.FloralBarrage_LB:
		{
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(512f, 340f));
			corePositionInfo.SetUpSetOsicllator(1f, 1.5f, 1f, 1.5f, 0f, 8f, 8f, 8f, 8f, 1f);
			AttackParticle attackParticle = new AttackParticle();
			AttackParticleData.SetParticle(attackParticle, PARTICLETYPE.GiantFlower);
			corePositionInfo.SetUpDrawableCore(attackParticle);
			break;
		}
		case HEROSKILL.Trident_Wave_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(200f, 500f));
			corePositionInfo.SetUpSetOsicllator(0.5f, 0.9f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 1f);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(-200f, 384f));
			break;
		case HEROSKILL.MoonPull_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(612f, -120f));
			break;
		case HEROSKILL.CanonStrike_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(800f, -100f));
			corePositionInfo.SetUpSetOsicllator(0.5f, 0.9f, 0.4f, 0.8f, 0f, 30f, 30f, 10f, 10f, 1f);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(612f, 300f));
			break;
		case HEROSKILL.VortextOfShadows_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(612f, 300f));
			corePositionInfo.SetUpSetOsicllator(0.5f, 0.9f, 0.4f, 0.8f, 0f, 5f, 5f, 5f, 5f, 1f);
			break;
		case HEROSKILL.FireWave_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.ScreenCenterOscilator, new Vector2(500f, 300f));
			corePositionInfo.SetUpSetOsicllator(0.5f, 0.9f, 0.4f, 0.8f, 0f, 10f, 10f, 10f, 10f, 1f);
			break;
		case HEROSKILL.Nordicalypse_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(452f, -20f));
			break;
		case HEROSKILL.CrossOver_LB:
			corePositionInfo = new CorePositionInfo(CorePatterDescriber.Static, new Vector2(-20f, 500f));
			break;
		}
		return corePositionInfo;
	}
}
