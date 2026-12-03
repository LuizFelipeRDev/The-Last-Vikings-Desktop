using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials.SweepAttack;

internal class SweepAttackData
{
	internal static HeroSpacial_AttackData GetHeroSkillAttackData(HEROSKILL heroskill, int Level)
	{
		HeroSpacial_AttackData heroSpacial_AttackData = new HeroSpacial_AttackData();
		switch (heroskill)
		{
		case HEROSKILL.MerchantSUpport_Barry__SWEEP:
			heroSpacial_AttackData.SetUpForSweep(1400f, 1400f, _AutoFire: true, 0.7f - 0.1f * (float)Level, -1, (Level + 1) * 2);
			heroSpacial_AttackData.TimeBetweenHits = 0f;
			heroSpacial_AttackData.DamagePerEnemy = -1f;
			heroSpacial_AttackData.MaxHits = 1f;
			heroSpacial_AttackData.FireOrigin = new Vector2(-100f, -350f);
			heroSpacial_AttackData.HoldXPos = 100f;
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			heroSpacial_AttackData.SetUpForSweep(3000f, 3000f, _AutoFire: true, 0.08f, -1, (float)(Level + 1) * 0.5f);
			heroSpacial_AttackData.TimeBetweenHits = 0f;
			heroSpacial_AttackData.DamagePerEnemy = 40 * (1 + Level);
			heroSpacial_AttackData.MaxHits = 1f;
			heroSpacial_AttackData.FireOrigin = new Vector2(0f, -300f);
			heroSpacial_AttackData.HoldXPos = 400f;
			CameraShake.BeginCameraShake(Game1.Rnd, 2f);
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Generic_EnemyProjectileHitBoat);
			break;
		}
		return heroSpacial_AttackData;
	}
}
