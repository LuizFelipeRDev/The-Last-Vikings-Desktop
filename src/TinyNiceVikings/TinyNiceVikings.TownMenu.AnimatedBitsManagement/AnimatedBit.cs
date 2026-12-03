using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.AnimatedBitsManagement;

internal class AnimatedBit : AnimatedGameObject
{
	private bool UsesPauseAtEnd;

	private float PauseMin;

	private float PauseMax;

	private float Timer;

	private int LoopCountMin;

	private int LoopCountMax;

	private int CurrentLoopCount;

	private float MinFrameRate;

	private float MaxFrameRate;

	private Rectangle BaseRect;

	private bool IsWorldOffsetDraw;

	private bool IsDistanceDraw;

	private Texture2D SpriteSheetToUse;

	public AnimatedBit(Vector2 Position, Rectangle BaseAnimationRectangle, Texture2D SpriteSheetToDrawWith, int Frames, float FrameRatemin, bool IsInWorldSpace = false, float FrameRateMax = -1f, float _ZDepth = 0f)
	{
		SpriteSheetToUse = SpriteSheetToDrawWith;
		if (FrameRateMax == -1f)
		{
			FrameRateMax = FrameRatemin;
		}
		MinFrameRate = FrameRatemin;
		MaxFrameRate = FrameRateMax;
		BaseRect = BaseAnimationRectangle;
		DrawRect = BaseRect;
		UsesPauseAtEnd = false;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = Position;
		ResetAnimation();
		SetUpAnimation(BaseRect, Frames, StartOnRandomFrame: false, FrameRatemin, FrameRateMax, Game1.Rnd);
		if (IsInWorldSpace)
		{
			IsWorldOffsetDraw = true;
			if (_ZDepth != 0f)
			{
				IsDistanceDraw = true;
				SetZDepth(_ZDepth);
			}
		}
	}

	public void SetUpPauseAtEnd(float MinPauseTime, float MaxPauseTime, int MinLoopCountBeforePause, int MaxLoopCountBeforePause)
	{
		UsesPauseAtEnd = true;
		Timer = 0f;
		PauseMin = MinPauseTime;
		PauseMax = MaxPauseTime;
		LoopCountMin = MinLoopCountBeforePause;
		LoopCountMax = MaxLoopCountBeforePause;
		if (MaxLoopCountBeforePause > 0)
		{
			CurrentLoopCount = Game1.Rnd.Next(LoopCountMin, LoopCountMax + 1);
		}
	}

	public void UpdateAnimatedBit(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		UpdateAnimation(DeltaTime);
		if (Timer <= 0f)
		{
			if (UpdateAnimation(DeltaTime) && UsesPauseAtEnd)
			{
				if (CurrentLoopCount > 0)
				{
					CurrentLoopCount--;
					return;
				}
				Timer = Game1.Rnd.Next((int)(PauseMin * 100f), (int)(PauseMax * 100f));
				Timer *= 0.01f;
			}
		}
		else
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				CurrentLoopCount = Game1.Rnd.Next(LoopCountMin, LoopCountMax + 1);
				ResetAnimation();
			}
		}
	}

	public void ResetAnimation()
	{
		SetUpAnimation(BaseRect, GetMaxFrames(), StartOnRandomFrame: false, MinFrameRate, MaxFrameRate, Game1.Rnd);
	}

	public void DrawAnimatedBit(SpriteBatch pointspritebatch, Vector2 Offset_OnlyWorksOnNonWorldObjects)
	{
		if (IsWorldOffsetDraw)
		{
			if (IsDistanceDraw)
			{
				WorldOffsetDistanceDraw(pointspritebatch, SpriteSheetToUse, CheckCull: true);
			}
			else
			{
				WorldOffsetDraw(pointspritebatch, SpriteSheetToUse);
			}
		}
		else
		{
			Draw(pointspritebatch, SpriteSheetToUse, Offset_OnlyWorksOnNonWorldObjects);
		}
	}
}
