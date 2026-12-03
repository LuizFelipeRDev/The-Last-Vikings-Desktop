using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public static class CameraShake
{
	private static float Earthquakemultiplier;

	private static float EarthQuakeXTime;

	private static float EarthQuakeYTime;

	private static float EarthQuakeXSpeed;

	private static float EarthQuakeYSpeed;

	private static float EarthQuakeXMultiplier;

	private static float EarthQuakeYMultiplier;

	public static Vector2 CameraShakeOffset;

	private static float OscillationSpeedMultiplier;

	private static float TimeLength;

	private static float StartingTimeLength;

	private static bool UseTimeLength;

	public static float OscillateWithSin(float time, float speed)
	{
		float num = 0f;
		return (float)Math.Sin(time * 2f * 3.14159f * speed);
	}

	private static void StartCameraShake(ref float EarthQuakeTime, ref float EarthQuakeSPeed, ref float EarthQuakeMultiplier, Random Rnd)
	{
		EarthQuakeTime = (float)Rnd.Next(0, 100) / 100f;
		EarthQuakeSPeed = (float)Rnd.Next(800, 1200) / 100f;
	}

	public static void BeginTimeBasedCameraShake(Random Rnd, float Scale = 1f, float TimeForQuake = 1f, bool Vertical = true, bool Lateral = true, float SpeedMultiplier = 1f, bool UseNewTimeModifier = false)
	{
		TimeLength = TimeForQuake;
		StartingTimeLength = TimeForQuake;
		BeginCameraShake(Rnd, Scale, 1f, Vertical, Lateral, SpeedMultiplier);
		UseTimeLength = true;
	}

	public static void StopCameraShake()
	{
		TimeLength = 0f;
		Earthquakemultiplier = 0f;
		CameraShakeOffset = Vector2.Zero;
	}

	public static void BeginCameraShake(Random Rnd, float Scale = 1f, float LengthMultiplier = 1f, bool Vertical = true, bool Lateral = true, float SpeedMultiplier = 1f)
	{
		StartCameraShake(ref EarthQuakeXTime, ref EarthQuakeXSpeed, ref EarthQuakeXMultiplier, Rnd);
		StartCameraShake(ref EarthQuakeYTime, ref EarthQuakeYSpeed, ref EarthQuakeYMultiplier, Rnd);
		Earthquakemultiplier = (float)Rnd.Next(50, 100) / 100f;
		Earthquakemultiplier *= Scale;
		EarthQuakeXTime *= LengthMultiplier;
		EarthQuakeYTime *= LengthMultiplier;
		OscillationSpeedMultiplier = SpeedMultiplier;
		UseTimeLength = false;
		if (LengthMultiplier == 0f)
		{
			CameraShakeOffset = Vector2.Zero;
		}
	}

	public static void UpdateCameraShake(float DeltaTime)
	{
		float num = 1f;
		if (UseTimeLength)
		{
			TimeLength -= DeltaTime;
			num = ((!(TimeLength > 0f)) ? 0f : (TimeLength / StartingTimeLength));
		}
		if (Earthquakemultiplier * num > 0f)
		{
			if (!UseTimeLength)
			{
				Earthquakemultiplier -= DeltaTime;
			}
			Earthquakemultiplier = Math.Max(Earthquakemultiplier, 0f);
			EarthQuakeXTime += DeltaTime * OscillationSpeedMultiplier;
			EarthQuakeYTime += DeltaTime * OscillationSpeedMultiplier;
			float x = OscillateWithSin(EarthQuakeXTime, EarthQuakeXSpeed);
			float y = OscillateWithSin(EarthQuakeXTime, EarthQuakeYSpeed);
			Vector2 cameraShakeOffset = new Vector2(x, y);
			cameraShakeOffset *= Earthquakemultiplier * (Game1.ScreenResolution.X / 100f) * num;
			CameraShakeOffset = cameraShakeOffset;
		}
	}
}
