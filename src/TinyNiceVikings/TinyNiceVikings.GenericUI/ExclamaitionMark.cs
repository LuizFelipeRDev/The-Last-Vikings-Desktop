using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class ExclamaitionMark : GameObject
{
	private float Timer;

	public ExclamaitionMark(Vector2 PositionInWorldSpace)
	{
		DrawRect = new Rectangle(260, 53, 4, 16);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = PositionInWorldSpace;
		vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateExclamaitionMark(float DeltaTime)
	{
		Timer += DeltaTime;
		if (bActive)
		{
			if (Timer > 0.4f)
			{
				bActive = false;
				Timer -= 0.4f;
			}
		}
		else if (Timer > 0.2f)
		{
			bActive = true;
			Timer -= 0.2f;
		}
	}

	public void DrawExclamaitionMark(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
		}
	}
}
