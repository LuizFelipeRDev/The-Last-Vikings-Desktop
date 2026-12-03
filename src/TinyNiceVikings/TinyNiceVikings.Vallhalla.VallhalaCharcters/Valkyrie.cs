using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Tutorial.TeachRowing;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class Valkyrie
{
	public FlyingLady flyinglady;

	private Vector2 TargetLocation;

	private int Index;

	private bool UpdatePositions;

	private float WaitTimer;

	public bool DropNow;

	private bool HasDropped;

	private float DropTimer;

	private bool HasArrivedAtDropLocation;

	private float FlyAwayTimer;

	private float Acceleration;

	private bool FlyingAwayNow;

	public Valkyrie(int X)
	{
		FlyingAwayNow = false;
		HasDropped = false;
		HasArrivedAtDropLocation = false;
		DropTimer = Game1.Rnd.Next(10, 100);
		DropTimer *= 0.01f;
		FlyAwayTimer = DropTimer;
		if (X == 1)
		{
			DropTimer = 0f;
		}
		else
		{
			DropTimer = Game1.Rnd.Next(10, 100);
			DropTimer *= 0.01f;
		}
		DropNow = false;
		Index = X;
		flyinglady = new FlyingLady();
		Acceleration = 1f;
		if (X == 0)
		{
			TargetLocation = new Vector2(240f, -190f);
			flyinglady.vLocation = new Vector2(650f, -700f);
		}
		else
		{
			TargetLocation = new Vector2(100f, -140f);
			flyinglady.vLocation = new Vector2(700f, -800f);
		}
		UpdatePositions = false;
	}

	public void UpdateValkyrie(float DeltaTime, bool StartLerpToTown)
	{
		flyinglady.UpdateFlyingLady(DeltaTime);
		flyinglady.SetDrawOriginToCentre();
		if (StartLerpToTown)
		{
			UpdatePositions = true;
		}
		if (UpdatePositions)
		{
			WaitTimer += DeltaTime;
			if (WaitTimer > 0.8f && flyinglady.vLocation != TargetLocation)
			{
				if (FlyingAwayNow)
				{
					Acceleration += DeltaTime * 2f;
					if (Acceleration > 1.5f)
					{
						Acceleration = 1.5f;
					}
				}
				float num = (flyinglady.vLocation - TargetLocation).Length();
				float num2 = 1f;
				if (num < 50f)
				{
					num2 = num / 50f;
				}
				if (num < 50f)
				{
					HasArrivedAtDropLocation = true;
				}
				Vector2 vector = flyinglady.vLocation - TargetLocation;
				vector.Normalize();
				flyinglady.vLocation -= vector * num2 * 14f * Acceleration;
				if (HasArrivedAtDropLocation && !FlyingAwayNow && HasDropped)
				{
					FlyAwayTimer -= DeltaTime;
					if (FlyAwayTimer <= 0f)
					{
						FlyingAwayNow = true;
						if (Index == 0)
						{
							TargetLocation = new Vector2(-600f, -500f);
						}
						else
						{
							TargetLocation = new Vector2(-600f, -300f);
						}
						Acceleration = 0f;
					}
				}
			}
		}
		if (HasArrivedAtDropLocation)
		{
			DropTimer -= DeltaTime;
			DropNow = false;
			if (DropTimer < 0f && !HasDropped)
			{
				HasDropped = true;
				DropNow = true;
			}
		}
	}

	public void DrawValkyrie(SpriteBatch pointspritebatch)
	{
		flyinglady.WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
	}
}
