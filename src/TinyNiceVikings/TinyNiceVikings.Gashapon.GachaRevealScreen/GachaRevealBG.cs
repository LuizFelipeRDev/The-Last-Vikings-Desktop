using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen;

internal class GachaRevealBG : GameObject
{
	private Vector2 vscale;

	private GameObject blackwall;

	public GachaRevealBG(RarityDropType droptype)
	{
		DrawRect = new Rectangle(1022, 0, 1, 600);
		vscale = new Vector2(1024f, Sengine.ReferenceScreenRes.Y / 600f);
		SetAllColours(ColourData.GetRarityColour(droptype));
		blackwall = new GameObject();
		blackwall.DrawRect = Game1.WHitePixelRect;
		blackwall.SetAllColours(Vector3.Zero);
	}

	public void DrawGachaRevealBG(SpriteBatch pointspritebatch, Vector2 DrawOffsetForExit)
	{
		blackwall.Draw(pointspritebatch, AssetContainer.SpriteSheet, DrawOffsetForExit, Sengine.ReferenceScreenRes);
		Draw(pointspritebatch, AssetContainer.UISheetThree, DrawOffsetForExit, vscale);
	}
}
