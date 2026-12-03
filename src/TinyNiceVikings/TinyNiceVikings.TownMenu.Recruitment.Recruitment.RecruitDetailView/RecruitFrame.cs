using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment.RecruitDetailView;

internal class RecruitFrame : GameObject
{
	private GameObject OtherObj;

	private Vector2 vScale;

	public RecruitFrame()
	{
		DrawRect = new Rectangle(937, 778, 73, 38);
		scale = 3f;
		DrawOrigin.Y = 19f;
		vScale = new Vector2(150f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		OtherObj = new GameObject();
		OtherObj.DrawRect = new Rectangle(937, 778, 1, 11);
		OtherObj.DrawOrigin.Y = DrawOrigin.Y;
	}

	public void UpdateRecruitFrame()
	{
	}

	public void DrawRecruitFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		OtherObj.Draw(pointspritebatch, AssetContainer.UISheet, Offset, vScale);
	}
}
