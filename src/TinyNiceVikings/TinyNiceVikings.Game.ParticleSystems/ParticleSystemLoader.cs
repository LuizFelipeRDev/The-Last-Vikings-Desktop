using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class ParticleSystemLoader
{
	public static ParticleSystem GetBlueEssenceParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(512);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 1.5f;
		particleSystem.drawRect = new Rectangle(8, 450, 7, 7);
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 10f);
		particleSystem.lifetime = 1.4f;
		particleSystem.gravityMultiplier = 0f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetChickenFeatherParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(32);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = SceneData.PixelScale;
		particleSystem.ClearProbabilityRamp();
		particleSystem.DeclarePossibleDrawRect(0.25f, new Rectangle(681, 332, 3, 4));
		particleSystem.DeclarePossibleDrawRect(0.5f, new Rectangle(684, 335, 4, 4));
		particleSystem.DeclarePossibleDrawRect(0.75f, new Rectangle(677, 337, 4, 4));
		particleSystem.DeclarePossibleDrawRect(1f, new Rectangle(683, 340, 4, 3));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num, num);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 30f);
		particleSystem.lifetime = 2.5f;
		particleSystem.gravityMultiplier = 1f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetStarBurstParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(20);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 2f;
		particleSystem.ClearProbabilityRamp();
		particleSystem.DeclarePossibleDrawRect(0.4f, new Rectangle(607, 363, 7, 7));
		particleSystem.DeclarePossibleDrawRect(1f, new Rectangle(607, 371, 7, 7));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = -1f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 3f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num, num);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 15f);
		particleSystem.lifetime = 2f;
		particleSystem.gravityMultiplier = 2f;
		particleSystem.velocityModifierByScale = 1.5f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetRainbowBurstParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(20);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 2f;
		particleSystem.ClearProbabilityRamp();
		float num = 1f / 6f;
		float num2 = num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(28, 430, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(0, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(8, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(16, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(24, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(32, 450, 7, 7));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = -1f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 3f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num3 = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num3, num3);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 30f);
		particleSystem.lifetime = 1f;
		particleSystem.gravityMultiplier = 3f;
		particleSystem.velocityModifierByScale = 1.5f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetStarEssenceParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(512);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 1.5f;
		particleSystem.drawRect = new Rectangle(607, 363, 7, 7);
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 10f);
		particleSystem.lifetime = 1.4f;
		particleSystem.gravityMultiplier = 0f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetFeatherBurstParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(32);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = SceneData.PixelScale;
		particleSystem.ClearProbabilityRamp();
		particleSystem.DeclarePossibleDrawRect(0.25f, new Rectangle(681, 332, 3, 4));
		particleSystem.DeclarePossibleDrawRect(0.5f, new Rectangle(684, 335, 4, 4));
		particleSystem.DeclarePossibleDrawRect(0.75f, new Rectangle(677, 337, 4, 4));
		particleSystem.DeclarePossibleDrawRect(1f, new Rectangle(683, 340, 4, 3));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = -1f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num, num);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 60f);
		particleSystem.lifetime = 2.5f;
		particleSystem.gravityMultiplier = 1f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetBlueBurstParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(20);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 2f;
		particleSystem.ClearProbabilityRamp();
		particleSystem.DeclarePossibleDrawRect(0.4f, new Rectangle(8, 450, 7, 7));
		particleSystem.DeclarePossibleDrawRect(1f, new Rectangle(0, 450, 7, 7));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = -1f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 3f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num, num);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 15f);
		particleSystem.lifetime = 2f;
		particleSystem.gravityMultiplier = 2f;
		particleSystem.velocityModifierByScale = 1.5f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetPurpleEssenceParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(512);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 1.5f;
		particleSystem.drawRect = new Rectangle(28, 430, 7, 7);
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 10f);
		particleSystem.lifetime = 2f;
		particleSystem.gravityMultiplier = 0f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetRainbowParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(512);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 1.5f;
		particleSystem.ClearProbabilityRamp();
		float num = 1f / 6f;
		float num2 = num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(28, 430, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(0, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(8, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(16, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(24, 450, 7, 7));
		num2 += num;
		particleSystem.DeclarePossibleDrawRect(num2, new Rectangle(32, 450, 7, 7));
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.incrementOfRotationPerSec = 0f;
		float num3 = -(float)Math.PI / 2f;
		particleSystem.incrementOfRotationPerSecVariance = Tuple.Create(0f - num3, num3);
		particleSystem.scaleVariance = Tuple.Create(0f, 1f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 30f);
		particleSystem.lifetime = 2.5f;
		particleSystem.gravityMultiplier = 0f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static ParticleSystem GetSmokeParticleSystem()
	{
		ParticleSystem particleSystem = new ParticleSystem(512);
		particleSystem.origin = new Vector2(0f, 0f);
		particleSystem.scale = 1f;
		particleSystem.drawRect = new Rectangle(1007, 190, 10, 10);
		particleSystem.emissionRate = 0;
		particleSystem.emissionInterval = 0.05f;
		particleSystem.emissionRateVariance = Tuple.Create(0, 0);
		particleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI * 2f);
		particleSystem.scaleVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirection = new Vector2(-1f, -1f);
		particleSystem.emissionDirectionXVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionDirectionYVariance = Tuple.Create(0f, 2f);
		particleSystem.emissionForceMagnitude = 0f;
		particleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 10f);
		particleSystem.lifetime = 1.5f;
		particleSystem.gravityMultiplier = 0f;
		particleSystem.velocityModifierByScale = 1f;
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystem.lifetime);
		return particleSystem;
	}

	public static void LoadTrailParticleSystem(ParticleSystemController _ParticleSystemController)
	{
		if (_ParticleSystemController != null)
		{
			ParticleSystem particleSystem = _ParticleSystemController.m_ParticleSystem;
			particleSystem.origin = new Vector2(0f, 0f);
			particleSystem.scale = 15f;
			particleSystem.drawRect = Game1.WHitePixelRect;
			particleSystem.lifetime = 0.25f;
			_ParticleSystemController.m_InitialEmissionRate = (particleSystem.emissionRate = 1);
			particleSystem.emissionInterval = 0.0125f;
			particleSystem.emissionRateVariance = Tuple.Create(0, 0);
			particleSystem.emissionDirection = new Vector2(1f, 0f);
			particleSystem.emissionForceMagnitude = 0f;
			particleSystem.gravityMultiplier = 0f;
			particleSystem.velocityModifierByScale = 1f;
		}
	}
}
