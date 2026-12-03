using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class SwiperHand : GameObject
{
	private Vector2 LerpOffset;

	private LerpHandler_Float lerper;

	private static float WidthOfLerp = 300f;

	private float Multiplier;

	private bool HasCompleted;

	public SwiperHand(bool PointingLeft)
	{
		DrawRect = new Rectangle(151, 780, 15, 25);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = 2f;
		SetAlpha(0f);
		lerper = new LerpHandler_Float();
		Multiplier = 1f;
		if (!PointingLeft)
		{
			Multiplier = -1f;
		}
		SetUp();
	}

	private void SetUp()
	{
		HasCompleted = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1f, -1f, 1f);
		SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 1f);
		WidthOfLerp = 100f;
	}

	public void UpdateSwiperHand(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		if (fAlpha == 1f && fTargetAlpha == 1f)
		{
			lerper.UpdateLerpHandler(DeltaTime * 1f);
		}
		if (lerper.Value == -1f && !HasCompleted)
		{
			HasCompleted = true;
			SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
		}
		if (HasCompleted && fAlpha == 0f)
		{
			SetUp();
		}
		LerpOffset = new Vector2(lerper.Value * Multiplier * WidthOfLerp, 0f);
	}

	public void DrawSwiperHand(SpriteBatch pointspritebatch, Vector2 ParentLocation)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet, ParentLocation + LerpOffset, scale, 0f);
	}
}
