using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Vallhalla.ValhallaData;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class VSun
{
	private GameObject Sun;

	private GameObject Ring0;

	private GameObject Ring1;

	public VSun()
	{
		Sun = new GameObject();
		Sun.DrawRect = ValahallaData.GetSunRectangle(0);
		Sun.scale = 2f;
		Sun.SetDrawOriginToCentre();
		Ring0 = new GameObject();
		Ring0.DrawRect = ValahallaData.GetSunRectangle(1);
		Ring0.scale = 2f;
		Ring0.SetDrawOriginToCentre();
		Ring1 = new GameObject();
		Ring1.DrawRect = ValahallaData.GetSunRectangle(1);
		Ring1.scale = 2f;
		Ring1.SetDrawOriginToCentre();
		Sun.vLocation = new Vector2(-100f, -100f);
		Vector2 vector = new Vector2(200f, 200f);
		Ring0.vLocation = Sun.vLocation + vector;
		Ring1.vLocation = Ring0.vLocation + vector;
	}

	public void UpdateVSun()
	{
	}

	public void DrawVSun(SpriteBatch pointspritebatch)
	{
		Sun.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		Ring0.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		Ring1.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
	}
}
