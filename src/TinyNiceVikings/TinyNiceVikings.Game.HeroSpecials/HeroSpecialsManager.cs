using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.HeroSpecials.PositionalAttack;
using TinyNiceVikings.Game.HeroSpecials.SweepAttack;
using TinyNiceVikings.Game.HeroSpecials.TeleportEffect;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials;

internal class HeroSpecialsManager
{
	internal static bool SkillActive;

	internal static bool WaitingToTeleportToNextTown = false;

	private bool DoingTeleportEffectNow;

	internal static bool TeleportToNextTownNow = false;

	public bool BlockGame = false;

	public bool BlockGameUpdateAndHideUI;

	private TeleportEffectManager teleporteffectmanager;

	private SweepAttackManager sweepattackmanagers;

	private PositionalAttackManager positionalattackcontroller;

	private static List<HeroSkillQueuePair> heroskillswaitingtoactivate;

	public HeroSpecialsManager()
	{
		sweepattackmanagers = new SweepAttackManager();
		positionalattackcontroller = new PositionalAttackManager();
		heroskillswaitingtoactivate = new List<HeroSkillQueuePair>();
		BlockGame = false;
		BlockGameUpdateAndHideUI = false;
		SkillActive = false;
		DoingTeleportEffectNow = false;
		WaitingToTeleportToNextTown = false;
		TeleportToNextTownNow = false;
	}

	internal static void ActivateNewHeroSkill(HEROSKILL heroskill, int HeroLevel)
	{
		HeroSkillQueuePair item = new HeroSkillQueuePair(heroskill, HeroLevel);
		heroskillswaitingtoactivate.Add(item);
	}

	public void UpdateHeroSpecialsManager(Player player, float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, RevisedCameraManager revisedcameramanager)
	{
		BlockGame = false;
		if (WaitingToTeleportToNextTown && !DoingTeleportEffectNow)
		{
			SkillActive = true;
			teleporteffectmanager = new TeleportEffectManager();
			DoingTeleportEffectNow = true;
			BlockGame = true;
		}
		if (heroskillswaitingtoactivate.Count > 0)
		{
			switch (heroskillswaitingtoactivate[0].heroskill)
			{
			case HEROSKILL.MerchantSUpport_Barry__SWEEP:
				sweepattackmanagers.ActivateNewAttack(HEROSKILL.MerchantSUpport_Barry__SWEEP, heroskillswaitingtoactivate[0].HeroLevel, revisedcameramanager);
				break;
			case HEROSKILL.LightningSpecialAttack_LB:
				sweepattackmanagers.ActivateNewAttack(HEROSKILL.LightningSpecialAttack_LB, heroskillswaitingtoactivate[0].HeroLevel, revisedcameramanager);
				break;
			}
			heroskillswaitingtoactivate.RemoveAt(0);
		}
		if (SkillActive && DoingTeleportEffectNow)
		{
			BlockGame = true;
			teleporteffectmanager.UpdateTeleportEffectManager(DeltaTime, ref BlockGameUpdateAndHideUI);
		}
		sweepattackmanagers.UpdateSweepAttackManager(DeltaTime, player, projectilemanager, enemyattackmanager, ingameboatmanager, revisedcameramanager);
		positionalattackcontroller.UpdatePositionalAttackManager(DeltaTime, player, projectilemanager, enemyattackmanager, ingameboatmanager, revisedcameramanager);
	}

	public void PreDrawHeroSpecialsManager(SpriteBatch pointspritebatch)
	{
		sweepattackmanagers.DrawSweepAttackManager(pointspritebatch);
	}

	public void PostDrawHeroSpecialsManager(SpriteBatch pointspritebatch)
	{
		sweepattackmanagers.PostDrawSweepAttackManager(pointspritebatch);
	}

	public void DrawHeroSpecialsManager(SpriteBatch pointspritebatch)
	{
		positionalattackcontroller.DrawPositionalAttackManager();
		if (SkillActive && DoingTeleportEffectNow)
		{
			teleporteffectmanager.DrawTeleportEffectManager(pointspritebatch);
		}
	}
}
