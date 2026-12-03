using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings;

internal class PlayerBoatData
{
	public BoatType ThisBoatType;

	public bool IsMostRecentlyUsedBoat;

	public int SeatsBuilt;

	public List<BoatDeco> boatdeco;

	public bool IsAvailableForPurchase;

	public PlayerBoatData(BoatType boattype)
	{
		SeatsBuilt = 0;
		boatdeco = new List<BoatDeco>();
		ThisBoatType = boattype;
	}

	public void AddDecoToThisBoat(Vector2 Position, DecoType decoType, Vector3 DecoColour)
	{
		BoatDeco item = new BoatDeco(decoType, Position, DecoColour);
		boatdeco.Add(item);
	}

	public void SaveThisBoatData(Writer writer)
	{
		writer.WriteInt("h", SeatsBuilt);
		writer.WriteInt("h", boatdeco.Count);
		for (int i = 0; i < boatdeco.Count; i++)
		{
			boatdeco[i].SaveDeco(writer);
		}
	}

	public void LoadThisBoatData(Reader reader, int VersionNumberForSave)
	{
		boatdeco = new List<BoatDeco>();
		reader.ReadInt("h", ref SeatsBuilt);
		int _out = 0;
		reader.ReadInt("h", ref _out);
		for (int i = 0; i < _out; i++)
		{
			BoatDeco boatDeco = new BoatDeco();
			boatDeco.LoadBoatDeco(reader);
			boatdeco.Add(boatDeco);
		}
	}

	public void SaveV20(Writer writer)
	{
		writer.WriteBool("h", IsAvailableForPurchase);
	}

	public void LoadV20(Reader reader)
	{
		reader.ReadBool("h", ref IsAvailableForPurchase);
	}
}
