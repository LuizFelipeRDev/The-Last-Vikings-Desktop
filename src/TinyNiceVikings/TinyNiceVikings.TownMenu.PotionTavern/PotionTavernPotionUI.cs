using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.PotionTavern;

internal class PotionTavernPotionUI : GameObject
{
	public PotionTavernPotionUI(int Index)
	{
		DrawRect = new Rectangle(689, 841, 43, 161);
		scale = SceneData.PixelScale;
		switch (Index)
		{
		case 1:
			vLocation = new Vector2(150f, Sengine.ReferenceScreenRes.Y - 633f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
			break;
		case 2:
			vLocation = new Vector2(354f, Sengine.ReferenceScreenRes.Y - 633f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
			break;
		case 3:
			vLocation = new Vector2(558f, Sengine.ReferenceScreenRes.Y - 633f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
			break;
		default:
			vLocation = new Vector2(762f, Sengine.ReferenceScreenRes.Y - 633f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
			break;
		}
	}

	public void UpdatePotionTavernPotionUI(float DeltaTime)
	{
	}

	public void DrawPotionTavernPotionUI(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
	}
}
