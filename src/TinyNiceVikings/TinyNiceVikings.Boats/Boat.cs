using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Boats;

internal class Boat
{
	public BoatType boatType;

	public BoatPiece[] boatpieces;

	public BoatDecoPiece[] decopieces;

	public BoatPiece_Seat[] boatseats;

	public bool HasSail;

	public Sail sail;

	public Vector2 BoatPosition;

	public float FullBoatLength;

	private bool PredrawComplete;

	public BoatOscillator boatosciallator;

	public BoatSinkingManager boatsinkingmanager;

	public Boat(BoatType boattypetomake, int NumberOfSeats)
	{
		boatType = boattypetomake;
		SetUpNewBoat(NumberOfSeats, boattypetomake, null);
	}

	public List<Vector2> GetSeatPositions()
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < boatseats.Length; i++)
		{
			list.Add(boatseats[i].vLocation);
		}
		return list;
	}

	public Vector2 GetBoatPositionWithOscillatorOffset()
	{
		_ = boatosciallator.BoatOffset;
		if (false)
		{
			return BoatPosition;
		}
		return boatosciallator.BoatOffset + BoatPosition;
	}

	public Boat(PlayerBoatData boatdata)
	{
		int seatsBuilt = boatdata.SeatsBuilt;
		SetUpNewBoat(seatsBuilt, boatdata.ThisBoatType, boatdata.boatdeco);
	}

	private void SetUpNewBoat(int NumberOfSeats, BoatType boattype, List<BoatDeco> boatdeco)
	{
		boatosciallator = new BoatOscillator();
		float XPosition = 0f;
		boatpieces = new BoatPiece[2];
		boatseats = new BoatPiece_Seat[NumberOfSeats];
		boatpieces[0] = new BoatPiece(BoatPieceType.Bow, ref XPosition, boattype);
		for (int i = 0; i < boatseats.Length; i++)
		{
			boatseats[i] = new BoatPiece_Seat(ref XPosition, boattype);
		}
		boatpieces[1] = new BoatPiece(BoatPieceType.Stern, ref XPosition, boattype);
		FullBoatLength = 0f - XPosition;
		HasSail = false;
		if (NumberOfSeats > 0)
		{
			HasSail = true;
			int num = boatseats.Length / 2;
			if (num >= boatseats.Length)
			{
				num--;
			}
			float x = boatseats[boatseats.Length / 2].vLocation.X;
			x = (0f - FullBoatLength) / 2f;
			sail = new Sail(boattype, x);
		}
		if (boatdeco != null)
		{
			decopieces = new BoatDecoPiece[boatdeco.Count];
			for (int j = 0; j < boatdeco.Count; j++)
			{
				decopieces[j] = new BoatDecoPiece(boatdeco[j], boattype);
			}
		}
		else
		{
			decopieces = new BoatDecoPiece[0];
		}
		boatsinkingmanager = new BoatSinkingManager(this);
	}

	public void UpdateBoat(float DeltaTime)
	{
		for (int i = 0; i < boatseats.Length; i++)
		{
			boatseats[i].UPdateBoatPiece_Seat(DeltaTime);
		}
		if (!boatsinkingmanager.isSinking)
		{
			boatosciallator.UpdateBoatOscillator(DeltaTime);
		}
		boatsinkingmanager.UpdateBoatSinkingManager(DeltaTime);
	}

	public void SetAlphaForWholeBoat(float AlphaValue)
	{
		for (int i = 0; i < boatseats.Length; i++)
		{
			boatseats[i].SetAlpha(AlphaValue);
		}
		for (int j = 0; j < decopieces.Length; j++)
		{
			decopieces[j].SetAlpha(AlphaValue);
		}
		sail.SetAlpha(AlphaValue);
		for (int k = 0; k < boatpieces.Length; k++)
		{
			boatpieces[k].SetAlpha(AlphaValue);
		}
	}

	public void PreDrawBoat(SpriteBatch pointspritebatch)
	{
		Vector2 boatPosition = BoatPosition + boatosciallator.BoatOffset;
		if (HasSail)
		{
			sail.DrawSail(pointspritebatch, boatPosition);
		}
		PredrawComplete = true;
	}

	public void DrawBoat(SpriteBatch pointspritebatch)
	{
		Vector2 boatPosition = BoatPosition + boatosciallator.BoatOffset;
		if (HasSail && !PredrawComplete)
		{
			sail.DrawSail(pointspritebatch, boatPosition);
		}
		PredrawComplete = false;
		for (int i = 0; i < boatseats.Length; i++)
		{
			boatseats[i].DrawBoatPiece_Seat(pointspritebatch, boatPosition);
		}
		for (int j = 0; j < boatpieces.Length; j++)
		{
			boatpieces[j].DrawBoatPiece(pointspritebatch, boatPosition);
		}
		for (int k = 0; k < decopieces.Length; k++)
		{
			decopieces[k].DrawBoatDecoPiece(pointspritebatch, boatPosition);
		}
	}
}
