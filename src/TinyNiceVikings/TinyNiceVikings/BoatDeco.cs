using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings;

internal class BoatDeco
{
	public DecoType decoType;

	public Vector2 DecoPosition;

	public Vector3 DecoColour;

	public BoatDeco(DecoType _decotype, Vector2 _Position, Vector3 _Clr)
	{
		decoType = _decotype;
		DecoPosition = _Position;
		DecoColour = _Clr;
	}

	public BoatDeco()
	{
	}

	public void SaveDeco(Writer writer)
	{
		writer.WriteFloat("", DecoPosition.X);
		writer.WriteFloat("", DecoPosition.Y);
		writer.WriteFloat("", DecoColour.X);
		writer.WriteFloat("", DecoColour.Y);
		writer.WriteFloat("", DecoColour.Z);
		writer.WriteByte("", (byte)decoType);
	}

	public void LoadBoatDeco(Reader reader)
	{
		float _out = 0f;
		float _out2 = 0f;
		float _out3 = 0f;
		reader.ReadFloat("", ref _out);
		reader.ReadFloat("", ref _out2);
		DecoPosition = new Vector2(_out, _out2);
		reader.ReadFloat("", ref _out);
		reader.ReadFloat("", ref _out2);
		reader.ReadFloat("", ref _out3);
		DecoColour = new Vector3(_out, _out2, _out3);
		byte _out4 = 0;
		reader.ReadByte("", ref _out4);
		decoType = (DecoType)_out4;
	}
}
