using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.TownMenu.VillageData;

namespace TinyNiceVikings.TownMenu.World.Sky;

internal class GreenStar : GameObject
{
	private DualSinOscillator smalloscilator;

	private DualSinOscillator BigOscillator;

	private Vector2 Anchor;

	public GreenStar(Vector2 _Anchor)
	{
		Anchor = _Anchor;
		DrawRect = new Rectangle(42, 28, 13, 13);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = LayerZero.GetGreenStarSpawn();
		smalloscilator = new DualSinOscillator((float)Game1.Rnd.Next(5, 20) * 0.01f, (float)Game1.Rnd.Next(5, 20) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
		SetZDepth((float)Game1.Rnd.Next(40, 70) * 0.01f);
		BigOscillator = new DualSinOscillator((float)Game1.Rnd.Next(5, 20) * 0.01f, (float)Game1.Rnd.Next(5, 20) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
	}

	public void UpdateGreenStar(float DeltaTime)
	{
		smalloscilator.UpdateDualSinOscillator(DeltaTime);
		BigOscillator.UpdateDualSinOscillator(DeltaTime);
		vLocation = Anchor + smalloscilator.CurrentOffset + BigOscillator.CurrentOffset;
	}

	public void DrawGreenStar(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: true);
	}
}
