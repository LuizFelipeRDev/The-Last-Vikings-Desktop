using System;
using Microsoft.Xna.Framework;

namespace SEngine.Input.Accelerometer;

public class Accelerometer_Simple
{
	private static readonly int numberOfSupportedHandles = 2;

	public Vector3[] currentAccelerations = new Vector3[numberOfSupportedHandles];

	public Vector3[] currentAngularVelocitys = new Vector3[numberOfSupportedHandles];

	public Vector3[] currentAngles = new Vector3[numberOfSupportedHandles];

	public Quaternion[] currentQuaternions = new Quaternion[numberOfSupportedHandles];

	public Vector3[] currentEulerAngles = new Vector3[numberOfSupportedHandles];

	public Vector3[] OffsetRotations = new Vector3[numberOfSupportedHandles];

	public Vector3[] currentRotations = new Vector3[numberOfSupportedHandles];

	public AccelerometerCalibrator accelCalib = new AccelerometerCalibrator();

	public bool isCalibrated;

	public bool isCalibrating;

	public float calibrationTime;

	public float calibrationMidTime = 1f;

	public float calibrationTimeThreshold = 2f;

	public float MaxClampRotation = 60f;

	public float TiltClampMin = -1f;

	public float TiltClampMax = 1f;

	public static readonly float TiltRestThresholdMin = -0.05f;

	public static readonly float TiltRestThresholdMax = 0.05f;

	public bool isLeft;

	public float GetOffset(float angle, ref float offset)
	{
		if (angle - offset >= 0.97f)
		{
			offset += 1f;
		}
		else if (angle - offset <= -0.97f)
		{
			offset -= 1f;
		}
		angle -= offset;
		return angle;
	}

	public float GetNormalizeRotation(float angle)
	{
		if (angle <= MaxClampRotation / 360f && angle >= (0f - MaxClampRotation) / 360f)
		{
			angle = angle / MaxClampRotation * 360f;
		}
		else if (angle > MaxClampRotation / 360f)
		{
			angle = TiltClampMax;
		}
		else if (angle < (0f - MaxClampRotation) / 360f)
		{
			angle = TiltClampMin;
		}
		if (angle > TiltRestThresholdMin && angle < TiltRestThresholdMax)
		{
			angle = 0f;
		}
		return angle;
	}

	public Vector3 Quat2Euler(Quaternion _quaternion)
	{
		return new Vector3
		{
			X = (float)Math.Asin(2f * (_quaternion.X * _quaternion.Z - _quaternion.W * _quaternion.Y)),
			Y = (float)Math.Atan2(2f * _quaternion.X * _quaternion.W + 2f * _quaternion.Y * _quaternion.Z, 1f - 2f * (_quaternion.Z * _quaternion.Z + _quaternion.W * _quaternion.W)),
			Z = (float)Math.Atan2(2f * _quaternion.X * _quaternion.Y + 2f * _quaternion.Z * _quaternion.W, 1f - 2f * (_quaternion.Y * _quaternion.Y + _quaternion.Z * _quaternion.Z))
		};
	}

	public void UpdateAccelerometer_Simple(float DeltaTime, int IndexOfThisPlayer)
	{
	}

	public void ResetCalibration()
	{
		accelCalib.ResetOriginCalibrator();
	}

	public void SetCalibration(bool useAverage)
	{
		accelCalib.SetOriginCalibrator(currentAngles[0], useAverage);
	}

	public void DisposeAccelerometer(int IndexOfPlayer)
	{
	}

	public void StartAccelerometer(int IndexOfPlayer)
	{
	}
}
