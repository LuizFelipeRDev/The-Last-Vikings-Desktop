using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class LeftSliderSixSlice
{
	private GameObject RightBar;

	private GameObject FillSpace;

	private Vector2 RightBarScale;

	private Vector2 CentreScale;

	public LeftSliderSixSlice(float Width)
	{
		FillSpace = new GameObject();
		FillSpace.DrawRect = new Rectangle(198, 7, 1, 1);
		CentreScale = new Vector2(Width + 1f, Sengine.ReferenceScreenRes.Y);
		RightBar = new GameObject();
		RightBar.DrawRect = new Rectangle(223, 4, 3, 1);
		RightBar.vLocation.X = Width;
		RightBarScale = new Vector2(3f, Sengine.ReferenceScreenRes.Y);
	}

	public void DrawLeftSliderSixSlice(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		FillSpace.Draw(pointspritebatch, AssetContainer.UISheet, Offset, CentreScale);
		RightBar.Draw(pointspritebatch, AssetContainer.UISheet, Offset, RightBarScale);
	}
}
