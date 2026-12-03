namespace SEngine;

public class Vector3Int
{
	public int X;

	public int Y;

	public int Z;

	public Vector3Int()
	{
		X = 0;
		Y = 0;
		Z = 0;
	}

	public bool CompareVec3Int(Vector3Int OtherVec3Int)
	{
		if (OtherVec3Int.X == X && OtherVec3Int.Y == Y)
		{
			return OtherVec3Int.Z == Z;
		}
		return false;
	}

	public Vector3Int(int _X, int _Y, int _Z)
	{
		X = _X;
		Y = _Y;
		Z = _Z;
	}

	public Vector3Int(float _X, float _Y, float _Z)
	{
		X = (int)_X;
		Y = (int)_Y;
		Z = (int)_Z;
	}

	public void SaveVector3Int(Writer writer)
	{
		writer.WriteInt("v", X);
		writer.WriteInt("v", Y);
		writer.WriteInt("v", Z);
	}

	public void LoadVector3Int(Reader reader)
	{
		reader.ReadInt("v", ref X);
		reader.ReadInt("v", ref Y);
		reader.ReadInt("v", ref Z);
	}
}
