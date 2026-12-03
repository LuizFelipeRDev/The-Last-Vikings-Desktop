using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.Chain;

internal class ChainIcon : GameObject
{
	public bool IsAlreadyLitUp;

	private float ActiveTimer;

	public ChainIcon(int Index)
	{
		IsAlreadyLitUp = false;
		DrawRect = new Rectangle(216, 288, 17, 18);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = new Vector2(800f, 30f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		vLocation.X += Index * 60;
		SetAlpha(AlphaTargetOnly: false, 0f, 0.1f, 0.1f);
	}

	public void ActivateThisIcon()
	{
		IsAlreadyLitUp = true;
		SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 1f);
	}

	public void Reset()
	{
		IsAlreadyLitUp = false;
		SetColours(TargetColoursOnly: true, 0.2f, 0f, 0f, 0f, 1f, 1f, 1f);
		SetAlpha(AlphaTargetOnly: true, 0.1f, 0.1f, 0.1f);
	}

	public void FireOffCombo()
	{
		ActiveTimer = 3f;
	}

	public void DeactivateThisIcon()
	{
		IsAlreadyLitUp = false;
		SetAlpha(AlphaTargetOnly: true, 1f, 1f, 0.1f);
		SetColours(TargetColoursOnly: true, 0.1f, 1f, 1f, 1f, 1f, 0f, 0f);
	}

	public void UpdateChainIcon(float DeltaTime)
	{
		if (ActiveTimer > 0f)
		{
			ActiveTimer -= DeltaTime;
			ColourCycle(0.1f, 1f, 1f, 1f, 0f, 0f, 1f);
			if (ActiveTimer <= 0f)
			{
				Reset();
				SetAllColours(1f, 1f, 1f);
			}
		}
		UpdateColours(DeltaTime);
	}

	public void DrawChainIcon(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet);
	}
}
