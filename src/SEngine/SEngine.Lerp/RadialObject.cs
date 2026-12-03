using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class RadialObject
{
	public Vector2 CircleOrigin;

	public float AngleInRadians;

	public float Radius;

	public Vector2 vLocation;

	public void SetUpRadialObject(Vector2 _CircleOrigin, float _AngleInRadians, float _DistanceFromOrigin)
	{
		Radius = _DistanceFromOrigin;
		CircleOrigin = _CircleOrigin;
		AngleInRadians = _AngleInRadians;
		UpdatePosition();
	}

	public void UpdatePosition()
	{
		Vector2 radianToVector = MathStuff.GetRadianToVector(AngleInRadians);
		vLocation = CircleOrigin + radianToVector * Radius;
		vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}
}
