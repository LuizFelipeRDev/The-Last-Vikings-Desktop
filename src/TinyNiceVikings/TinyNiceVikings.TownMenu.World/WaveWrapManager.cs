using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.NewWave;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.TownMenu.World;

internal class WaveWrapManager
{
	internal static int CurrentWave = 0;

	internal static float DistanceMultiplierBetweenWaves = 1f;

	internal static float SpawnTimeReductionMultipler = 1f;

	internal static float DamageMultiplier = 1f;

	internal static float HealthMultiplierForLandBattles = 1f;

	internal static int ExtraHealthToAddToBaseValue = 0;

	internal static float VehicleDMod;

	internal static int VehicleExtraHealth;

	internal static void SetWave(int Index)
	{
		ExtraHealthToAddToBaseValue = 0;
		DamageMultiplier = 1f;
		SpawnTimeReductionMultipler = 1f;
		CurrentWave = Index;
		DistanceMultiplierBetweenWaves = 1f + (float)CurrentWave * 0.2f;
		HealthMultiplierForLandBattles = 1f + (float)CurrentWave * 0.5f;
		if (DistanceMultiplierBetweenWaves > 3f)
		{
			DistanceMultiplierBetweenWaves = 3f;
		}
		SpawnTimeReductionMultipler -= (float)CurrentWave * 0.01f;
		if (SpawnTimeReductionMultipler < 0.4f)
		{
			SpawnTimeReductionMultipler = 0.4f;
		}
		if (CurrentWave > 0)
		{
			DamageMultiplier += (float)CurrentWave * 0.01f;
			ExtraHealthToAddToBaseValue = 30;
			if (CurrentWave > 1)
			{
				ExtraHealthToAddToBaseValue += 20;
			}
			if (CurrentWave > 2)
			{
				ExtraHealthToAddToBaseValue += 20;
			}
			if (CurrentWave > 3)
			{
				ExtraHealthToAddToBaseValue += 15;
			}
			if (CurrentWave > 4)
			{
				ExtraHealthToAddToBaseValue += (CurrentWave - 4) * 10;
			}
		}
		VehicleDMod = DamageMultiplier;
		VehicleExtraHealth = ExtraHealthToAddToBaseValue;
	}

	internal static void NewWave_Event(int Wave, int BaeseAdd, float HelthMult, float SpawnMult, float VehicleDamageMult, int VehicleHealthExtra)
	{
		if (HelthMult < 1f)
		{
			HelthMult = 1f;
		}
		if (VehicleDamageMult < 1f)
		{
			VehicleDamageMult = 1f;
		}
		if ((double)SpawnMult < 0.6)
		{
			SpawnMult = 0.6f;
		}
		DamageMultiplier = 1f;
		VehicleDMod = 1f;
		ExtraHealthToAddToBaseValue = 0;
		VehicleExtraHealth = 0;
		float num = 0f;
		float num2 = 0f;
		SpawnTimeReductionMultipler = 1f;
		for (int i = 1; i < Wave; i++)
		{
			num2 += VehicleDamageMult - 1f;
			VehicleExtraHealth += VehicleHealthExtra;
			ExtraHealthToAddToBaseValue += BaeseAdd;
			num += HelthMult - 1f;
			SpawnTimeReductionMultipler *= SpawnMult;
		}
		DamageMultiplier += num;
		VehicleDMod += num2;
	}

	internal static bool UpdateWaveWrappiny(NewWaveTransitionManager newwavedisplaymessage)
	{
		bool result = false;
		if ((float)WorldLayoutData.EnglandEnd * DistanceMultiplierBetweenWaves < inGameBoatPositionController.CurrentBoatPosition && !newwavedisplaymessage.Active)
		{
			result = true;
			newwavedisplaymessage.DoNewWave();
		}
		return result;
	}

	internal static void DoNewWaveNow(ingame_BoatManager ingameboatmanager, RevisedCameraManager revisedcameramanager, Player player)
	{
		CurrentWave++;
		SetWave(CurrentWave);
		float x = Sengine.WorldOriginandScale.X;
		revisedcameramanager.DoNewWaveNow(x);
		ingameboatmanager.ingameboatpositioncontroller.DoNewWaveNow(x);
		inGameBoatPositionController.CurrentBoatPosition -= x;
		CameraManager.HardSetCameraPosition(new Vector3(Sengine.WorldOriginandScale.X - x, Sengine.WorldOriginandScale.Y, Sengine.WorldOriginandScale.Z), IncludeInWorldOriginMovementThisFrame: true);
		player.livestats.DoNewxtWave();
	}
}
