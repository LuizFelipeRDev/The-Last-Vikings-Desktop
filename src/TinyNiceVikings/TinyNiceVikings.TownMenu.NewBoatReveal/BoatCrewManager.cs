using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatCrewManager
{
	private List<Character> boatriders;

	private ArmyJumpManager armyjumpmananger;

	public bool ArmyIsAllInBoat;

	private bool Active;

	private Vector2 BoatPosLastFrame;

	public BoatCrewManager(Boat boat, bool IsFisherMen = false, float StartXRoot = 3700f, int StartXWidth = 100, float TargetX = 4100f)
	{
		Active = false;
		ArmyIsAllInBoat = false;
		boatriders = new List<Character>();
		List<Vector2> seatPositions = boat.GetSeatPositions();
		if (IsFisherMen)
		{
			for (int i = 0; i < seatPositions.Count; i++)
			{
				Character fullyRandomisedVillager = GetViking.GetFullyRandomisedVillager(3f, _UseWorldOffsetDraw: true);
				fullyRandomisedVillager.SetTextureToUse(AssetContainer.PeopleSheet);
				fullyRandomisedVillager.WalkSpeed = Game1.Rnd.Next(480, 510);
				fullyRandomisedVillager.vLocation.X = StartXRoot;
				fullyRandomisedVillager.vLocation.X -= StartXWidth / 2;
				fullyRandomisedVillager.vLocation.X += Game1.Rnd.Next(0, StartXWidth);
				fullyRandomisedVillager.TargetLocation.X = TargetX + 10000f;
				boatriders.Add(fullyRandomisedVillager);
			}
		}
		BoatPosLastFrame = boat.BoatPosition;
		armyjumpmananger = new ArmyJumpManager(boatriders, Vector2.Zero, 50, TargetX, -200f, 20, boat.BoatPosition + RowerOffset.GetRowerOffset(BoatType.BasicStartingBoat), seatPositions);
	}

	public void Activate()
	{
		Active = true;
	}

	public void UpdateBoatCrewManager(float DeltaTime, Vector2 CurrentBoatPosition)
	{
		if (Active)
		{
			for (int i = 0; i < boatriders.Count; i++)
			{
			}
			if (!ArmyIsAllInBoat)
			{
				armyjumpmananger.UpdateArmyJumpManager(boatriders, DeltaTime);
				ArmyIsAllInBoat = armyjumpmananger.ArmyIsAllInBoat;
			}
		}
		if (CurrentBoatPosition != BoatPosLastFrame)
		{
			float num = CurrentBoatPosition.X - BoatPosLastFrame.X;
			for (int j = 0; j < boatriders.Count; j++)
			{
				boatriders[j].vLocation.X += num;
			}
			BoatPosLastFrame = CurrentBoatPosition;
		}
	}

	public void DrawBoatCrewManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			for (int i = 0; i < boatriders.Count; i++)
			{
				boatriders[i].DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
			}
		}
	}
}
