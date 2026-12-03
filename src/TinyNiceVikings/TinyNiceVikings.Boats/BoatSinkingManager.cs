using System;
using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Boats;

internal class BoatSinkingManager
{
	public List<int> originalDrawRectHeight;

	public List<GameObject> gameObjects;

	public bool isSinking = false;

	public float sinkingSpeed;

	private Boat boatRef;

	private float elapsed = 0f;

	public float sinkAmount = 0f;

	private Dictionary<GameObject, float> rectHeight;

	public BoatSinkingManager(Boat boat)
	{
		originalDrawRectHeight = new List<int>();
		gameObjects = new List<GameObject>();
		boatRef = boat;
		rectHeight = new Dictionary<GameObject, float>();
		BoatPiece[] boatpieces = boatRef.boatpieces;
		foreach (BoatPiece boatPiece in boatpieces)
		{
			rectHeight.Add(boatPiece, boatPiece.DrawRect.Height);
			gameObjects.Add(boatPiece);
		}
		BoatPiece_Seat[] boatseats = boatRef.boatseats;
		foreach (BoatPiece_Seat boatPiece_Seat in boatseats)
		{
			rectHeight.Add(boatPiece_Seat, boatPiece_Seat.DrawRect.Height);
			gameObjects.Add(boatPiece_Seat);
		}
		BoatDecoPiece[] decopieces = boatRef.decopieces;
		foreach (BoatDecoPiece boatDecoPiece in decopieces)
		{
			rectHeight.Add(boatDecoPiece, boatDecoPiece.DrawRect.Height - 3);
			gameObjects.Add(boatDecoPiece);
		}
		if (boatRef.HasSail)
		{
			rectHeight.Add(boatRef.sail, boatRef.sail.DrawRect.Height + boatRef.boatseats[0].DrawRect.Height);
			gameObjects.Add(boatRef.sail);
		}
	}

	private void ComputeHeightOfBoatInLocalSpace()
	{
		float pixelScale = SceneData.PixelScale;
		float y = boatRef.sail.vLocation.Y;
	}

	public void StartSinking(float _sinkingSpeed)
	{
		if (!isSinking)
		{
			isSinking = true;
			sinkingSpeed = _sinkingSpeed;
		}
	}

	public void UpdateBoatSinkingManager(float DeltaTime)
	{
		if (!isSinking)
		{
			return;
		}
		float num = sinkingSpeed * DeltaTime;
		sinkAmount += num;
		foreach (GameObject gameObject in gameObjects)
		{
			gameObject.DrawOrigin.Y -= num;
			rectHeight[gameObject] -= num;
			if ((float)gameObject.DrawRect.Height > rectHeight[gameObject])
			{
				gameObject.DrawRect.Height = (int)Math.Floor(rectHeight[gameObject]);
			}
			if (gameObject.DrawRect.Height < 0)
			{
				gameObject.DrawRect.Height = 0;
			}
		}
	}
}
