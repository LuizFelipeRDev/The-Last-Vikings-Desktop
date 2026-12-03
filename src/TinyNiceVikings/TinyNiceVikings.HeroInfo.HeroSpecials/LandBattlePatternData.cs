using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

namespace TinyNiceVikings.HeroInfo.HeroSpecials;

internal class LandBattlePatternData
{
	internal static PartternDataPack getAttackPattern(HEROSKILL heroskill, int HeroLevel, out PartternDataPack SecondaryPatternpack)
	{
		PartternDataPack partternDataPack = new PartternDataPack();
		switch (heroskill)
		{
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.06f, 0.06f, 0f, 0f, AngledProjectionMode.None, 2, 800f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.01f, 1f);
			partternDataPack.AddSineWave(200f, 200f, 0f, 1f, 1f, 0f, SinPatternType.PingPong);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
		{
			float num = 0.15f;
			num /= (float)(HeroLevel + 1);
			if (num < 0.01f)
			{
				num = 0.01f;
			}
			int num2 = 10;
			num2 += HeroLevel * 5;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 90f, 0f, AngledProjectionMode.Random, num2, 900f, 0.05f, 0.4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.12f, 1f, 500f);
			partternDataPack.AddSineWave(5f, 15f, 0f, 1f, 4f, 0f, SinPatternType.Random);
			break;
		}
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
		{
			float num = 0.2f;
			num /= (float)(HeroLevel + 1);
			int num2 = 10;
			num2 += HeroLevel * 5;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 90f, 0f, AngledProjectionMode.Random, num2, 10f, 500f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.02f, 1f, 20f);
			partternDataPack.AddSineWave(10f, 30f, 0f, 0.2f, 0.5f, 0f, SinPatternType.Random);
			break;
		}
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
		{
			float num = 0.03f;
			int num2 = 20;
			num2 += HeroLevel * 10;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 90f, 0f, AngledProjectionMode.Random, num2, 900f, 0f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.05f, 1f);
			partternDataPack.AddSineWave(20f, 40f, 0f, 4f, 8f, 0f, SinPatternType.Random);
			break;
		}
		case HEROSKILL.MeteeorStorm_LB:
		{
			float num = 0.2f;
			num /= (float)(HeroLevel + 1);
			int num2 = 20;
			num2 += HeroLevel * 10;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 130f, 10f, AngledProjectionMode.Random, num2, 1500f, 0f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.1f, 1f, 800f);
			break;
		}
		case HEROSKILL.FloralBarrage_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.02f, 0.02f, 120f, 0f, AngledProjectionMode.FullSprial, 60, 500f, 0f, 14f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.2f, 1f);
			break;
		case HEROSKILL.Trident_Wave_LB:
		{
			float num = 0.2f;
			num /= (float)(HeroLevel + 1);
			int num2 = 20;
			num2 += HeroLevel * 10;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 90f, 0f, AngledProjectionMode.Random, num2, 10f, 500f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.02f, 1f, 40f);
			partternDataPack.AddSineWave(40f, 60f, 0f, 0.2f, 0.5f, 0f, SinPatternType.Random);
			break;
		}
		case HEROSKILL.AxeCrescendo_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 90f, 0f, AngledProjectionMode.Random, 6, 800f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.AddSineWave(200f, 200f, 0f, 1f, 1f, 0f, SinPatternType.Random);
			break;
		case HEROSKILL.MoonPull_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 140f, 0f, AngledProjectionMode.RandomWidening, 1 + HeroLevel, 200f, 0f, 0.4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: false, 0.4f, 0.4f);
			break;
		case HEROSKILL.CanonStrike_LB:
		{
			float num = 0.2f;
			num /= (float)(HeroLevel + 1);
			int num2 = 20;
			num2 += HeroLevel * 10;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 180f, 0f, AngledProjectionMode.Random, num2, 1300f, 0f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.1f, 1f, 800f);
			break;
		}
		case HEROSKILL.RainOfSpiders_LB:
		{
			float num = 0.03f;
			int num2 = 20;
			num2 += HeroLevel * 10;
			partternDataPack.SetUpPattern_AngledProjection(num, num, 180f, 0f, AngledProjectionMode.Random, num2, 300f, 0f, 0f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.5f, 1f, 500f);
			break;
		}
		case HEROSKILL.VortextOfShadows_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.03f, 0.03f, 90f, 0f, AngledProjectionMode.FullSprial, 40, 1100f, 0f, 40f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.3f, 1f);
			break;
		case HEROSKILL.FireWave_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 120f, 90f, AngledProjectionMode.PingPong, 25, 1100f, 100f, 4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.09f, 0.09f);
			break;
		case HEROSKILL.Nordicalypse_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 130f, 0f, AngledProjectionMode.RandomWidening, 10, 900f, 0f, 0.4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.09f, 0.09f);
			break;
		case HEROSKILL.CrossOver_LB:
			partternDataPack.SetUpPattern_AngledProjection(0.03f, 0.03f, 90f, 0f, AngledProjectionMode.PingPong, 20, 1000f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.1f, 1f);
			break;
		case HEROSKILL.None:
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 90f, 0f, AngledProjectionMode.Random, 6, 800f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 90f, 0f, AngledProjectionMode.Random, 6, 800f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.03f, 0.03f, 90f, 0f, AngledProjectionMode.PingPong, 20, 1200f, 0f, 1f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.03f, 0.03f, 90f, 0f, AngledProjectionMode.FullSprial, 40, 1500f, 0f, 40f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.03f, 0.03f, 90f, 0f, AngledProjectionMode.FullSprial, 60, 400f, 0f, 14f, 0f, _HardFlipRotation: false, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 120f, 90f, AngledProjectionMode.PingPong, 25, 900f, 0f, 4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			partternDataPack.SetUpPattern_AngledProjection(0.1f, 0.1f, 120f, 0f, AngledProjectionMode.RandomWidening, 60, 900f, 0f, 0.4f, 0f, _HardFlipRotation: true, _RandomizeArcRotation: true, Game1.Rnd, _EmitsSecondaryParticles: true, 0.4f, 0.4f);
			break;
		}
		SecondaryPatternpack = new PartternDataPack();
		SecondaryPatternpack.SetUpBasicParticle();
		return partternDataPack;
	}
}
