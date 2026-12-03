using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class HackSilver : GameObject
{
	private List<HackSilverSparkle> sparkles;

	public HackSilver(float Scale)
	{
		DrawRect = new Rectangle(329, 0, 12, 12);
		scale = Scale;
		SetDrawOriginToCentre();
		sparkles = new List<HackSilverSparkle>();
		for (int i = 0; i < 15; i++)
		{
			HackSilverSparkle item = new HackSilverSparkle(Scale, DrawRect.Width);
			sparkles.Add(item);
		}
	}

	public void SetScale(float NewScale)
	{
		scale = NewScale;
		for (int i = 0; i < sparkles.Count; i++)
		{
			sparkles[i].SetScale(scale, DrawRect.Width);
		}
	}

	public void UpdateHackSilver(float DeltaTime)
	{
		for (int i = 0; i < sparkles.Count; i++)
		{
			sparkles[i].UpdateHackSilverSparkle(DeltaTime);
		}
	}

	public void DrawHackSilver(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		for (int i = 0; i < sparkles.Count; i++)
		{
			sparkles[i].DrawHackSilverSparkle(pointspritebatch, Offset + vLocation);
		}
	}
}
