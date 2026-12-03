using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class JoyPlinth : AnimatedGameObject
{
	private LerpHandler_Float lerper;

	private float TimeDelayBeforeStartAnimation;

	public JoyPlinth(float Y)
	{
		DrawRect = new Rectangle(0, 119, 132, 74);
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(300f, Y);
		SetUpAnimation(DrawRect, 5, StartOnRandomFrame: false, 0.05f, 0.08f, Game1.Rnd);
		PlayOnlyOnce = true;
		IsAnimating = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		SetAllColours(0.7f, 0.7f, 0.7f);
	}

	public void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public void DoAction()
	{
		SetColours(TargetColoursOnly: true, 0.3f, 0f, 0f, 1f, 1f, 1f, 1f);
		TimeDelayBeforeStartAnimation = 0.4f;
		IsAnimating = true;
	}

	public void UpdateJoyPlinth(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		if (TimeDelayBeforeStartAnimation > 0f)
		{
			TimeDelayBeforeStartAnimation -= DeltaTime;
		}
		else
		{
			UpdateAnimation(DeltaTime);
		}
		UpdateColours(DeltaTime);
	}

	public void DrawJoyPlinth(SpriteBatch pointsritebatch, Vector2 LerpOffset)
	{
		Draw(pointsritebatch, AssetContainer.UISheetThree, LerpOffset + new Vector2(lerper.Value, 0f));
	}
}
