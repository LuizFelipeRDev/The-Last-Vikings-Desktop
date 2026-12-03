using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.BoatArmy;

namespace TinyNiceVikings.Game.GameBoat;

internal class GameBoatUtil
{
	public static List<Vector2> GetSeatPositionsInWorldSpace(Boat boat, BoatType boatType = BoatType.BasicStartingBoat)
	{
		List<Vector2> seatPositions = boat.GetSeatPositions();
		Vector2 boatPositionWithOscillatorOffset = boat.GetBoatPositionWithOscillatorOffset();
		for (int i = 0; i < seatPositions.Count; i++)
		{
			Vector2 rowerOffset = RowerOffset.GetRowerOffset(boatType);
			rowerOffset *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			seatPositions[i] += boatPositionWithOscillatorOffset + rowerOffset;
		}
		return seatPositions;
	}
}
