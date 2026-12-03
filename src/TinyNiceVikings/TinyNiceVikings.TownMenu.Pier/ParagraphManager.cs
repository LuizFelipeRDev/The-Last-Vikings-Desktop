using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;

namespace TinyNiceVikings.TownMenu.Pier;

internal class ParagraphManager
{
	public ParagraphTeletext Tempparagraph;

	private Vector2 WorldPosition;

	public Vector2 TarnslatedWorldPosition;

	public ParagraphManager(string TextToSay, Vector2 WorldPos)
	{
		WorldPosition = WorldPos;
		Tempparagraph = new ParagraphTeletext(DrawWithaFrame: false);
		Tempparagraph.SetUpParagraph(new Vector2(0f, 0f), 0f, AssetContainer.GameFont, 2f, TextToSay, "XXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
	}

	public void UpdateParagraphManager(float DeltaTime)
	{
		Tempparagraph.UpdateParagraphTeleText(DeltaTime);
		TarnslatedWorldPosition = RenderMath.TranslateWorldSpaceToScreenSpace(WorldPosition);
	}

	public void DrawParagraphManager(SpriteBatch pointspritebatch)
	{
		Tempparagraph.DrawParagraphTeletext(AssetContainer.GameFont, pointspritebatch, TarnslatedWorldPosition);
	}
}
