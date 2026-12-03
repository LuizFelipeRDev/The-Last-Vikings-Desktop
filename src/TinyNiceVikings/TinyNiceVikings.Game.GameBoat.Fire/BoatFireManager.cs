using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.Fire;

internal class BoatFireManager
{
	private int SAIL_FIRE_CAPACITY = 5;

	private int BOATPIECE_FIRE_CAPACITY = 1;

	public float waterLevel = 3.4028235E+38f;

	private Boat boatRef = null;

	private FireSprite[] fireSprites;

	private int currentIndex = 0;

	public BoatFireManager(Boat boat)
	{
		boatRef = boat;
		int num = 0;
		if (boat.HasSail)
		{
			num += SAIL_FIRE_CAPACITY;
		}
		fireSprites = new FireSprite[num];
		for (int i = 0; i < num; i++)
		{
			fireSprites[i] = new FireSprite();
		}
	}

	private List<Rectangle> GetFireRectsInWorldSpace()
	{
		List<Rectangle> list = new List<Rectangle>();
		float scale = boatRef.sail.scale;
		Vector2 boatPositionWithOscillatorOffset = boatRef.GetBoatPositionWithOscillatorOffset();
		if (boatRef.HasSail)
		{
			Sail sail = boatRef.sail;
			Vector2 OffsetWhenSailIsPuffedOut;
			Rectangle fireRect = BoatData.GetFireRect(BoatType.BasicStartingBoat, boatRef.sail.DrawRect, BoatPieceType.Sail, out OffsetWhenSailIsPuffedOut);
			fireRect.X = (int)((float)fireRect.X * scale);
			fireRect.Y = (int)((float)fireRect.Y * scale);
			fireRect.X += (int)(boatPositionWithOscillatorOffset.X + sail.vLocation.X - sail.DrawOrigin.X * scale);
			fireRect.Y += (int)(boatPositionWithOscillatorOffset.Y + sail.vLocation.Y - sail.DrawOrigin.Y * scale);
			list.Add(fireRect);
		}
		BoatPiece_Seat[] boatseats = boatRef.boatseats;
		Vector2 OffsetWhenSailIsPuffedOut2;
		foreach (BoatPiece_Seat boatPiece_Seat in boatseats)
		{
			Rectangle fireRect2 = BoatData.GetFireRect(BoatType.BasicStartingBoat, boatPiece_Seat.DrawRect, BoatPieceType.Seat, out OffsetWhenSailIsPuffedOut2);
			fireRect2.X = (int)((float)fireRect2.X * scale);
			fireRect2.Y = (int)((float)fireRect2.Y * scale);
			fireRect2.X += (int)(boatPositionWithOscillatorOffset.X + boatPiece_Seat.vLocation.X - boatPiece_Seat.DrawOrigin.X * scale);
			fireRect2.Y += (int)(boatPositionWithOscillatorOffset.Y + boatPiece_Seat.vLocation.Y - boatPiece_Seat.DrawOrigin.Y * scale);
			list.Add(fireRect2);
		}
		BoatPiece boatPiece = boatRef.boatpieces[0];
		Rectangle fireRect3 = BoatData.GetFireRect(BoatType.BasicStartingBoat, boatPiece.DrawRect, BoatPieceType.Bow, out OffsetWhenSailIsPuffedOut2);
		fireRect3.X = (int)((float)fireRect3.X * scale);
		fireRect3.Y = (int)((float)fireRect3.Y * scale);
		fireRect3.X += (int)(boatPositionWithOscillatorOffset.X + boatPiece.vLocation.X - boatPiece.DrawOrigin.X * scale);
		fireRect3.Y += (int)(boatPositionWithOscillatorOffset.Y + boatPiece.vLocation.Y - boatPiece.DrawOrigin.Y * scale);
		list.Add(fireRect3);
		BoatPiece boatPiece2 = boatRef.boatpieces[1];
		Rectangle fireRect4 = BoatData.GetFireRect(BoatType.BasicStartingBoat, boatPiece2.DrawRect, BoatPieceType.Stern, out OffsetWhenSailIsPuffedOut2);
		fireRect4.X = (int)((float)fireRect4.X * scale);
		fireRect4.Y = (int)((float)fireRect4.Y * scale);
		fireRect4.X += (int)(boatPositionWithOscillatorOffset.X + boatPiece2.vLocation.X - boatPiece2.DrawOrigin.X * scale);
		fireRect4.Y += (int)(boatPositionWithOscillatorOffset.Y + boatPiece2.vLocation.Y - boatPiece2.DrawOrigin.Y * scale);
		list.Add(fireRect4);
		return list;
	}

	private Vector2 GetRandomPointInRect(Rectangle rect)
	{
		float scale = boatRef.sail.scale;
		return new Vector2
		{
			X = (float)rect.X + (float)Game1.Rnd.NextDouble() * (float)rect.Width * scale,
			Y = (float)rect.Y + (float)Game1.Rnd.NextDouble() * (float)rect.Height * scale
		};
	}

	public void SpawnFire(float xPositionWorldSpace)
	{
		if (currentIndex >= fireSprites.Length)
		{
			return;
		}
		fireSprites[currentIndex].bActive = true;
		List<Rectangle> fireRectsInWorldSpace = GetFireRectsInWorldSpace();
		Rectangle rect = fireRectsInWorldSpace[0];
		if (!(Game1.Rnd.NextDouble() < 0.800000011920929) || !((float)(rect.X - 20) <= xPositionWorldSpace) || !((float)(rect.X + rect.Width * 3 + 20) > xPositionWorldSpace))
		{
			fireRectsInWorldSpace.RemoveAt(0);
			UtilityFunction.Shuffle(fireRectsInWorldSpace);
			foreach (Rectangle item in fireRectsInWorldSpace)
			{
				rect = item;
				if ((float)rect.X <= xPositionWorldSpace && (float)(rect.X + rect.Width * 3) > xPositionWorldSpace)
				{
					break;
				}
			}
		}
		fireSprites[currentIndex].vLocation = GetRandomPointInRect(rect) - boatRef.GetBoatPositionWithOscillatorOffset();
		currentIndex++;
	}

	public void UpdateBoatFireManager(float DeltaTime)
	{
		FireSprite[] array = fireSprites;
		foreach (FireSprite fireSprite in array)
		{
			fireSprite.UpdateFire(DeltaTime);
		}
	}

	public void DrawBoatFireManager(SpriteBatch pointspritebatch)
	{
		FireSprite[] array = fireSprites;
		foreach (FireSprite fireSprite in array)
		{
			Vector2 vLocation = fireSprite.vLocation;
			fireSprite.vLocation += boatRef.GetBoatPositionWithOscillatorOffset();
			fireSprite.vLocation.Y += boatRef.boatsinkingmanager.sinkAmount;
			if (fireSprite.vLocation.Y > waterLevel - 24f)
			{
				fireSprite.bActive = false;
			}
			fireSprite.DrawFire(pointspritebatch);
			fireSprite.vLocation = vLocation;
		}
	}
}
