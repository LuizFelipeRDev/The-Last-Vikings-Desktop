namespace TinyNiceVikings.Game.ParticleSystems;

internal class EnemyProjectileParticleComponentLoader
{
	public static ParticleSystem LoadParticleComponent(EnemyProjectileParticleType _Type)
	{
		ParticleSystem result = null;
		switch (_Type)
		{
		case EnemyProjectileParticleType.SMOKE:
			result = ParticleSystemLoader.GetSmokeParticleSystem();
			break;
		case EnemyProjectileParticleType.PURPLE_ESSENCE:
			result = ParticleSystemLoader.GetPurpleEssenceParticleSystem();
			break;
		case EnemyProjectileParticleType.CHICKEN_FEATHER:
			result = ParticleSystemLoader.GetChickenFeatherParticleSystem();
			break;
		case EnemyProjectileParticleType.FEATHER_BURST:
			result = ParticleSystemLoader.GetFeatherBurstParticleSystem();
			break;
		case EnemyProjectileParticleType.RAINBOW:
			result = ParticleSystemLoader.GetRainbowParticleSystem();
			break;
		case EnemyProjectileParticleType.BLUE_ESSENCE:
			result = ParticleSystemLoader.GetBlueEssenceParticleSystem();
			break;
		case EnemyProjectileParticleType.BLUE_BURST:
			result = ParticleSystemLoader.GetBlueBurstParticleSystem();
			break;
		case EnemyProjectileParticleType.EV_STAR_ESSENCE:
			result = ParticleSystemLoader.GetStarEssenceParticleSystem();
			break;
		case EnemyProjectileParticleType.EV_STAR_BURST:
			result = ParticleSystemLoader.GetStarBurstParticleSystem();
			break;
		case EnemyProjectileParticleType.EV_RAINBOW_BURST:
			result = ParticleSystemLoader.GetRainbowBurstParticleSystem();
			break;
		}
		return result;
	}
}
