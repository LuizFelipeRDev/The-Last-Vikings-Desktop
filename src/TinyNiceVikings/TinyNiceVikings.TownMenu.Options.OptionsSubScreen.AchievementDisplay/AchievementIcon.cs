using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;

internal class AchievementIcon : GameObject
{
	private bool IsNew;

	private GameObject Blacker;

	private bool IsLocked;

	private GameObject RewardFlasher;

	private bool UsingRewardFlasher;

	public AchievementIcon(int X, int Y, AchievementPair achievementdata, int Index)
	{
		float num = 100f;
		DrawRect = AchievementRectangles.GetDrawRectForAchievement((ACHIEVEMENT_TYPE)Index);
		SetDrawOriginToCentre();
		scale = 3f;
		vLocation = new Vector2(num * (float)X, num * (float)Y * Sengine.ScreenRatioUpwardsMultiplier.Y);
		IsLocked = false;
		if (!achievementdata.HasBeenEarned)
		{
			IsLocked = true;
			Blacker = new GameObject();
			Blacker.DrawRect = DrawRect;
			Blacker.DrawRect.X += 2;
			Blacker.DrawRect.Y += 2;
			Blacker.DrawRect.Width -= 2;
			Blacker.DrawRect.Height -= 2;
			Blacker.scale = scale;
			Blacker.SetDrawOriginToCentre();
			Blacker.SetAllColours(0f, 0f, 0f);
			Blacker.SetAlpha(0.8f);
			Blacker.vLocation = vLocation;
		}
		if (achievementdata.HasBeenEarned && !achievementdata.rewardclaimed)
		{
			UsingRewardFlasher = true;
			RewardFlasher = new GameObject();
			RewardFlasher.scale = 3f;
			RewardFlasher.DrawRect = new Rectangle(260, 53, 4, 16);
			RewardFlasher.SetDrawOriginToCentre();
		}
	}

	public void DectivateFlshingExclaim()
	{
		UsingRewardFlasher = false;
	}

	public bool UpdateAchievementIcon(Vector2 Offset, Player player)
	{
		bool flag = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
			if (flag)
			{
				player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -10000f);
			}
		}
		return flag;
	}

	public void DrawAchievementIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		if (IsLocked)
		{
			Blacker.Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		}
		if (UsingRewardFlasher && FlashingAlpha.Fast.fAlpha > 0.4f)
		{
			RewardFlasher.Draw(pointspritebatch, AssetContainer.UISheet, Offset + vLocation);
		}
	}
}
