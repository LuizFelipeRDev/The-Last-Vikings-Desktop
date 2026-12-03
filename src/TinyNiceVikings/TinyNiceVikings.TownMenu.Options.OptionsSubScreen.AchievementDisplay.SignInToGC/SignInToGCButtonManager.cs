using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.SignInToGC;

internal class SignInToGCButtonManager : GameObject
{
	private LerpHandler_Float lerper;

	private float Pause;

	public SignInToGCButtonManager()
	{
		vLocation = new Vector2(874f, 675f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
		if (Flags.PlatformIsIOS)
		{
			DrawRect = new Rectangle(649, 107, 32, 32);
		}
		else
		{
			DrawRect = new Rectangle(616, 108, 32, 31);
		}
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public bool UpdateSignInToGCButtonManager(Vector2 Offset, float DeltaTime, Player player)
	{
		bool flag = false;
		if (Pause > 0f)
		{
			Pause -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == 0f && Offset.Y == 0f)
			{
				if (player.player.touchinput.MultiTouchTapArray[0].X > 0f)
				{
					flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
					if (flag)
					{
						SpringCenterManager.Instance().SignIn();
						player.InitializeSignInToLocalGameCenter();
						SpringCenterManager.Instance().ShowAchievements();
					}
				}
				if (!player.inputmap.BackTapped)
				{
				}
			}
		}
		return flag;
	}

	public void ExitScreen()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1000f, 3f);
	}

	public void DrawSignInToGCButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += lerper.Value;
		Offset.Y = 0f;
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
