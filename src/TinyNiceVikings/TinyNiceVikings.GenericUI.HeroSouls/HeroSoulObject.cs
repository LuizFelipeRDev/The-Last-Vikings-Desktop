using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI.HeroSouls;

internal class HeroSoulObject : GameObject
{
	public HeroSoulObject(bool IsSmallStone)
	{
		if (IsSmallStone)
		{
			DrawRect = new Rectangle(957, 646, 10, 10);
		}
		else
		{
			DrawRect = new Rectangle(395, 128, 18, 18);
		}
		SetDrawOriginToCentre();
		scale = 3f;
	}

	public void UpdateHeroSoulObject(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawHeroSoulObject(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
