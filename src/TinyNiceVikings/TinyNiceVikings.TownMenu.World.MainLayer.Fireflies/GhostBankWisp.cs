using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.World.MainLayer.Fireflies;

internal class GhostBankWisp : GameObject
{
	private DualSinOscillator smalloscilator;

	private DualSinOscillator BigOscillator;

	private Vector2 Anchor;

	public GhostBankWisp()
	{
		DrawRect = new Rectangle(79, 0, 9, 9);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		Anchor = new Vector2(Game1.Rnd.Next(-5700, -5370), Game1.Rnd.Next(-160, 0));
		vLocation = Anchor;
		smalloscilator = new DualSinOscillator((float)Game1.Rnd.Next(10, 15) * 0.01f, (float)Game1.Rnd.Next(10, 15) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
		SetZDepth((float)Game1.Rnd.Next(0, 30) * 0.01f);
		BigOscillator = new DualSinOscillator((float)Game1.Rnd.Next(10, 15) * 0.01f, (float)Game1.Rnd.Next(10, 15) * 0.01f, (float)Game1.Rnd.Next(100, 300) * 0.1f, (float)Game1.Rnd.Next(100, 300) * 0.1f);
	}

	public void UpdateGhostBankWisp(float DeltaTime)
	{
		smalloscilator.UpdateDualSinOscillator(DeltaTime);
		BigOscillator.UpdateDualSinOscillator(DeltaTime);
		vLocation = Anchor + smalloscilator.CurrentOffset + BigOscillator.CurrentOffset;
	}

	public void DrawGhostBankWisp(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
