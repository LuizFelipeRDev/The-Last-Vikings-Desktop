using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class AttackSwords : GameObject
{
	private float Alpha;

	public AttackSwords()
	{
		DrawRect = new Rectangle(115, 106, 73, 18);
		scale = SceneData.PixelScale;
		vLocation = new Vector2(0f, 116f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		SetDrawOriginToCentre();
	}

	public void SetAlphaOnSpaen(bool HasBeenClaimed, bool Usingbarricadehint, bool UsingTackerIcon)
	{
		Alpha = 1f;
		SetAllColours(1f, 1f, 1f);
		if (HasBeenClaimed && !Usingbarricadehint && !UsingTackerIcon)
		{
			SetAllColours(0.7f, 0.7f, 0.7f);
			Alpha = 0.5f;
		}
	}

	public void UpdateAttackSwords(float DeltaTime)
	{
	}

	public void DrawAttackSwords(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha)
	{
		fAlpha = BoxAlpha * Alpha;
		Draw(pointspritebatch, AssetContainer.UISheet, CenterOfBox);
	}
}
