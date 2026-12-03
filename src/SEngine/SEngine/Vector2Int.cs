using SEngine.Buttons;

namespace SEngine;

public class Vector2Int
{
	public int X;

	public int Y;

	public Vector2Int()
	{
		X = 0;
		Y = 0;
	}

	public Vector2Int(int _X, int _Y)
	{
		X = _X;
		Y = _Y;
	}

	public Vector2Int(float _X, float _Y)
	{
		X = (int)_X;
		Y = (int)_Y;
	}

	public Vector2Int(Vector2Int DeepCopyThis)
	{
		X = DeepCopyThis.X;
		Y = DeepCopyThis.Y;
	}

	public void Copy(Vector2Int CopyThs)
	{
		X = CopyThs.X;
		Y = CopyThs.Y;
	}

	public int LengthSquaredInt(Vector2Int OtherVec)
	{
		int num = X - OtherVec.X;
		int num2 = Y - OtherVec.Y;
		if (num < 0)
		{
			num *= -1;
		}
		if (num2 < 0)
		{
			num2 *= -1;
		}
		return num2 * num2 + num * num;
	}

	public static Vector2Int operator +(Vector2Int v1, Vector2Int v2)
	{
		return new Vector2Int(v1.X + v2.X, v1.Y + v2.Y);
	}

	public static Vector2Int operator -(Vector2Int v1, Vector2Int v2)
	{
		return new Vector2Int(v1.X - v2.X, v1.Y - v2.Y);
	}

	public static Vector2Int operator *(Vector2Int v1, Vector2Int v2)
	{
		return new Vector2Int(v1.X * v2.X, v1.Y * v2.Y);
	}

	public static Vector2Int operator *(Vector2Int v1, int MultiplyByThis)
	{
		return new Vector2Int(v1.X * MultiplyByThis, v1.Y * MultiplyByThis);
	}

	public bool CompareMatches(Vector2Int othervector)
	{
		if (othervector.X == X)
		{
			return othervector.Y == Y;
		}
		return false;
	}

	public Vector2Int Multiply(int MultiplierValue)
	{
		return new Vector2Int(X * MultiplierValue, Y * MultiplierValue);
	}

	public Vector2Int Divide(int MultiplierValue)
	{
		return new Vector2Int(X / MultiplierValue, Y / MultiplierValue);
	}

	public bool ThisIsNextToThis(Vector2Int OtherLocation)
	{
		if (OtherLocation.X == X && (OtherLocation.Y == Y + 1 || OtherLocation.Y == Y - 1))
		{
			return true;
		}
		if (OtherLocation.Y == Y && (OtherLocation.X == X + 1 || OtherLocation.X == X - 1))
		{
			return true;
		}
		return false;
	}

	public Vector2Int Add(int _X, int _Y)
	{
		return new Vector2Int(X + _X, Y + _Y);
	}

	public void OffsetDirection(DirectionPressed DirectionPressed)
	{
		switch (DirectionPressed)
		{
		case DirectionPressed.Up:
			Y--;
			break;
		case DirectionPressed.Left:
			X--;
			break;
		case DirectionPressed.Down:
			Y++;
			break;
		case DirectionPressed.Right:
			X++;
			break;
		case DirectionPressed.NorthEast:
			Y--;
			X++;
			break;
		case DirectionPressed.NorthWest:
			Y--;
			X--;
			break;
		case DirectionPressed.SouthEast:
			Y++;
			X++;
			break;
		case DirectionPressed.SouthWest:
			Y++;
			X--;
			break;
		case DirectionPressed.None:
			break;
		}
	}

	public DirectionPressed GetDirectionToThis(Vector2Int target)
	{
		if (target.X > X)
		{
			return DirectionPressed.Right;
		}
		if (target.X < X)
		{
			return DirectionPressed.Left;
		}
		if (target.Y > Y)
		{
			return DirectionPressed.Down;
		}
		if (target.Y < Y)
		{
			return DirectionPressed.Up;
		}
		return DirectionPressed.None;
	}

	public void SaveVector2Int(Writer writer)
	{
		writer.WriteInt("", X);
		writer.WriteInt("", Y);
	}

	public Vector2Int(Reader reader)
	{
		reader.ReadInt("", ref X);
		reader.ReadInt("", ref Y);
	}

	public void LoadVector2Int(Reader reader)
	{
		reader.ReadInt("", ref X);
		reader.ReadInt("", ref Y);
	}
}
