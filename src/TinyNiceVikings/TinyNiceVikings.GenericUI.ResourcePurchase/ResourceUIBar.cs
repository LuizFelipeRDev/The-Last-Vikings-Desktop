using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class ResourceUIBar
{
	private UI_Bar uibar;

	public ResourceUIBar(int Cost, int AvailableResource, float Scale)
	{
		uibar = new UI_Bar(3f, new Vector2(30f, 7f), Game1.WHitePixelRect, Vector2.Zero);
		uibar.SetFullness((float)AvailableResource / (float)Cost);
		if (AvailableResource >= Cost)
		{
			ColourData.SetGreenBar(uibar);
		}
		else
		{
			ColourData.SetOrangeBar(uibar);
		}
		uibar.vLocation.Y += Scale * 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateResourceUIBar(float DeltaTime)
	{
	}

	public void DrawResourceUIBar(SpriteBatch pointspritebatch, Vector2 Position)
	{
		uibar.DrawUI_Bar(pointspritebatch, Position, AssetContainer.SpriteSheet);
	}
}
