using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.BarryAnimations;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand;

internal class BarryTheBoatVomitController
{
	private bool Vomiting;

	private int Frame;

	private float FrameTimer;

	private float FrameRate;

	private Rectangle BarryBaseRect;

	private int FrameCount;

	private float AutoSpewTimer;

	private BarrBlueFire barryfire;

	private bool BlueFireAActive;

	private float CloseBarrysMouthTimer;

	private bool FireIsDone;

	public BarryTheBoatVomitController()
	{
		Vomiting = false;
		FrameRate = 0.08f;
		Frame = 0;
		FrameCount = 4;
		BarryBaseRect = BoatData.GetBowRect(BoatType.BlackHand);
		BarryBaseRect = new Rectangle(0, 32, 142, 154);
		BlueFireAActive = false;
		FireIsDone = false;
	}

	public void StartVomit()
	{
		Vomiting = true;
	}

	public bool UpdateBarryTheBoatVomitController(ref float DeltaTime, MercenaryBoatManager boatmanager, bool mercarmyTalkingIsDone, Player player, MercenaryArmy mercarmy, bool WillAutoVomit, ref bool VomitIsActive)
	{
		bool result = false;
		if (mercarmyTalkingIsDone && !Vomiting)
		{
			StartVomit();
			VomitIsActive = true;
			mercarmy.StopTalking(player);
		}
		if (Vomiting && Frame < FrameCount)
		{
			FrameTimer += DeltaTime;
			if (FrameTimer > FrameRate)
			{
				FrameTimer = 0f;
				Frame++;
				boatmanager.boat.boatpieces[0].DrawRect = BarryBaseRect;
				boatmanager.boat.boatpieces[0].DrawRect.X += (BarryBaseRect.Width + 1) * Frame;
				if (Frame == FrameCount)
				{
					result = true;
					if (!BlueFireAActive)
					{
						BlueFireAActive = true;
						barryfire = new BarrBlueFire();
						barryfire.vLocation = boatmanager.boat.BoatPosition;
					}
				}
			}
		}
		if (BlueFireAActive && barryfire.UpdateBarrBlueFire(DeltaTime))
		{
			FireIsDone = true;
		}
		if (FireIsDone)
		{
			if (CloseBarrysMouthTimer < 0.4f)
			{
				CloseBarrysMouthTimer += DeltaTime;
			}
			else
			{
				boatmanager.boat.boatpieces[0].DrawRect = BoatData.GetBowRect(BoatType.BlackHand);
				FireIsDone = false;
			}
		}
		return result;
	}

	public void DrawBarryTheBoatVomitController(SpriteBatch pointspritebatch)
	{
		if (BlueFireAActive)
		{
			barryfire.DrawBarryBlueFire(pointspritebatch);
		}
	}
}
