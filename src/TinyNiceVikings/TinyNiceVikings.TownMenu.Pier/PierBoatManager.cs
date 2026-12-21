using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.WaterSplash;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.TownMenu.Pier;

internal class PierBoatManager
{
	public Boat boat;

	private float Speed;

	private bool IsSailing;

	private WaterSplashManager waterSplashManager;

	private Player playerr;

	private bool ReturningToPort;

	private float BoatStartX;

	private float ReverseTimer;

	private bool HasTeleported;

	private static PierBoatManager current;

	public PierBoatManager(Player player)
	{
		current = this;
		playerr = player;
		IsSailing = false;
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		boat = new Boat(mostRecentlySelectedBoatData);
		boat.BoatPosition = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		boat.BoatPosition.Y = 40f;
		boat.BoatPosition.X += boat.FullBoatLength;
		boat.BoatPosition.X += 100f;
		ReturningToPort = false;
		waterSplashManager = new WaterSplashManager(boat, _nightTime: true);
		waterSplashManager.ForceAnimation(WaterSplashManager.ANIM_TYPE.STAGNANT_LOOP);
		BoatStartX = boat.BoatPosition.X;
	}

	public void ZoomOutToShowStartOfRaid()
	{
		MenuCameraManager.ZoomOutForBoatLeavingForRaid(boat);
	}

	public void SailAway()
	{
		IsSailing = true;
		ReturningToPort = false;
	}

	public void ReturnToPort()
	{
		ReturningToPort = true;
		HasTeleported = false;
		ReverseTimer = 0f;
		MenuCameraManager.GoToState(MenuState.Pier);
	}

	/// <summary>
	/// Reference-screen rectangle around the parked ship, used by the keyboard
	/// focus reticle on the pier screen.
	/// </summary>
	internal static Rectangle GetCurrentFocusScreenRect()
	{
		if (current == null)
		{
			return Rectangle.Empty;
		}
		return current.GetFocusScreenRect();
	}

	private Rectangle GetFocusScreenRect()
	{
		Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(boat.BoatPosition);
		float height = ((boat.sail == null) ? boat.boatpieces[0].DrawRect.Height : boat.sail.DrawRect.Height);
		height = (int)(height * boat.boatpieces[0].scale);
		return new Rectangle((int)(location.X - boat.FullBoatLength), (int)(location.Y - height), (int)boat.FullBoatLength, (int)height);
	}

	public bool CheckTaps(TouchInput touchinput)
	{
		bool result = false;
		if (Sengine.WorldOriginandScale.X == Sengine.TargetWorldOriginandScale.X)
		{
			if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
			{
				result = true;
			}
			if (touchinput.ReleaseTapArray[0].X >= 0f)
			{
				Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(boat.BoatPosition);
				location.X -= boat.FullBoatLength * 0.5f;
				int num = ((boat.sail == null) ? boat.boatpieces[0].DrawRect.Height : boat.sail.DrawRect.Height);
				num = (int)((float)num * boat.boatpieces[0].scale);
				location.Y -= (float)num * 0.5f;
				result = MathStuff.CheckPointCollision(CollisionFromCentre: true, location, 1f, boat.FullBoatLength, num, touchinput.ReleaseTapArray[0]);
			}
		}
		return result;
	}

	public void UpdateBoatManager(float DeltaTime)
	{
		if (IsSailing)
		{
			if (ReturningToPort)
			{
				if (boat.BoatPosition.X < BoatStartX)
				{
					boat.BoatPosition.X = BoatStartX;
				}
				else
				{
					ReverseTimer += DeltaTime * 2f;
					if (ReverseTimer > 1f)
					{
						ReverseTimer = 1f;
					}
					boat.BoatPosition.X -= (boat.BoatPosition.X - BoatStartX) * DeltaTime * 1f * ReverseTimer;
				}
				if (!HasTeleported && Sengine.WorldOriginandScale.Z == Sengine.TargetWorldOriginandScale.Z)
				{
					Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(boat.BoatPosition - new Vector2(boat.FullBoatLength, 0f));
					if (vector.X > 1024f)
					{
						boat.BoatPosition.X -= vector.X - 1024f;
					}
					HasTeleported = true;
				}
				if (Math.Abs(boat.BoatPosition.X - BoatStartX) < 3f)
				{
					boat.BoatPosition.X = BoatStartX;
					ReturningToPort = false;
					IsSailing = false;
				}
			}
			else
			{
				float num = 1f;
				float num2 = 4900f;
				if (boat.BoatPosition.X > num2)
				{
					float num3 = 200f;
					float num4 = (num3 = boat.BoatPosition.X - num2);
					num = ((!(num4 > num3)) ? (1f - num4 / num3) : 0f);
				}
				float num5 = 200f;
				if (num > 0f)
				{
					Speed += 20f * DeltaTime * Math.Min(1f, (num5 - Speed) / 10f);
				}
				boat.BoatPosition.X += Speed * DeltaTime * num;
			}
		}
		boat.UpdateBoat(DeltaTime);
		waterSplashManager.UpdateWaterSplashManager(DeltaTime);
	}

	public void DrawBoatManager(SpriteBatch pointspritebatch)
	{
		boat.DrawBoat(pointspritebatch);
		waterSplashManager.DrawWaterSplashManager(pointspritebatch);
	}
}
