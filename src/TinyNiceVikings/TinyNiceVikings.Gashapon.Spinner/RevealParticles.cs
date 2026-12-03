using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;

namespace TinyNiceVikings.Gashapon.Spinner;

internal class RevealParticles
{
	private List<ExplodingThing> explodingthings;

	private bool HasExploded;

	public RevealParticles()
	{
		explodingthings = new List<ExplodingThing>();
		for (int i = 0; i < 40; i++)
		{
			ExplodingThing item = new ExplodingThing(Game1.WHitePixelRect, Game1.Rnd);
			explodingthings.Add(item);
		}
	}

	public void StartExplosion(Vector2 Location)
	{
		HasExploded = true;
		Vector2 gravityDirection = new Vector2(0f, 1f);
		foreach (ExplodingThing explodingthing in explodingthings)
		{
			explodingthing.SpawnExplodingShit(Location, gravityDirection, Game1.Rnd, 2f, 10f, 200f, 1100f, 300f);
			explodingthing.SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, (float)Game1.Rnd.Next(150, 200) / 255f, (float)Game1.Rnd.Next(120, 160) / 255f, (float)Game1.Rnd.Next(30, 65) / 255f);
		}
	}

	public void Updateexplodingthings(float DeltaTime)
	{
		if (!HasExploded)
		{
			return;
		}
		foreach (ExplodingThing explodingthing in explodingthings)
		{
			explodingthing.updateExplodingShit(DeltaTime);
		}
	}

	public void DrawExplodingThings(SpriteBatch pointspritebatch)
	{
		if (!HasExploded)
		{
			return;
		}
		foreach (ExplodingThing explodingthing in explodingthings)
		{
			explodingthing.DrawExplodingThing(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero);
		}
	}
}
