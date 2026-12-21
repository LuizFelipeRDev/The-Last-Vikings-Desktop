using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;
using Spring.Comms;

namespace TinyNiceVikings.TownMenu.Options.owls;

internal class OwlButton : AnimatedGameObject
{
	private LerpHandler_Vector2 FlyInOffset;

	public OwlButtonType owlbuttontype;

	private DualSinOscillator dualsinoscillator;

	private float FlightVariance;

	private Owl owl;

	private Vector2 ActualPosition;

	private Vector2 OffsetToBeak;

	private bool PlayerIsSgnedIn;

	public OwlButton(int Index, Player player)
	{
		FlyInOffset = new LerpHandler_Vector2();
		FlyInOffset.SetLerp(SetStartingSize: true, new Vector2(Game1.Rnd.Next(-400, 400), Game1.Rnd.Next(-800, -500)), Vector2.Zero, (float)Game1.Rnd.Next(300, 400) * 0.002f, ForceResetSpeed: true);
		scale = SceneData.PixelScale;
		FlightVariance = Game1.Rnd.Next(5, 10);
		dualsinoscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f);
		owlbuttontype = (OwlButtonType)Index;
		ActualPosition = ButtonData.GetOwlTargetLocation(owlbuttontype);
		DrawRect = ButtonData.GetButtonRect(owlbuttontype, ref OffsetToBeak, player);
		owl = new Owl();
		if (owlbuttontype == OwlButtonType.CloudSave)
		{
			PlayerIsSgnedIn = player.socialData.HasPixonaID;
		}
	}

	internal Rectangle GetFocusScreenRect()
	{
		Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(ActualPosition + dualsinoscillator.CurrentOffset * FlightVariance + FlyInOffset.Value);
		int width = (int)((float)DrawRect.Width * scale);
		int height = (int)((float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		return new Rectangle((int)location.X, (int)location.Y, width, height);
	}

	internal static bool IsSelectableType(OwlButtonType type, Player player)
	{
		if (type == OwlButtonType.None || type == OwlButtonType.Count || type == OwlButtonType.Facebook || type == OwlButtonType.SkipToTownFromValhalla)
		{
			return false;
		}
		if (FlagSettings.DisableLeaderboads && type == OwlButtonType.Leaderboards)
		{
			return false;
		}
		if (FlagSettings.DisableCloudSave && type == OwlButtonType.CloudSave)
		{
			return false;
		}
		if (type == OwlButtonType.Pixona || type == OwlButtonType.Leaderboards || type == OwlButtonType.CloudSave)
		{
			if (!SpringCommManager.Singleton.ConnectedToServer)
			{
				return false;
			}
			if (type == OwlButtonType.CloudSave)
			{
				bool signedIn = player != null && player.socialData.HasPixonaID;
				if (SpringCenterManager.Instance().IsSignedIn())
				{
					signedIn = true;
				}
				if (!signedIn)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void FlyBackIn(Player player)
	{
		FlyInOffset.SetLerp(SetStartingSize: false, Vector2.Zero, Vector2.Zero, (float)Game1.Rnd.Next(300, 400) * 0.002f, ForceResetSpeed: true);
		if (owlbuttontype == OwlButtonType.CloudSave && player.socialData.HasPixonaID)
		{
			PlayerIsSgnedIn = true;
		}
	}

	public void FlyOff(bool SideWays = true)
	{
		float num = Game1.Rnd.Next(-400, 400);
		float y = Game1.Rnd.Next(-800, -500);
		if (SideWays)
		{
			num = Game1.Rnd.Next(-1400, -1024);
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				num = 0f - num;
			}
			y = Game1.Rnd.Next(-200, 200);
		}
		FlyInOffset.SetLerp(SetStartingSize: false, Vector2.Zero, new Vector2(num, y), (float)Game1.Rnd.Next(300, 400) * 0.002f, ForceResetSpeed: true);
	}

	public OwlButtonType UpdateOwlButton(float DeltaTime, TouchInput touchinput, Player player)
	{
		FlyInOffset.UpdateLerpHandler(DeltaTime);
		OwlButtonType owlButtonType = OwlButtonType.None;
		dualsinoscillator.UpdateDualSinOscillator(DeltaTime);
		Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(ActualPosition + dualsinoscillator.CurrentOffset * FlightVariance + FlyInOffset.Value);
		if (touchinput.ReleaseTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: false, location, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.ReleaseTapArray[0]) && owlbuttontype != OwlButtonType.Facebook)
		{
			owlButtonType = owlbuttontype;
			if (FlagSettings.BlockPixona && owlbuttontype != OwlButtonType.Pixona)
			{
			}
		}
		owl.UpdateOwl(DeltaTime);
		if (owlbuttontype == OwlButtonType.Pixona || owlbuttontype == OwlButtonType.Leaderboards || owlbuttontype == OwlButtonType.CloudSave)
		{
			if (!SpringCommManager.Singleton.ConnectedToServer)
			{
				fAlpha = 0.5f;
				if (owlButtonType == OwlButtonType.Pixona)
				{
					owlButtonType = OwlButtonType.None;
				}
				if (owlButtonType == OwlButtonType.Leaderboards)
				{
					owlButtonType = OwlButtonType.None;
				}
				if (owlButtonType == OwlButtonType.CloudSave)
				{
					owlButtonType = OwlButtonType.None;
					if (PlayerIsSgnedIn && SpringCenterManager.Instance().IsSignedIn())
					{
					}
				}
			}
			else
			{
				fAlpha = 1f;
				bool flag = true;
				if (owlbuttontype == OwlButtonType.CloudSave)
				{
					if (!PlayerIsSgnedIn)
					{
						flag = false;
					}
					if (SpringCenterManager.Instance().IsSignedIn())
					{
						flag = true;
					}
					if (!flag)
					{
						owlButtonType = OwlButtonType.None;
						fAlpha = 0.5f;
					}
				}
			}
		}
		return owlButtonType;
	}

	public void DrawOwlButton(SpriteBatch pointspritebatch)
	{
		Vector2 vector = (vLocation = RenderMath.TranslateWorldSpaceToScreenSpace(ActualPosition + dualsinoscillator.CurrentOffset * FlightVariance + FlyInOffset.Value));
		owl.DrawOwl(pointspritebatch, vector + OffsetToBeak);
		Draw(pointspritebatch, AssetContainer.UISheet);
	}
}
