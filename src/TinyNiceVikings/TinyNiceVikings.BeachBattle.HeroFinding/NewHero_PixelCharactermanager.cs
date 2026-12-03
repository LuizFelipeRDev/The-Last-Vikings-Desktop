using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle.HeroFinding;

internal class NewHero_PixelCharactermanager
{
	private Character newhero;

	private bool Activated;

	private bool TryToACtivateNow;

	private bool setInitialStartLocation;

	private NEWHEROSTATE _heroState;

	private CharacterRunThenJumpController runAndJumpController;

	private bool _hasHeroReachedBoat;

	private bool startRunToBoat;

	private Vector2 _heroOffsetFromBoat;

	private Texture2D texturetodrawherowith;

	public bool HasHeroReachedBoat => _hasHeroReachedBoat;

	public NewHero_PixelCharactermanager(HEROTYPE herotype)
	{
		Activated = false;
		TryToACtivateNow = false;
		texturetodrawherowith = AssetContainer.PeopleSheet;
		newhero = new Character(HeroData.GetHeroPortraitRectangle(herotype, ref texturetodrawherowith), Game1.Rnd, SceneData.PixelScale, 500f, 3f, _WorldOffsetDraw: true);
		_heroState = NEWHEROSTATE.NONE;
		startRunToBoat = false;
	}

	public void ActivateNewHeroPixelCharacter()
	{
		TryToACtivateNow = true;
		setInitialStartLocation = true;
	}

	public void RunAndJumpOnBoat()
	{
		startRunToBoat = true;
	}

	public void UpdateNewHero_PixelCharactermanager(float DeltaTime, Boat boat, Vector2 boatPosition)
	{
		if (TryToACtivateNow && !Activated)
		{
			if (setInitialStartLocation)
			{
				newhero.vLocation.X = new Vector2(Sengine.WorldOriginandScale.X + Sengine.ReferenceScreenRes.X * 0.5f * Sengine.WorldOriginandScale.Z, SceneData.FloorHeight).X;
				newhero.TargetLocation.X = new Vector2(Sengine.WorldOriginandScale.X, SceneData.FloorHeight).X;
				newhero.vLocation.Y = (newhero.TargetLocation.Y = 0f);
				newhero.WalkSpeed = GetViking.GetRunSpeedForVikingsMovingOnToBoat();
				setInitialStartLocation = false;
			}
			if (Sengine.WorldOriginandScale.Z == Sengine.TargetWorldOriginandScale.Z && newhero.vLocation.X == newhero.TargetLocation.X && startRunToBoat)
			{
				Activated = true;
				TryToACtivateNow = false;
				newhero.vLocation.Y = 0f;
				Vector2 jumpTakeOffPoint = BeachBattleManager.ArmyLandingPoint + new Vector2(50f, 0f);
				_heroState = NEWHEROSTATE.RETURNING_TO_BOAT;
				_hasHeroReachedBoat = false;
				Vector2 zero = Vector2.Zero;
				List<Vector2> seatPositions = boat.GetSeatPositions();
				if (seatPositions.Count == 1)
				{
					zero = seatPositions[0];
				}
				else
				{
					zero = new Vector2(seatPositions[Math.Min(seatPositions.Count - 1, 3)].X - seatPositions[0].X, seatPositions[0].Y);
					if (zero.X < 0f)
					{
						zero.X = seatPositions[0].X + (float)Game1.Rnd.Next((int)zero.X, 0);
					}
					else
					{
						zero.X = seatPositions[0].X;
					}
				}
				runAndJumpController = new CharacterRunThenJumpController(newhero, texturetodrawherowith);
				float runSpeedForVikingsMovingOnToBoat = GetViking.GetRunSpeedForVikingsMovingOnToBoat();
				runAndJumpController.SetRunSpeed(runSpeedForVikingsMovingOnToBoat);
				runAndJumpController.SetHorizontalSpeedWhileJumping(runSpeedForVikingsMovingOnToBoat);
				runAndJumpController.DoRunThenJump(zero, jumpTakeOffPoint, 20f, 140f, 40f, Game1.Rnd, delegate
				{
					_heroState = NEWHEROSTATE.LANDED_ON_BOAT;
					_hasHeroReachedBoat = true;
					_heroOffsetFromBoat = runAndJumpController.characterLocation - boatPosition;
				});
			}
		}
		if (Activated)
		{
			if (_heroState == NEWHEROSTATE.RETURNING_TO_BOAT)
			{
				runAndJumpController.UpdateRunAndJumpController(DeltaTime);
			}
			else
			{
				newhero.UpdateCharacter(DeltaTime);
			}
		}
		else
		{
			newhero.UpdateCharacter(DeltaTime);
		}
	}

	public void DrawNewHero_PixelCharactermanager(SpriteBatch pointspritebatch, Vector2 boatPosition)
	{
		if (Activated && _heroState == NEWHEROSTATE.LANDED_ON_BOAT)
		{
			newhero.vLocation = (newhero.TargetLocation = boatPosition + _heroOffsetFromBoat);
		}
		if (TryToACtivateNow || startRunToBoat)
		{
			newhero.DrawCharacter(pointspritebatch, texturetodrawherowith, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: true, WorldOffsetDistanceDrawXOnly: true, WorldOffsetDistanceDrawYOnly: false);
		}
	}
}
