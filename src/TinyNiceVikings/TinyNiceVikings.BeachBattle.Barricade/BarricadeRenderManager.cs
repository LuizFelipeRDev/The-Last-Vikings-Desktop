using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BarricadeTargetGame;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeRenderManager
{
	private BarricadeObject barricade;

	private TownsFolk townfolk;

	internal static bool BarricadeIsActive;

	internal static bool BarricadeAttacksAreComplete;

	internal static bool EffectAreComplete;

	private BarricadeLifeRemainingCounter barricadelifcounter;

	private BarricadeHealthBar barricadehealthbar;

	private BarricadeAttackController barricadeattackcontroller;

	private BarricadeDestructionSystem destructionsystem;

	private BarricadeStatusMessageHandler barricadeStatusMessage;

	private TownName townname;

	private bool AttackHasStarted;

	private BarricadeTargetGameManager barrcadetapgame;

	private int Wave;

	public BarricadeRenderManager(TownName _town, int _Wave, Player player, bool treasuretrackeractive, List<CharacterRunThenJumpController> runAndJumpControllers)
	{
		AttackHasStarted = false;
		townname = _town;
		Wave = _Wave;
		if (FlagSettings.EnableBarricade)
		{
			destructionsystem = new BarricadeDestructionSystem();
			if (FlagSettings.UsenewTapBarricadeMode)
			{
				barricadehealthbar = new BarricadeHealthBar(player, townname, Wave);
				BarricadeIsActive = barricadehealthbar.Health > 0;
			}
			else
			{
				barricadelifcounter = new BarricadeLifeRemainingCounter(player, townname, Wave);
				BarricadeIsActive = barricadelifcounter.NumberOfLivesLeftOnBarricade > 0;
			}
			if (BarricadeIsActive)
			{
				barricadeattackcontroller = new BarricadeAttackController();
				barricade = new BarricadeObject();
			}
			townfolk = new TownsFolk(townname, Wave, player, treasuretrackeractive);
			EffectAreComplete = false;
			BarricadeAttacksAreComplete = true;
			barricadeStatusMessage = new BarricadeStatusMessageHandler();
		}
		else
		{
			townfolk = new TownsFolk(townname, Wave, player, treasuretrackeractive);
			BarricadeIsActive = false;
			BarricadeAttacksAreComplete = true;
		}
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].BarricadeHealthRemaining > 0)
		{
			barrcadetapgame = new BarricadeTargetGameManager(runAndJumpControllers, barricade, player);
		}
	}

	/// <summary>
	/// True when the raid that is running broke the barricade it found standing.
	/// Barricade health never regenerates, so this only happens the first time a
	/// city's barricade is broken.
	/// </summary>
	internal static bool BarricadeWasBrokenThisRaid()
	{
		return BarricadeIsActive && BarricadeLifeRemainingCounter.BarricadeHealth <= 0;
	}

	internal static void CheckComplete(ref bool EffectsAreComplete_CanMoveOnToNextStageOfBattle)
	{
		if (EffectsAreComplete_CanMoveOnToNextStageOfBattle)
		{
			EffectAreComplete = true;
		}
		if (BarricadeAttacksAreComplete && EffectAreComplete)
		{
			EffectsAreComplete_CanMoveOnToNextStageOfBattle = true;
		}
		else
		{
			EffectsAreComplete_CanMoveOnToNextStageOfBattle = false;
		}
	}

	public void StartAttack(List<CharacterRunThenJumpController> runAndJumpControllers, Player player)
	{
		AttackHasStarted = true;
		barricadeattackcontroller.StartBarricadeAttackController(runAndJumpControllers, player);
		BarricadeAttacksAreComplete = false;
	}

	public void UpdateBarricadeRenderManager(float DeltaTime, List<CharacterRunThenJumpController> runAndJumpControllers, Player player)
	{
		bool flag = townfolk.UpdateTownsFolk(DeltaTime);
		if (BarricadeIsActive)
		{
			if (flag)
			{
				barricade.CloseGate();
			}
			if (barricadeattackcontroller != null && AttackHasStarted)
			{
				bool firedAtBarricade = false;
				bool Miss = false;
				int DamageDoneForNewMode = 0;
				if (FlagSettings.UsenewTapBarricadeMode && barrcadetapgame != null)
				{
					firedAtBarricade = barrcadetapgame.UpdateBarricadeTargetGameManager(DeltaTime, player, out Miss, out DamageDoneForNewMode);
				}
				bool BarricadeWasHit = false;
				barricadeattackcontroller.UpdateBarricadeAttackController(DeltaTime, runAndJumpControllers, out BarricadeWasHit, out var HitLocation, out var AllAttacksComplete, firedAtBarricade, Miss);
				if (BarricadeWasHit)
				{
					if (FlagSettings.UsenewTapBarricadeMode)
					{
						barricadehealthbar.HitBarricadeBar(player);
					}
					else
					{
						barricadelifcounter.HitBarricade();
					}
					barricade.HitBarricade();
					destructionsystem.HitBarricade(HitLocation);
					if (BarricadeLifeRemainingCounter.BarricadeHealth <= 0)
					{
						if (FlagSettings.UsenewTapBarricadeMode && barrcadetapgame != null)
						{
							barrcadetapgame.BarricadeWasDestroyed();
						}
						destructionsystem.DestroyBarricade();
						barricade.DestroyBarricade();
						barricadeStatusMessage.ActivateDestroyedMessage(BarricadeLifeRemainingCounter.BarricadeHealth, townname, Wave);
					}
				}
				if (AllAttacksComplete)
				{
					barricadeStatusMessage.ActivateAllAttacksComplete(BarricadeLifeRemainingCounter.BarricadeHealth, townname, Wave);
				}
				if (FlagSettings.UsenewTapBarricadeMode)
				{
					barricadehealthbar.UpdateBarricadeHealthBar(DeltaTime);
				}
				else
				{
					barricadelifcounter.UpdateNumerOfLivesLeftOnBarricade(DeltaTime);
				}
				barricadehealthbar.UpdateBarricadeHealthBar(DeltaTime);
				barricadeStatusMessage.UpdateBarricadeStatusMessageHandler(DeltaTime, player);
			}
			bool GateJustClosed = false;
			barricade.UpdateBarricadeObject(DeltaTime, out GateJustClosed);
			if (GateJustClosed && FlagSettings.UsenewTapBarricadeMode)
			{
				barrcadetapgame.StartGame();
				barricadehealthbar.GameSTart();
			}
		}
		if (FlagSettings.EnableBarricade)
		{
			destructionsystem.UpdateBarricadeDestructionSystem(DeltaTime);
		}
	}

	public void DrawBarricadeRenderManager(SpriteBatch pointspritebatch)
	{
		townfolk.DrawTownsFolk(pointspritebatch);
		if (BarricadeIsActive)
		{
			if (barricadeattackcontroller != null)
			{
				barricadeattackcontroller.DrawBarricadeAttackController(pointspritebatch);
			}
			barricade.DrawBarricadeObject(pointspritebatch);
			if (FlagSettings.UsenewTapBarricadeMode)
			{
				barricadehealthbar.DrawBarricadeHealthBar(pointspritebatch);
			}
			else
			{
				barricadelifcounter.DrawNumerOfLivesLeftOnBarricade(pointspritebatch);
			}
		}
		if (FlagSettings.EnableBarricade)
		{
			destructionsystem.DrawBarricadeDestructionSystem(pointspritebatch);
			barricadeStatusMessage.DrawBarricadeStatusMessageHandler(pointspritebatch);
		}
	}

	public void PostDrawBarricadeRenderManager(SpriteBatch pointspritebatch)
	{
		if (barrcadetapgame != null && AttackHasStarted)
		{
			barrcadetapgame.DrawBarricadeTargetGameManager(pointspritebatch);
		}
	}
}
