using Microsoft.Xna.Framework;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

namespace TinyNiceVikings.HeroInfo.HeroSpecials;

internal class landBattlePowerUpData
{
	internal static PartternDataPack getAttackPattern(HEROSKILL heroskill, int HeroLevel, out PartternDataPack SecondaryPatternpack)
	{
		return LandBattlePatternData.getAttackPattern(heroskill, HeroLevel, out SecondaryPatternpack);
	}

	internal static string GetDescriptorForThisPowerUp(HEROSKILL heroskill, int HeroLevel, ref Vector3 Clr, ref Rectangle DrawRect)
	{
		string text = "";
		LandBattlePowerPack landBattleAttackPower = HeroSpecialsLandBattle.GetLandBattleAttackPower(heroskill, HeroLevel);
		text = HeroSpecialsLandBattle.GetHeroSkillPrimaryTypeToString(landBattleAttackPower.heroSkillPrimaryType, ref DrawRect);
		text += " ";
		text += HeroSpecialsLandBattle.GetHeroSkillSecondaryTypeToSTring(landBattleAttackPower.heroSkillSecondaryType);
		Clr = ColourData.GetColourFromAttackTypoe(landBattleAttackPower.heroSkillPrimaryType);
		return text;
	}

	internal static PARTICLETYPE GetParticleType(HEROSKILL heroskil, out PARTICLETYPE SecondaryParticleType_ForTrail)
	{
		PARTICLETYPE pARTICLETYPE = PARTICLETYPE.None;
		pARTICLETYPE = PARTICLETYPE.FireBall_Loop;
		SecondaryParticleType_ForTrail = PARTICLETYPE.None;
		switch (heroskil)
		{
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			pARTICLETYPE = PARTICLETYPE.Shield;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Shield_Trail;
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			pARTICLETYPE = PARTICLETYPE.WindsOfNjord;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Wind_Trail;
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			pARTICLETYPE = PARTICLETYPE.WaterWavePiece;
			SecondaryParticleType_ForTrail = PARTICLETYPE.WaterSplashResidue;
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			pARTICLETYPE = PARTICLETYPE.FireBall_Loop;
			SecondaryParticleType_ForTrail = PARTICLETYPE.FireBallLoop_SmokeTrail;
			break;
		case HEROSKILL.MeteeorStorm_LB:
			pARTICLETYPE = PARTICLETYPE.FireBall_Loop;
			SecondaryParticleType_ForTrail = PARTICLETYPE.FireBallLoop_SmokeTrail;
			break;
		case HEROSKILL.FloralBarrage_LB:
			pARTICLETYPE = PARTICLETYPE.Flowers;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Petals;
			break;
		case HEROSKILL.Trident_Wave_LB:
			pARTICLETYPE = PARTICLETYPE.trident;
			SecondaryParticleType_ForTrail = PARTICLETYPE.tridenTrail;
			break;
		case HEROSKILL.AxeCrescendo_LB:
			pARTICLETYPE = PARTICLETYPE.SpinningAxe;
			SecondaryParticleType_ForTrail = PARTICLETYPE.SpinningAxeTrail;
			break;
		case HEROSKILL.MoonPull_LB:
			pARTICLETYPE = PARTICLETYPE.TheMoon;
			break;
		case HEROSKILL.CanonStrike_LB:
			pARTICLETYPE = PARTICLETYPE.CanonStrike;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Rock_Trail;
			break;
		case HEROSKILL.RainOfSpiders_LB:
			pARTICLETYPE = PARTICLETYPE.Spider;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Cobweb_Trail;
			break;
		case HEROSKILL.VortextOfShadows_LB:
			pARTICLETYPE = PARTICLETYPE.VortexParticle;
			SecondaryParticleType_ForTrail = PARTICLETYPE.VortexTrail;
			break;
		case HEROSKILL.FireWave_LB:
			pARTICLETYPE = PARTICLETYPE.FireWave_LB;
			SecondaryParticleType_ForTrail = PARTICLETYPE.FireWave_LB;
			break;
		case HEROSKILL.Nordicalypse_LB:
			pARTICLETYPE = PARTICLETYPE.Nordicalypse_LB;
			SecondaryParticleType_ForTrail = PARTICLETYPE.Nordicalypse_Trail;
			break;
		case HEROSKILL.CrossOver_LB:
			pARTICLETYPE = PARTICLETYPE.CrossOver_LB;
			SecondaryParticleType_ForTrail = PARTICLETYPE.DiceTrail;
			break;
		}
		return pARTICLETYPE;
	}

	internal static Vector3 GetColourForBlackOut(HEROSKILL heroskil, ref Vector3 LineColour, ref Vector3 FrontLineColour)
	{
		Vector3 result = Vector3.Zero;
		LineColour = Vector3.One;
		FrontLineColour = Vector3.One;
		switch (heroskil)
		{
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			result = new Vector3(0.6f, 0.8f, 0.6f);
			LineColour = new Vector3(0.8f, 1f, 0.8f);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			result = new Vector3(0.3f, 0.7f, 0.7f);
			LineColour = new Vector3(0f, 0.5f, 0.5f);
			FrontLineColour = new Vector3(0.6f, 0.9f, 0.9f);
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			result = new Vector3(0f, 0.5f, 0.5f);
			LineColour = new Vector3(0.2f, 0.7f, 0.7f);
			FrontLineColour = new Vector3(0.5f, 0.9f, 0.9f);
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			result = new Vector3(0.5f, 0.2f, 0f);
			LineColour = new Vector3(0.7f, 0.6f, 0f);
			FrontLineColour = new Vector3(0.9f, 0.9f, 0.5f);
			break;
		case HEROSKILL.MeteeorStorm_LB:
			result = new Vector3(0.5f, 0.15f, 0.1f);
			LineColour = new Vector3(0.6f, 0.27f, 0.17f);
			FrontLineColour = new Vector3(0.8f, 0.5f, 0.25f);
			break;
		case HEROSKILL.FloralBarrage_LB:
			result = new Vector3(0.9f, 0.4f, 0.7f);
			LineColour = new Vector3(0.96f, 0.64f, 1f);
			FrontLineColour = new Vector3(0.96f, 0.64f, 1f);
			break;
		case HEROSKILL.Trident_Wave_LB:
			result = new Vector3(0.2f, 0.35f, 0.7f);
			LineColour = new Vector3(0.3f, 0.55f, 1f);
			FrontLineColour = new Vector3(0.3f, 0.55f, 1f);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			result = new Vector3(0.85f, 0.2f, 0.16f);
			LineColour = new Vector3(0.8f, 0.4f, 0.25f);
			FrontLineColour = new Vector3(0.8f, 0.5f, 0.25f);
			break;
		case HEROSKILL.MoonPull_LB:
			result = new Vector3(0f, 0f, 0.3f);
			LineColour = new Vector3(0.28f, 0f, 0.55f);
			FrontLineColour = new Vector3(0.28f, 0f, 0.55f);
			break;
		case HEROSKILL.CanonStrike_LB:
			result = new Vector3(0.46f, 0.38f, 0.25f);
			LineColour = new Vector3(0.5f, 0.4f, 0.3f);
			FrontLineColour = new Vector3(0.7f, 0.6f, 0.5f);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			result = new Vector3(0.5f, 0.3f, 0.84f);
			LineColour = new Vector3(0.5f, 0.26f, 0.84f);
			FrontLineColour = new Vector3(0.9f, 0.4f, 1f);
			break;
		case HEROSKILL.VortextOfShadows_LB:
			result = Vector3.Zero;
			LineColour = new Vector3(0.2f, 0.2f, 0.2f);
			FrontLineColour = new Vector3(0.45f, 0.45f, 0.77f);
			break;
		case HEROSKILL.FireWave_LB:
			result = new Vector3(0.78f, 0.2f, 0.2f);
			LineColour = new Vector3(0.86f, 0.5f, 0.3f);
			FrontLineColour = new Vector3(0.86f, 0.5f, 0.3f);
			break;
		case HEROSKILL.Nordicalypse_LB:
			result = new Vector3(0.1f, 0.1f, 0f);
			LineColour = new Vector3(0.26f, 0.23f, 0.1f);
			FrontLineColour = new Vector3(0.5f, 0.45f, 0.2f);
			break;
		case HEROSKILL.CrossOver_LB:
			result = new Vector3(0f, 0.1f, 0.3f);
			LineColour = new Vector3(0f, 0.16f, 0.45f);
			FrontLineColour = new Vector3(0.1f, 0.3f, 0.65f);
			break;
		}
		return result;
	}
}
