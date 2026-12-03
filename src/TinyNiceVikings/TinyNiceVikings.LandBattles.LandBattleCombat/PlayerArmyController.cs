using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;
using TinyNiceVikings.LandBattles.LandBattleCombat.RunData;
using TinyNiceVikings.LandBattles.LandBattleCombat.WorldScroll;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.Mounts;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class PlayerArmyController
{
	public CharacterMobMovementController Playerarmy;

	public int NormalVikingsInPlayerArmy;

	private bool JumpingIntoBattle;

	private RunTimer runtimer;

	private bool IsActive;

	private bool MovingToCombatPosition;

	private static int SpreadWidthForStopping = 200;

	internal static bool PlayerArmyIsReadyForCombat;

	private bool WaveIsComplete;

	private int NewVikingsAddedToArmyThroughBattleBarSpecials;

	private bool IsSpeaking;

	private float SpeechTimer;

	private float CheckPosTimer;

	private MountManager mountsManager;

	public PlayerArmyController(Player player)
	{
		NewVikingsAddedToArmyThroughBattleBarSpecials = 0;
		MovingToCombatPosition = false;
		NormalVikingsInPlayerArmy = 0;
		if (player.playerarmy.armyinBoat == null)
		{
			player.playerarmy.armyinBoat = new Army();
		}
		player.playerarmy.armyinBoat.CheckLandBattleUnitCount(player);
		Playerarmy = new CharacterMobMovementController(ArmyPixelCharacterListGenerator.GetPlayerLandBattleArmy(player, ref NormalVikingsInPlayerArmy));
		mountsManager = new MountManager(Playerarmy.MobGuys);
		Playerarmy.SetMobPositionTarget(new Vector2(-100f, -273f * Sengine.ScreenRatioUpwardsMultiplier.Y), 100f, Instant: true);
		JumpingIntoBattle = true;
		Playerarmy.JumpToPosition(new Vector2(230f, 0f), 200f);
		IsActive = false;
		PlayerArmyIsReadyForCombat = false;
		CheckPosTimer = 3f;
	}

	public void VallidateUnitCount(AttackingGroupController playerAttackingGroupController, PlayerArmyHolder playerarmyholder)
	{
		if (playerAttackingGroupController == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < Playerarmy.MobGuys.Count; i++)
		{
			if (Playerarmy.MobGuys[i].bActive)
			{
				num++;
			}
		}
		if (num != playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.LANDBATTLE_TotalUnits_IncludingHeroes)
		{
			playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.LANDBATTLE_TotalUnits_IncludingHeroes = num;
		}
	}

	public void StartnewStageInExistingLevel()
	{
		Playerarmy.SetMobPositionTarget(new Vector2(Sengine.WorldOriginandScale.X - 300f, 0f), SpreadWidthForStopping);
		MovingToCombatPosition = false;
		Playerarmy.SetMobPositionTarget(new Vector2(-200f, 0f), 100f, Instant: true);
		JumpingIntoBattle = false;
		PlayerArmyIsReadyForCombat = false;
		StartRun();
		ResumeRun(_WaveIsComplete: false);
	}

	public void StartRun(bool IsResume = false)
	{
		runtimer = new RunTimer();
		IsActive = true;
		runtimer.StartRun(IsResume);
	}

	private void AddVikingToExistingArmy()
	{
		Character randomViking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true);
		randomViking.SetTextureToUse(AssetContainer.PeopleSheet);
		randomViking.bActive = true;
		float num = Game1.Rnd.Next(900, 1100);
		num *= 0.001f;
		randomViking.WalkSpeed = WorldCameraController.ScrollSpeed * num * 2f;
		randomViking.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, NewVikingTextGetter.GetnewVikingSpawnedIntroString(), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
		randomViking.WillWorldOffsetDraw = true;
		bool flag = false;
		for (int i = 0; i < Playerarmy.MobGuys.Count; i++)
		{
			if (!flag && Playerarmy.MobGuys[i].bActive)
			{
				flag = true;
				randomViking.vLocation.X = Playerarmy.MobGuys[i].vLocation.X - 200f;
				randomViking.TargetLocation.X = Playerarmy.MobGuys[i].TargetLocation.X + 10f;
			}
		}
		randomViking.vLocation.X = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero).X - 20f;
		IsSpeaking = true;
		SpeechTimer = 1.3f;
		Playerarmy.AddUnitToExistingMob(randomViking);
	}

	public void ResumeRun(bool _WaveIsComplete)
	{
		WaveIsComplete = _WaveIsComplete;
		StartRun(IsResume: true);
		if (!_WaveIsComplete || !LandBattleLocationManager.IsFinalSquadInFanalSubLevel)
		{
			Playerarmy.SetMobPositionTarget(new Vector2(Sengine.WorldOriginandScale.X + WorldCameraController.RunSpace, 0f), SpreadWidthForStopping);
		}
		PlayerArmyIsReadyForCombat = false;
	}

	public int GetNumberOfAliveCharacters()
	{
		int num = 0;
		for (int i = 0; i < Playerarmy.MobGuys.Count; i++)
		{
			if (Playerarmy.MobGuys[i].bActive)
			{
				num++;
			}
		}
		return num;
	}

	public void UpdatePlayerArmyController(float DeltaTime, out bool ActivateBarNow, out bool DeactivateBarNow)
	{
		ActivateBarNow = false;
		DeactivateBarNow = false;
		if (!IsActive)
		{
			return;
		}
		if (IsSpeaking)
		{
			SpeechTimer -= DeltaTime;
			if (SpeechTimer <= 0f)
			{
				DeactivateAllSpeech();
			}
		}
		else
		{
			CheckPosTimer -= DeltaTime;
			if (CheckPosTimer < 0f)
			{
				CheckPosTimer = 3f;
				ArmyPixelCharacterListGenerator.CheckRunSpeedsInLandBattle(Playerarmy.MobGuys);
			}
		}
		if (!WaveIsComplete)
		{
			DeactivateBarNow = runtimer.UpdateRunTimer(DeltaTime, out ActivateBarNow);
		}
		if (DeactivateBarNow)
		{
			Playerarmy.SetMobPositionTarget(new Vector2(Sengine.WorldOriginandScale.X + WorldCameraController.RunSpace, 0f), SpreadWidthForStopping);
			MovingToCombatPosition = true;
		}
		bool flag = Playerarmy.UpdateCharacterMobMovementController(DeltaTime, mountsManager);
		if (flag)
		{
			if (MovingToCombatPosition)
			{
				MovingToCombatPosition = false;
				PlayerArmyIsReadyForCombat = true;
				DeactivateAllSpeech();
			}
			if (JumpingIntoBattle)
			{
				JumpingIntoBattle = false;
			}
		}
		if (flag && !MovingToCombatPosition && !PlayerArmyIsReadyForCombat)
		{
			Playerarmy.SetMobPositionTarget(new Vector2(Sengine.WorldOriginandScale.X + 1000f, 0f), 200f);
		}
		if (CurrentBattleIconStatus.ExtraVikingsSpawned > NewVikingsAddedToArmyThroughBattleBarSpecials)
		{
			NewVikingsAddedToArmyThroughBattleBarSpecials++;
			AddVikingToExistingArmy();
		}
	}

	public void DeactivateAllSpeech()
	{
		if (!IsSpeaking)
		{
			return;
		}
		IsSpeaking = false;
		for (int i = 0; i < Playerarmy.MobGuys.Count; i++)
		{
			if (Playerarmy.MobGuys[i].IsSpeaking)
			{
				Playerarmy.MobGuys[i].WalkSpeed *= 0.5f;
				Playerarmy.MobGuys[i].StopTalkingAndCloseTextBox(instantClose: true);
			}
		}
	}

	public void DrawPlayerArmyController(SpriteBatch pointspritebatch)
	{
		Playerarmy.DrawCharacterMobMovementController(pointspritebatch, null, mountsManager);
	}
}
