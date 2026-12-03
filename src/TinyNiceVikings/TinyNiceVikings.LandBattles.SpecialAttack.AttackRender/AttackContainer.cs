using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.CoreEmitterPositionManager;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class AttackContainer
{
	public bool IsActive;

	private List<Pattern_CorePair> PatternCore_Pairs;

	private BlackOutManager blackoutmanager;

	public AttackContainer()
	{
		IsActive = false;
		PatternCore_Pairs = new List<Pattern_CorePair>();
		blackoutmanager = new BlackOutManager();
	}

	public bool StartAttack(HEROSKILL heroskill, int HeroLevel)
	{
		SpecialSFXPlayer.StartAttack_PlaySound(heroskill);
		bool result = false;
		PARTICLETYPE SecondaryParticleType_ForTrail = PARTICLETYPE.None;
		PARTICLETYPE particleType = landBattlePowerUpData.GetParticleType(heroskill, out SecondaryParticleType_ForTrail);
		PartternDataPack SecondaryPatternpack = null;
		PartternDataPack attackPattern = landBattlePowerUpData.getAttackPattern(heroskill, HeroLevel, out SecondaryPatternpack);
		CorePositionInfo coreData = CorePositionData.getCoreData(heroskill, HeroLevel);
		blackoutmanager.StartNewAttackType(heroskill);
		IsActive = true;
		bool flag = false;
		for (int i = 0; i < PatternCore_Pairs.Count; i++)
		{
			if (!PatternCore_Pairs[i].IsActive && !flag)
			{
				flag = true;
				PatternCore_Pairs[i].Activate(attackPattern, particleType, SecondaryParticleType_ForTrail, SecondaryPatternpack, coreData, Game1.Rnd);
				result = true;
			}
		}
		if (!flag)
		{
			Pattern_CorePair pattern_CorePair = new Pattern_CorePair();
			pattern_CorePair.Activate(attackPattern, particleType, SecondaryParticleType_ForTrail, SecondaryPatternpack, coreData, Game1.Rnd);
			PatternCore_Pairs.Add(pattern_CorePair);
			result = true;
		}
		return result;
	}

	public bool UpdateAttackContainer(float DeltaTime)
	{
		if (IsActive)
		{
			IsActive = false;
			for (int i = 0; i < PatternCore_Pairs.Count; i++)
			{
				List<Vector2> list = PatternCore_Pairs[i].UpdatePattern_CorePair(DeltaTime, ref IsActive);
				if (list.Count > 0)
				{
					EmitNewSecondaryParticle(PatternCore_Pairs[i].patternmanager.Seondary_particletype, list);
				}
			}
			StaticAttackContainerPieces.trailcontroller.UpdateTrailController(DeltaTime, ref IsActive);
			blackoutmanager.UpdateBlackOutManager(DeltaTime, ref IsActive);
			if (!IsActive)
			{
				SpecialAttackManager.SpecialAttackJustFinished = true;
			}
		}
		return IsActive;
	}

	private void EmitNewSecondaryParticle(PARTICLETYPE SecondaryParticle, List<Vector2> SecondaryParticleSpawnPositions)
	{
		StaticAttackContainerPieces.trailcontroller.EmitNewParticle(SecondaryParticleSpawnPositions, SecondaryParticle);
	}

	public void DrawAttackContainter_BetweenEnemiesAndEnvironment(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			blackoutmanager.DrawBlackOutManager(pointspritebatch);
		}
	}

	public void DrawAttackContainer(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			StaticAttackContainerPieces.trailcontroller.DrawTrailController(pointspritebatch);
			for (int i = 0; i < PatternCore_Pairs.Count; i++)
			{
				PatternCore_Pairs[i].DrawPattern_CorePair(pointspritebatch);
			}
		}
	}
}
