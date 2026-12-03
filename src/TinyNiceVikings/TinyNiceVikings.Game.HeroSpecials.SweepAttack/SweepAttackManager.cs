using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials.SweepAttack;

internal class SweepAttackManager
{
	private static List<SweepAttackController> sweepattackcontrollers;

	public SweepAttackManager()
	{
		if (sweepattackcontrollers == null)
		{
			sweepattackcontrollers = new List<SweepAttackController>();
			return;
		}
		for (int i = 0; i < sweepattackcontrollers.Count; i++)
		{
			sweepattackcontrollers[i].Deactivate();
		}
	}

	public void ActivateNewAttack(HEROSKILL skill, int PowerLevel, RevisedCameraManager revisedcameramanager)
	{
		bool flag = false;
		for (int i = 0; i < sweepattackcontrollers.Count; i++)
		{
			if (!flag)
			{
				flag = sweepattackcontrollers[i].TryToActivate(skill, PowerLevel, revisedcameramanager);
			}
		}
		if (!flag)
		{
			sweepattackcontrollers.Add(new SweepAttackController(skill, PowerLevel, revisedcameramanager));
		}
	}

	public void UpdateSweepAttackManager(float DeltaTime, Player player, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, RevisedCameraManager revisedcameramanager)
	{
		for (int i = 0; i < sweepattackcontrollers.Count; i++)
		{
			sweepattackcontrollers[i].UpdateSweepAttackController(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager, revisedcameramanager);
		}
	}

	public void DrawSweepAttackManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < sweepattackcontrollers.Count; i++)
		{
			sweepattackcontrollers[i].DrawSweepAttackController(pointspritebatch);
		}
	}

	public void PostDrawSweepAttackManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < sweepattackcontrollers.Count; i++)
		{
			sweepattackcontrollers[i].PostDrawSweepAttackController(pointspritebatch);
		}
	}
}
