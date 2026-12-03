using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace SEngine.Input.Accelerometer;

public class AccelerometerCalibrator
{
	public List<Vector3> OriginReadings = new List<Vector3>();

	public Vector3 OriginOffset;

	public void UpdateOriginCallibration(Vector3 currentRotation)
	{
		OriginReadings.Add(currentRotation);
	}

	public void ResetOriginCalibrator()
	{
		OriginOffset = default(Vector3);
		OriginReadings.Clear();
	}

	public void SetOriginCalibrator(Vector3 currentReading, bool useAverage)
	{
		ResetOriginCalibrator();
		if (useAverage)
		{
			OriginOffset = new Vector3(OriginReadings.Average((Vector3 x) => x.X), OriginReadings.Average((Vector3 x) => x.Y), OriginReadings.Average((Vector3 x) => x.Z));
		}
		else
		{
			OriginOffset = currentReading;
		}
	}
}
