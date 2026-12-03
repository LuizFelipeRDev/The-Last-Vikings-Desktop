using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class GoldReplenishmentIcon : GameObject
{
	private GameObject DarkOne;

	public GoldReplenishmentIcon(int Index)
	{
		DrawRect = new Rectangle(455, 192, 9, 6);
		SetDrawOriginToCentre();
		scale = 2f;
		vLocation = new Vector2((Index - 1) * 24, ((float)IconFrame.IconFrameBaseRect.Height * 0.5f * SceneData.PixelScale + 7f) * Sengine.ScreenRatioUpwardsMultiplier.Y);
		DarkOne = new GameObject();
		DarkOne.vLocation = vLocation;
		DarkOne.DrawRect = DrawRect;
		DarkOne.SetAllColours(0.03f, 0.03f, 0.03f);
		DarkOne.scale = scale;
		DarkOne.DrawOrigin = DrawOrigin;
	}

	public void UpdateGoldReplenishmentIcon()
	{
	}

	public void DrawGoldReplenishmentIcon(SpriteBatch pointspritebatch, Vector2 Offset, bool WillDrawFilledIn)
	{
		if (WillDrawFilledIn)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
		else
		{
			DarkOne.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
