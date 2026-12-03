using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.CoreEmitterPositionManager;

internal class Pattern_CorePair
{
	public bool IsActive;

	public PatternManager patternmanager;

	public CorePositionObject coreposition;

	public Pattern_CorePair()
	{
		patternmanager = new PatternManager();
		coreposition = new CorePositionObject();
	}

	public void Activate(PartternDataPack patternpack, PARTICLETYPE _particletype, PARTICLETYPE Seondary_particletype, PartternDataPack Secondary_patternpack, CorePositionInfo corePositioninfo, Random Rnd)
	{
		IsActive = true;
		patternmanager.ActivatePatternManager(patternpack, _particletype, Seondary_particletype, Secondary_patternpack);
		coreposition.Activate(patternmanager, corePositioninfo, Rnd);
	}

	public List<Vector2> UpdatePattern_CorePair(float DeltaTime, ref bool _IsActive)
	{
		List<Vector2> result = new List<Vector2>();
		if (IsActive)
		{
			bool _IsActive2 = false;
			coreposition.UpdateCorePositionObject(DeltaTime, ref _IsActive2);
			result = patternmanager.UpdatePatternManager(DeltaTime, coreposition.GetLocation(), ref _IsActive2);
			if (!_IsActive2)
			{
				IsActive = false;
			}
			if (IsActive)
			{
				_IsActive = true;
			}
		}
		return result;
	}

	public void DrawPattern_CorePair(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			patternmanager.DrawPatternManager(pointspritebatch);
			coreposition.DrawCorePositionObject(pointspritebatch);
		}
	}
}
