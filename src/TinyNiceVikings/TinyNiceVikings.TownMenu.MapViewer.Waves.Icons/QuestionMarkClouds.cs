using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

internal class QuestionMarkClouds : GameObject
{
	private DualSinOscillator oscillator;

	private Vector2 Anchor;

	public QuestionMarkClouds(int Index)
	{
		oscillator = new DualSinOscillator((float)Game1.Rnd.Next(5, 30) * 0.01f, (float)Game1.Rnd.Next(5, 30) * 0.01f, 4f, 2f);
		DrawRect = new Rectangle(288, 249, 44, 19);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		switch (Index)
		{
		case 1:
			Anchor = new Vector2(-8f, 12f);
			break;
		case 2:
			Anchor = new Vector2(20f, -20f);
			break;
		default:
			Anchor = new Vector2(-18f, -16f);
			break;
		}
	}

	public void UpdateQuestionMarkClouds(float DeltaTime)
	{
		oscillator.UpdateDualSinOscillator(DeltaTime);
		vLocation = Anchor + oscillator.CurrentOffset;
	}

	public void DrawQuestionMarkClouds(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
