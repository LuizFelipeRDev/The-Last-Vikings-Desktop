using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Utility;

internal class UtilityFunction
{
	public static float GetAngleFromVector2(Vector2 direction)
	{
		Vector2 value = direction;
		value.Normalize();
		Vector2 value2 = new Vector2(1f, 0f);
		float num = (float)Math.Acos(Vector2.Dot(value2, value));
		if (value.Y < 0f)
		{
			num = (float)Math.PI * 2f - num;
		}
		return num;
	}

	public static bool CheckWorldSpacePositionWithinScreenSpace(Vector2 position)
	{
		Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(position);
		return vector.X <= Sengine.ReferenceScreenRes.X && vector.X >= 0f && vector.Y <= Sengine.ReferenceScreenRes.Y && vector.Y >= 0f;
	}

	public static Vector2 GetVector2FromAngle(float angle)
	{
		return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
	}

	public static float GetAngleBetweenVectors(Vector2 lhs, Vector2 rhs)
	{
		return GetAngleBetweenVectors(new Vector3(lhs.X, lhs.Y, 0f), new Vector3(rhs.X, rhs.Y, 0f));
	}

	public static float GetAngleBetweenVectors(Vector3 lhs, Vector3 rhs)
	{
		Vector3 vector = lhs;
		Vector3 vector2 = rhs;
		vector.Normalize();
		vector2.Normalize();
		return (float)Math.Acos(Vector3.Dot(vector, vector2));
	}

	public static void RotateAngle(ref float angleToBeRotated, float rotationAmount)
	{
		angleToBeRotated += rotationAmount;
		NormalizeAngle(ref angleToBeRotated);
	}

	public static void NormalizeAngle(ref float angle)
	{
		angle %= (float)Math.PI * 2f;
		if (angle < 0f)
		{
			angle = (float)Math.PI * 2f - angle;
		}
	}

	public static float AdjustAngleAccordingToScreenSize(float angle)
	{
		Vector2 vector2FromAngle = GetVector2FromAngle(angle);
		if (Sengine.ScreenRationReductionMultiplier.Y != 1f)
		{
			vector2FromAngle.Y *= Sengine.ScreenRationReductionMultiplier.Y;
		}
		else if (Sengine.ScreenRationReductionMultiplier.X != 1f)
		{
			vector2FromAngle.X *= Sengine.ScreenRationReductionMultiplier.X;
		}
		return GetAngleFromVector2(vector2FromAngle);
	}

	public static float GetAngleAccordingToScreenSizeFromVector2(Vector2 _Direction)
	{
		if (Sengine.ScreenRationReductionMultiplier.Y != 1f)
		{
			_Direction.Y *= Sengine.ScreenRationReductionMultiplier.Y;
		}
		else if (Sengine.ScreenRationReductionMultiplier.X != 1f)
		{
			_Direction.X *= Sengine.ScreenRationReductionMultiplier.X;
		}
		return GetAngleFromVector2(_Direction);
	}

	public static void SwapListElements<T>(IList<T> list, int i, int j)
	{
		T value = list[i];
		list[i] = list[j];
		list[j] = value;
	}

	public static void Swap<T>(ref T lhs, ref T rhs)
	{
		T val = lhs;
		lhs = rhs;
		rhs = val;
	}

	public static float GetRandomFloatRange(float min, float max)
	{
		return min + (float)Game1.Rnd.NextDouble() * (max - min);
	}

	public static double GetRandomDoubleRange(double min, double max)
	{
		return min + Game1.Rnd.NextDouble() * (max - min);
	}

	public static void AddFlag(ref uint currentFlag, uint flagToAdd)
	{
		currentFlag |= flagToAdd;
	}

	public static void RemoveFlag(ref uint currentFlag, uint flagToRemove)
	{
		currentFlag &= ~flagToRemove;
	}

	public static bool CheckFlagExist(uint currentFlag, uint flagToCheck)
	{
		return (currentFlag & flagToCheck) != 0;
	}

	public static Vector2 WorldOffsetSpaceToScreenSpace(Vector2 Location)
	{
		return RenderMath.TranslateWorldSpaceCustomeScaleToScreenSpace(Location, Sengine.WorldOriginandScale.Z);
	}

	public static Vector2 GetTopLeftCorner(GameObject _gameObject)
	{
		return new Vector2(GetLeftEdgeOfGameObject(_gameObject), GetTopEdgeOfGameObject(_gameObject));
	}

	public static Vector2 GetBottomRightCorner(GameObject _gameObject)
	{
		return new Vector2(GetRightEdgeOfGameObject(_gameObject), GetBottomEdgeOfGameObject(_gameObject));
	}

	public static Vector2 GetBottomRightRelative(GameObject _gameObject, float _ratioX, float _ratioY)
	{
		return GetTopLeftCorner(_gameObject) + new Vector2((float)_gameObject.DrawRect.Width * _gameObject.scale * _ratioX, (float)_gameObject.DrawRect.Height * _gameObject.scale * _ratioY * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public static Vector2 GetCenterOfGameObject(GameObject _gameObject)
	{
		return GetBottomRightRelative(_gameObject, 0.5f, 0.5f);
	}

	public static float GetTopEdgeOfGameObject(GameObject _gameObject)
	{
		return _gameObject.vLocation.Y - _gameObject.scale * _gameObject.DrawOrigin.Y * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public static float GetBottomEdgeOfGameObject(GameObject _gameObject)
	{
		return GetTopEdgeOfGameObject(_gameObject) + _gameObject.scale * (float)_gameObject.DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public static float GetLeftEdgeOfGameObject(GameObject _gameObject)
	{
		return _gameObject.vLocation.X - _gameObject.scale * _gameObject.DrawOrigin.X;
	}

	public static float GetRightEdgeOfGameObject(GameObject _gameObject)
	{
		return GetLeftEdgeOfGameObject(_gameObject) + _gameObject.scale * (float)_gameObject.DrawRect.Width;
	}

	public static bool PointVsAABB(Vector2 _p, Vector2 _topLeft, Vector2 _bottomRight)
	{
		if (_p.Y < _topLeft.Y)
		{
			return false;
		}
		if (_p.Y > _bottomRight.Y)
		{
			return false;
		}
		if (_p.X < _topLeft.X)
		{
			return false;
		}
		if (_p.X > _bottomRight.X)
		{
			return false;
		}
		return true;
	}

	public static void Shuffle<T>(IList<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = Game1.Rnd.Next(num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static Color ConvertFromRGB(uint rgb)
	{
		int r = (byte)(rgb >> 16);
		int g = (byte)(rgb << 8 >> 16);
		int b = (byte)(rgb << 16 >> 16);
		return Color.FromNonPremultiplied(r, g, b, 255);
	}

	public static int CountStringOccurrences(string text, string pattern)
	{
		int num = 0;
		int startIndex = 0;
		while ((startIndex = text.IndexOf(pattern, startIndex)) != -1)
		{
			startIndex += pattern.Length;
			num++;
		}
		return num;
	}
}
