using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class Swiper : AnimatedGameObject
{
	private enum HandStages
	{
		FadeIn,
		HoldFront,
		Move,
		HoldBack,
		FadeOut
	}

	private LerpHandler_Float lerper;

	private bool WillLerpOn;

	private bool m_PointingLeft;

	private float TargetDelay = 2f;

	private float HoldDelay = 1f;

	private HandStages CurrentState;

	private float LerpSpeed = 0f;

	private float LerpTime = 1f;

	private LerpHandler_Float newLerp;

	private SwiperHand swiperhand;

	public Swiper(bool PointingLeft = true, bool _WillLerpOn = false)
	{
		newLerp = new LerpHandler_Float();
		WillLerpOn = _WillLerpOn;
		DrawRect = new Rectangle(49, 774, 50, 31);
		if (PointingLeft)
		{
			DrawRect.X = 0;
			DrawRect.Y = 845;
		}
		scale = SceneData.PixelScale;
		SetUpAnimation(DrawRect, 2, StartOnRandomFrame: true, 0.2f, 0.2f, Game1.Rnd);
		vLocation = new Vector2(0f, -300f);
		SetDrawOriginToCentre();
		lerper = new LerpHandler_Float();
		if (WillLerpOn)
		{
			lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 1.5f);
		}
		swiperhand = new SwiperHand(PointingLeft);
	}

	public void UpdateSwiper(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
		UpdateColours(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		swiperhand.UpdateSwiperHand(DeltaTime);
	}

	public void DrawSwiper(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet, vLocation + new Vector2(0f, lerper.Value), scale, 0f);
		swiperhand.DrawSwiperHand(pointspritebatch, vLocation + new Vector2(0f, lerper.Value));
	}
}
