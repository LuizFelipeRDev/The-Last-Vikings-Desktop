using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.PotionTavern;

internal class PotionTavernFrame : GameObject
{
	private GameObject MockUpTavernFrame;

	public PotionTavernFrame()
	{
		MockUpTavernFrame = new GameObject();
		MockUpTavernFrame.DrawRect = new Rectangle(3, 768, 342, 256);
		MockUpTavernFrame.scale = SceneData.PixelScale;
		MockUpTavernFrame.DrawOrigin.Y = MockUpTavernFrame.DrawRect.Height - (int)SceneData.FloorHeight;
		MockUpTavernFrame.vLocation.Y = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
	}

	public void UpdateTavernFrame(float DeltaTime, Player player, Vector2 Offset)
	{
	}

	public void DrawTavernFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		MockUpTavernFrame.Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
	}
}
