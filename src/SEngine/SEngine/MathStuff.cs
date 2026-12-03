using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class MathStuff
{
	private static Vector2 _TopLeft;

	private static Vector2 _TopRight;

	private static Vector2 _BottomRight;

	private static Vector2 _BottomLeft;

	public static bool CheckPointCollisionFromDrawOrigin(Vector2 DrawOrigin, Vector2 Location, float scale, float Width, float Height, Vector2 TouchPoint, bool UseAspecInPortrait = false)
	{
		Vector2 vector = new Vector2(Width, Height);
		vector *= 0.5f;
		DrawOrigin = vector - DrawOrigin;
		if (UseAspecInPortrait && !Orientation.IsLandscape)
		{
			DrawOrigin.Y *= Sengine.ScreenRationReductionMultiplier.Y;
			Location += DrawOrigin * scale;
			return CheckPointCollision(CollisionFromCentre: true, Location, scale, Width, Height * Sengine.ScreenRationReductionMultiplier.Y, TouchPoint);
		}
		Location += DrawOrigin * scale;
		return CheckPointCollision(CollisionFromCentre: true, Location, scale, Width, Height * Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y, TouchPoint);
	}

	public static bool CheckPointCollision_vScale_Pixel(bool CollisionFromCentre, Vector2 Location, float Width, float Height, Vector2 TouchPoint)
	{
		float num = 1f;
		bool result = true;
		if (!CollisionFromCentre)
		{
			Location.X += Width * num * 0.5f;
			Location.Y += Height * num * 0.5f;
		}
		if (TouchPoint.X <= Location.X - Width * num / 2f || TouchPoint.X >= Location.X + Width * num / 2f)
		{
			result = false;
		}
		else if (TouchPoint.Y <= Location.Y - Height * num / 2f || TouchPoint.Y >= Location.Y + Height * num / 2f)
		{
			result = false;
		}
		return result;
	}

	public static float GetCircleCircumnference(float Radius)
	{
		return (float)((double)(2f * Radius) * Math.PI);
	}

	public static bool CheckPointCollisionAspectCorrect(bool CollisionFromCentre, Vector2 Location, float scale, float Width, float Height, Vector2 TouchPoint)
	{
		if (Orientation.IsLandscape)
		{
			return CheckPointCollision(CollisionFromCentre, Location, scale, Width, Height * Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y, TouchPoint);
		}
		return CheckPointCollision(CollisionFromCentre, Location, scale, Width, Height * Sengine.ScreenRationReductionMultiplier.Y, TouchPoint);
	}

	public static void GetPointingOffScreen(Vector2 Position, out bool WasOffScreen, out Vector2 ScreenEdge, out float Rotation, float BufferForDraingArrow, bool PointCardinal = false, bool OffScreenToScreen_SmoothTransition = false)
	{
		Rotation = 0f;
		ScreenEdge = Vector2.Zero;
		WasOffScreen = false;
		bool flag = false;
		float num = 0f;
		if (OffScreenToScreen_SmoothTransition)
		{
			num = BufferForDraingArrow;
		}
		if (Position.X > 1024f - num)
		{
			ScreenEdge = new Vector2(1024f - num, Position.Y);
			WasOffScreen = true;
			flag = true;
		}
		else if (Position.X < 0f + num)
		{
			ScreenEdge = new Vector2(0f + num, Position.Y);
			WasOffScreen = true;
			flag = true;
		}
		else if (Position.Y > 768f - num)
		{
			WasOffScreen = true;
			ScreenEdge = new Vector2(Position.X, 768f - num);
		}
		else if (Position.Y < 0f + num)
		{
			WasOffScreen = true;
			ScreenEdge = new Vector2(Position.X, 0f + num);
		}
		if (!WasOffScreen)
		{
			return;
		}
		ScreenEdge.X = MathHelper.Clamp(ScreenEdge.X, 0f, 1024f);
		ScreenEdge.Y = MathHelper.Clamp(ScreenEdge.Y, 0f, 768f);
		Vector2 vector = Sengine.ReferenceScreenRes * 0.5f - ScreenEdge;
		if (PointCardinal)
		{
			if (flag)
			{
				if (Position.Y >= 0f && Position.Y <= 768f)
				{
					if (ScreenEdge.X > 10f)
					{
						Rotation = 0f;
					}
					else
					{
						Rotation = (float)Math.PI;
					}
				}
				else if (Position.Y < 10f)
				{
					if (ScreenEdge.X > 10f)
					{
						Rotation = GetVectorToRadians(new Vector2(Position.X - 1024f, Position.Y)) - (float)Math.PI / 2f;
					}
					else
					{
						Rotation = GetVectorToRadians(new Vector2(Position.X * -1f, Position.Y * -1f)) + (float)Math.PI / 2f;
					}
				}
				else if (ScreenEdge.X > 10f)
				{
					Rotation = GetVectorToRadians(new Vector2(Position.X - 1024f, Position.Y - 768f)) - (float)Math.PI / 2f;
				}
				else
				{
					Rotation = GetVectorToRadians(new Vector2(Position.X * -1f, (Position.Y - 768f) * -1f)) + (float)Math.PI / 2f;
				}
			}
			else if (Position.X >= 0f && Position.X <= 1024f)
			{
				if (Position.Y < 0f)
				{
					Rotation = -(float)Math.PI / 2f;
				}
				else
				{
					Rotation = (float)Math.PI / 2f;
				}
			}
		}
		else
		{
			Rotation = GetVectorToRadians(vector);
			Rotation += (float)Math.PI / 2f;
		}
		vector.Normalize();
		if (!OffScreenToScreen_SmoothTransition)
		{
			ScreenEdge += vector * BufferForDraingArrow;
		}
		else if (ScreenEdge.Y < BufferForDraingArrow)
		{
			ScreenEdge.Y = BufferForDraingArrow;
		}
		else if (ScreenEdge.Y > 768f - BufferForDraingArrow)
		{
			ScreenEdge.Y = 768f - BufferForDraingArrow;
		}
	}

	public static bool CheckPointCollision(bool CollisionFromCentre, Vector2 Location, float scale, float Width, float Height, Vector2 TouchPoint)
	{
		bool result = true;
		if (!CollisionFromCentre)
		{
			Location.X += Width * scale * 0.5f;
			Location.Y += Height * scale * 0.5f;
		}
		if (TouchPoint.X <= Location.X - Width * scale / 2f || TouchPoint.X >= Location.X + Width * scale / 2f)
		{
			result = false;
		}
		else if (TouchPoint.Y <= Location.Y - Height * scale / 2f || TouchPoint.Y >= Location.Y + Height * scale / 2f)
		{
			result = false;
		}
		return result;
	}

	public static Vector3 GetRandomVector3(Vector3 vector_Min, Vector3 vector_Max, Random Random)
	{
		Vector3 result = vector_Min;
		if (vector_Min != vector_Max)
		{
			result = new Vector3(getRandomFloat(vector_Min.X, vector_Max.X, Random), getRandomFloat(vector_Min.Y, vector_Max.Y, Random), getRandomFloat(vector_Min.Z, vector_Max.Z, Random));
		}
		return result;
	}

	public static Vector2 GetRandomVector2(Vector2 vector_Min, Vector2 vector_Max, Random Random)
	{
		Vector2 result = vector_Min;
		if (vector_Min != vector_Max)
		{
			result = new Vector2(getRandomFloat(vector_Min.X, vector_Max.X, Random), getRandomFloat(vector_Min.Y, vector_Max.Y, Random));
		}
		return result;
	}

	public static float ClampRadians_WillLosePrecision(float Radians)
	{
		if (Radians < 0f || (double)Radians > Math.PI * 2.0)
		{
			int num = (int)Radians * 10000;
			int num2 = 62831;
			num %= num2;
			Radians = (float)num * 0.0001f;
			return Radians;
		}
		return Radians;
	}

	public static Vector3 BlendVector3(Vector3 Source, Vector3 Target, float Percent)
	{
		return Source + (Target - Source) * Percent;
	}

	public static float getRandomFloat(float Min, float Max)
	{
		return getRandomFloat(Min, Max, Game1.Rnd);
	}

	public static float getRandomFloat(float Min, float Max, Random Rnd)
	{
		Min *= 1000f;
		Max *= 1000f;
		return (float)Rnd.Next((int)Min, (int)Max) * 0.001f;
	}

	public static float GetRandomRadian_From360Degrees(Random Rnd)
	{
		float num = Rnd.Next(0, 6283);
		return num * 0.001f;
	}

	public static Vector2 GetPointOffsetFromAngle(float AngleInRadians, float LengthAwayForPoint)
	{
		Vector2 vector = new Vector2(0f, 0f);
		Vector2 result = new Vector2(0f, 0f);
		result.Y = vector.Y + (float)((double)LengthAwayForPoint * Math.Sin(AngleInRadians));
		result.X = vector.X + (float)((double)LengthAwayForPoint * Math.Cos(AngleInRadians));
		return result;
	}

	public static int ClampInt(int Value, int Min, int Max)
	{
		if (Value < Min)
		{
			Value = Min;
		}
		else if (Value > Max)
		{
			Value = Max;
		}
		return Value;
	}

	public static int MaxInt(int Valuea, int Valueb)
	{
		if (Valuea > Valueb)
		{
			return Valuea;
		}
		return Valueb;
	}

	public static int MinInt(int Valuea, int Valueb)
	{
		if (Valuea < Valueb)
		{
			return Valuea;
		}
		return Valueb;
	}

	public static bool CheckRectangleCollision(Vector2 TopLeftRect1, Vector2 BottomRightRect1, Vector2 TopLeftRec2, Vector2 BottomRightRec2)
	{
		bool result = true;
		if (TopLeftRec2.X > BottomRightRect1.X)
		{
			result = false;
		}
		else if (TopLeftRec2.Y > BottomRightRect1.Y)
		{
			result = false;
		}
		else if (BottomRightRec2.X < TopLeftRect1.X)
		{
			result = false;
		}
		else if (BottomRightRec2.Y < TopLeftRect1.Y)
		{
			result = false;
		}
		return result;
	}

	public static Vector2 GetRadianToVector(float AngleInRadians)
	{
		return new Vector2((float)Math.Cos(AngleInRadians), (float)Math.Sin(AngleInRadians));
	}

	public static float GetVectorToRadiansRightIsZero(Vector2 DirectionalVector)
	{
		return GetVectorToRadians(DirectionalVector) - 1.5708f;
	}

	public static float GetVectorToRadians(Vector2 DirectionalVector)
	{
		return (float)Math.Atan2(DirectionalVector.X, 0f - DirectionalVector.Y);
	}

	public static float GetDegreesToRadians(float Angle)
	{
		return (float)(Math.PI * (double)Angle / 180.0);
	}

	public static float GetRadiansToDegrees(float Angle, bool ZeroToThreeSixty = false)
	{
		if (ZeroToThreeSixty)
		{
			Angle *= 57.29578f;
			if (Angle > 360f)
			{
				return Angle % 360f;
			}
			if (Angle < 0f)
			{
				Angle %= 360f;
				Angle = 360f + Angle;
			}
			return Angle;
		}
		return Angle * 57.29578f;
	}

	public static float GetCollisionPointBetweenTwoApproachingTrains(float PositionOfObjectOnLeft, float PositionOfObjectOnRight, float LeftSpeed, float RightSpeed)
	{
		float num = PositionOfObjectOnRight - PositionOfObjectOnLeft;
		float num2 = num / (LeftSpeed + RightSpeed);
		num2 *= LeftSpeed;
		return num2 + PositionOfObjectOnLeft;
	}

	public static int GetCollisionPointBetweenTwoApproachingTrains_int(int PositionOfObjectOnLeft, int PositionOfObjectOnRight, int LeftSpeed, int RightSpeed)
	{
		int num = PositionOfObjectOnRight - PositionOfObjectOnLeft;
		float num2 = (float)num / (float)(LeftSpeed + RightSpeed);
		num2 *= (float)LeftSpeed;
		return (int)Math.Round(num2) + PositionOfObjectOnLeft;
	}

	public static bool LineIntersectsWithGameObject(Vector2 LineStartPoint, Vector2 LineEndPoint, GameObject gamobject, out Vector2 IntersectionPoint, bool UseUpwardsRatioMultiplier = true)
	{
		_BottomRight.X = gamobject.vLocation.X + ((float)gamobject.DrawRect.Width - gamobject.DrawOrigin.X) * gamobject.scale;
		_TopLeft.X = gamobject.vLocation.X - gamobject.DrawOrigin.X * gamobject.scale;
		_BottomRight.Y = gamobject.vLocation.Y + ((float)gamobject.DrawRect.Height - gamobject.DrawOrigin.Y) * gamobject.scale;
		_TopLeft.Y = gamobject.vLocation.Y - gamobject.DrawOrigin.Y * gamobject.scale;
		_BottomLeft.X = _TopLeft.X;
		_BottomLeft.Y = _BottomRight.Y;
		_TopRight.Y = _TopLeft.Y;
		_TopRight.X = _BottomRight.X;
		return LineIntersectsWithRectangle(LineStartPoint, LineEndPoint, _TopLeft, _TopRight, _BottomLeft, _BottomRight, out IntersectionPoint);
	}

	public static bool LineIntersectsWithRectangle(Vector2 LineStartPoint, Vector2 LineEndPoint, Vector2 TopLeft, Vector2 TopRight, Vector2 BottomLeft, Vector2 BottomRight, out Vector2 IntersectionPoint)
	{
		IntersectionPoint = Vector2.Zero;
		if (LineStartPoint.X > TopLeft.X && LineStartPoint.X < TopRight.X && LineStartPoint.Y < BottomLeft.Y && LineStartPoint.Y > TopLeft.Y && LineEndPoint.X > TopLeft.X && LineEndPoint.X < TopRight.X && LineEndPoint.Y < BottomLeft.Y && LineEndPoint.Y > TopLeft.Y)
		{
			IntersectionPoint = LineStartPoint;
			return true;
		}
		Vector2 intersection;
		bool flag = IntersectLineWithLine(LineStartPoint, LineEndPoint, TopLeft, TopRight, out intersection);
		Vector2 intersection2;
		bool flag2 = IntersectLineWithLine(LineStartPoint, LineEndPoint, TopLeft, BottomLeft, out intersection2);
		Vector2 intersection3;
		bool flag3 = IntersectLineWithLine(LineStartPoint, LineEndPoint, TopRight, BottomRight, out intersection3);
		Vector2 intersection4;
		bool flag4 = IntersectLineWithLine(LineStartPoint, LineEndPoint, BottomLeft, BottomRight, out intersection4);
		float num = -1f;
		float num2 = -1f;
		float num3 = -1f;
		float num4 = -1f;
		if (flag || flag2 || flag3 || flag4)
		{
			int num5 = -1;
			float num6 = -1f;
			if (flag)
			{
				num = Math.Abs((LineStartPoint - intersection).Length());
				num5 = 1;
				num6 = num;
			}
			if (flag2)
			{
				num2 = Math.Abs((LineStartPoint - intersection2).Length());
				if (num6 >= 0f)
				{
					if (num2 < num6)
					{
						num5 = 2;
						num6 = num2;
					}
				}
				else
				{
					num5 = 2;
					num6 = num2;
				}
			}
			if (flag3)
			{
				num3 = Math.Abs((LineStartPoint - intersection3).Length());
				if (num6 >= 0f)
				{
					if (num3 < num6)
					{
						num5 = 3;
						num6 = num3;
					}
				}
				else
				{
					num5 = 3;
					num6 = num3;
				}
			}
			if (flag4)
			{
				num4 = Math.Abs((LineStartPoint - intersection4).Length());
				if (num6 >= 0f)
				{
					if (num4 < num6)
					{
						num5 = 4;
						num6 = num4;
					}
				}
				else
				{
					num5 = 4;
					num6 = num4;
				}
			}
			switch (num5)
			{
			case 1:
				IntersectionPoint = intersection;
				return true;
			case 2:
				IntersectionPoint = intersection2;
				return true;
			case 3:
				IntersectionPoint = intersection3;
				return true;
			case 4:
				IntersectionPoint = intersection4;
				return true;
			}
		}
		return false;
	}

	public static bool IntersectLineWithRectangle(Vector2 LineStartPoint, Vector2 LineEnd, Vector2 Line2Start, Vector2 Line2End, out Vector2 intersection)
	{
		intersection = Vector2.Zero;
		Vector2 vector = LineEnd - LineStartPoint;
		Vector2 vector2 = Line2End - Line2Start;
		float num = vector.X * vector2.Y - vector.Y * vector2.X;
		if (num == 0f)
		{
			return false;
		}
		Vector2 vector3 = Line2Start - LineStartPoint;
		float num2 = (vector3.X * vector2.Y - vector3.Y * vector2.X) / num;
		if (num2 < 0f || num2 > 1f)
		{
			return false;
		}
		float num3 = (vector3.X * vector.Y - vector3.Y * vector.X) / num;
		if (num3 < 0f || num3 > 1f)
		{
			return false;
		}
		intersection = LineStartPoint + num2 * vector;
		return true;
	}

	public static bool IntersectLineWithLine(Vector2 LineStartPoint, Vector2 LineEnd, Vector2 Line2Start, Vector2 Line2End, out Vector2 intersection)
	{
		intersection = Vector2.Zero;
		Vector2 vector = LineEnd - LineStartPoint;
		Vector2 vector2 = Line2End - Line2Start;
		float num = vector.X * vector2.Y - vector.Y * vector2.X;
		if (num == 0f)
		{
			return false;
		}
		Vector2 vector3 = Line2Start - LineStartPoint;
		float num2 = (vector3.X * vector2.Y - vector3.Y * vector2.X) / num;
		if (num2 < 0f || num2 > 1f)
		{
			return false;
		}
		float num3 = (vector3.X * vector.Y - vector3.Y * vector.X) / num;
		if (num3 < 0f || num3 > 1f)
		{
			return false;
		}
		intersection = LineStartPoint + num2 * vector;
		return true;
	}

	public static Vector2 LineToSurfaceCollision(Vector2 point, Vector2 dir, float coordinate, out bool DidIntersect, bool IsGroundNotWall = true)
	{
		DidIntersect = true;
		if (IsGroundNotWall)
		{
			if (dir.Y == 0f)
			{
				DidIntersect = false;
				return Vector2.Zero;
			}
			float x = point.X + (coordinate - point.Y) / dir.Y * dir.X;
			return new Vector2(x, coordinate);
		}
		if (dir.X == 0f)
		{
			DidIntersect = false;
			return Vector2.Zero;
		}
		float y = point.Y + (coordinate - point.X) / dir.X * dir.Y;
		return new Vector2(coordinate, y);
	}
}
