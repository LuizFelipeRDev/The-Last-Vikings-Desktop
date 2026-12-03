using SEngine;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.LandBattleCombat.WorldScroll;

internal class WorldCameraController
{
	internal static float ScrollSpeed;

	internal static float RunSpace = 100f;

	private bool CameraIStoppingForBattle;

	private bool CameraIsStartingMovingForBattle;

	private float CameraAccelerationMultiplier;

	private bool StageIsComplete;

	private float CombatStopPostion;

	public WorldCameraController()
	{
		CameraIStoppingForBattle = false;
		ScrollSpeed = 220f;
		CameraAccelerationMultiplier = 1f;
		StageIsComplete = false;
	}

	public void ResetForNextStageInExistingBattle()
	{
		StageIsComplete = false;
	}

	public void SetUpOnTutorial()
	{
		if (landBattkleTutorialManager.BlockRunTimer_ForEndlessnessForTutorial && LandBattleLocationManager.CurrentStageInLandBattle == 1)
		{
			CameraIStoppingForBattle = false;
		}
	}

	public void SetNextCombatPosition()
	{
		CameraIStoppingForBattle = true;
		CombatStopPostion = Sengine.WorldOriginandScale.X + RunSpace + 256f;
	}

	public bool ResumeRun()
	{
		if (LandBattleLocationManager.CurrentSquadIndex < LandBattleLocationManager.TotalSquadsInThisStage)
		{
			CameraAccelerationMultiplier = 0f;
			CameraIStoppingForBattle = false;
			StageIsComplete = false;
		}
		else
		{
			StageIsComplete = true;
		}
		return StageIsComplete;
	}

	public void UpdateWorldCameraController(float DeltaTime)
	{
		float num = 1f;
		if (StageIsComplete)
		{
			return;
		}
		if (CameraAccelerationMultiplier < 1f)
		{
			CameraAccelerationMultiplier += DeltaTime * 2f;
			if (CameraAccelerationMultiplier > 1f)
			{
				CameraAccelerationMultiplier = 1f;
			}
		}
		if (CameraIStoppingForBattle)
		{
			if (Sengine.WorldOriginandScale.X > CombatStopPostion)
			{
				Sengine.WorldOriginandScale.X = CombatStopPostion;
				num = 0f;
			}
			else
			{
				float num2 = CombatStopPostion - Sengine.WorldOriginandScale.X;
				if (num2 < 128f)
				{
					num = num2 / 128f;
				}
			}
		}
		Sengine.WorldOriginandScale.X += DeltaTime * ScrollSpeed * num * CameraAccelerationMultiplier;
		Sengine.TargetWorldOriginandScale.X = Sengine.WorldOriginandScale.X;
	}
}
