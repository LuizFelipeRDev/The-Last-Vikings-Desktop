using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroIconFrame : GameObject
{
	internal static float FrameSize = 50f;

	public bool Selected;

	private PopLerper poplerper;

	private float BaseScale;

	public HeroIconFrame(EVOLUTIONTYPE status = EVOLUTIONTYPE.None, bool ScaleDownForUltraWide = false)
	{
		SetEvolution(status);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		if (ScaleDownForUltraWide)
		{
			scale *= Sengine.UltraWideSreenDownardsMultiplier;
		}
		BaseScale = scale;
		FrameSize = (float)DrawRect.Width * scale;
	}

	public void SetUpForPower()
	{
		DrawRect = new Rectangle(120, 925, 34, 34);
	}

	public void SetEvolution(EVOLUTIONTYPE status)
	{
		DrawRect = new Rectangle(112, 505, 34, 34);
		switch (status)
		{
		case EVOLUTIONTYPE.CanEvolveToLevelone:
			DrawRect = new Rectangle(346, 381, 34, 34);
			break;
		case EVOLUTIONTYPE.IsLevelOne:
			SetAllColours(1f, 1f, 0f);
			break;
		}
	}

	public void Select()
	{
		Selected = true;
		poplerper = new PopLerper(1f, 1.3f, 1.1f);
	}

	public void Deselect()
	{
		scale = BaseScale;
		Selected = false;
	}

	public void UpdateHeroIconFrame(float DeltaTime)
	{
		if (Selected)
		{
			poplerper.OnUpdate(DeltaTime);
		}
	}

	public void DrawHeroIconFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Selected)
		{
			scale = BaseScale * poplerper.CurrentValue;
		}
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		if (Selected)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + Offset, FrameSize, 0f, DrawInToRectangle: true, Game1.WHitePixelRect, FlashingAlpha.Fast.fAlpha * 0.1f, Color.White, new Vector2(0.5f, 0.5f));
		}
	}
}
