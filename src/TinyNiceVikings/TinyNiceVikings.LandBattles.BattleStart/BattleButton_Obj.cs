using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LandBattles.SiegeTower;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.LandBattles.BattleStart;

internal class BattleButton_Obj : GameObject
{
	private int Frame;

	private float FrameTimer;

	private float TargetFrameTime;

	private TapReminder tapbutton;

	private float TapTimerDelay;

	private bool Exiting;

	internal static bool BlockTapper;

	public BattleButton_Obj(Player player)
	{
		Exiting = false;
		DrawRect = new Rectangle(131, 972, 40, 33);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(100f, 0f);
		SetZDepth(0f);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		scale = SceneData.PixelScale;
		TargetFrameTime = 0.4f;
		if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleEnemyArmyAppeared))
		{
			TapTimerDelay = 0f;
		}
		else
		{
			TapTimerDelay = 10f;
		}
		BlockTapper = false;
		tapbutton = new TapReminder();
		if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleEnemyArmyAppeared))
		{
			BlockTapper = true;
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo)
		{
			SiegeTowerManager.BlockLandBattleRaidButton = true;
		}
	}

	public bool UpdateBattleButton(float DeltaTime, Player player)
	{
		if (TapTimerDelay <= 0f && !BlockTapper)
		{
			tapbutton.UpdateSCreenSpaceTapReminder(DeltaTime, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation) + new Vector2(0f, -150f));
		}
		bool flag = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !BlockTapper)
		{
			Vector2 vector = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this);
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vector + new Vector2(0f, (0f - scale) * (float)(DrawRect.Height / 2)), scale, DrawRect.Width, (float)(DrawRect.Height + 4) * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]);
			if (SiegeTowerManager.BlockLandBattleRaidButton)
			{
				flag = false;
			}
		}
		FrameTimer += DeltaTime;
		if (FrameTimer > TargetFrameTime)
		{
			FrameTimer = 0f;
			Frame++;
			if (Frame == 2)
			{
				Frame = 0;
				TargetFrameTime = 0.5f;
			}
			else
			{
				TargetFrameTime = 0.2f;
			}
			DrawRect.X = 131 + (DrawRect.Width + 1) * Frame;
		}
		if (flag)
		{
			Exiting = true;
			if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo)
			{
				LandTutorialChecker.landbattletutorialtyoe = NEWTUTORIALS.None;
			}
		}
		return flag;
	}

	public void DrawBattleButton(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		if (TapTimerDelay <= 0f && !Exiting && !BlockTapper)
		{
			tapbutton.DrawTapReminder(pointspritebatch);
		}
	}
}
