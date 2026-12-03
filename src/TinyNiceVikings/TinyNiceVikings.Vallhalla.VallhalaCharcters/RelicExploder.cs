using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class RelicExploder
{
	private static List<BouncingExplodingThing> exploditingthings;

	private static Vector3 Clr0;

	private static Vector3 Clr1;

	private static Vector3 Clr2;

	private bool UseWorldSpace;

	public RelicExploder(Vector2 SpawnPositionInWorldSpace, bool _UseWorldSpace = true, float Ground = 0f, bool HasShield = false)
	{
		UseWorldSpace = _UseWorldSpace;
		SpawnPositionInWorldSpace.Y -= 20f;
		Clr0 = new Vector3(0.94509804f, 0.9137255f, 16f / 85f);
		Clr1 = new Vector3(0.8156863f, 0.6901961f, 0.35686275f);
		Clr2 = new Vector3(2f / 3f, 41f / 85f, 0.24313726f);
		if (HasShield)
		{
			Clr0 = new Vector3(0.94509804f, 0.9137255f, 0.9411765f);
			Clr1 = new Vector3(0.7372549f, 0.6901961f, 40f / 51f);
			Clr2 = new Vector3(0.47058824f, 41f / 85f, 50f / 51f);
		}
		if (exploditingthings == null)
		{
			exploditingthings = new List<BouncingExplodingThing>();
			for (int i = 0; i < 50; i++)
			{
				exploditingthings.Add(new BouncingExplodingThing(Game1.WHitePixelRect));
			}
		}
		else
		{
			for (int j = 0; j < exploditingthings.Count; j++)
			{
				exploditingthings[j].bActive = false;
			}
		}
		for (int k = 0; k < exploditingthings.Count; k++)
		{
			exploditingthings[k].SpawnBouncingExploditingThing(SpawnPositionInWorldSpace, Game1.Rnd, 3f, 12f, -250, -50, -100, 100, Ground);
			switch (Game1.Rnd.Next(0, 4))
			{
			case 0:
				exploditingthings[k].SetColours(TargetColoursOnly: false, 0.1f * (float)Game1.Rnd.Next(10, 100), Clr0.X, Clr0.Y, Clr0.Z, 1f, 1f, 1f);
				break;
			case 1:
				exploditingthings[k].SetColours(TargetColoursOnly: false, 0.1f * (float)Game1.Rnd.Next(10, 100), Clr1.X, Clr1.Y, Clr1.Z, 1f, 1f, 1f);
				break;
			case 2:
				exploditingthings[k].SetColours(TargetColoursOnly: false, 0.1f * (float)Game1.Rnd.Next(10, 100), Clr2.X, Clr2.Y, Clr2.Z, 1f, 1f, 1f);
				break;
			case 3:
				exploditingthings[k].SetColours(TargetColoursOnly: false, 0.1f * (float)Game1.Rnd.Next(10, 100), 0.9f, 0.9f, 0.9f, 1f, 1f, 1f);
				break;
			default:
				exploditingthings[k].SetColours(TargetColoursOnly: false, 0.1f * (float)Game1.Rnd.Next(10, 100), 0.9f, 0.1f, 0.1f, 1f, 1f, 1f);
				break;
			}
		}
	}

	public void UpdateRelicExploder(float DeltaTime)
	{
		for (int i = 0; i < exploditingthings.Count; i++)
		{
			exploditingthings[i].UpdateBouncingExplodingThing(DeltaTime);
		}
	}

	public void DrawRelicExploder(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < exploditingthings.Count; i++)
		{
			exploditingthings[i].DrawBouncingExplodingThing(pointspritebatch, AssetContainer.SpriteSheet, UseWorldSpace);
		}
	}
}
