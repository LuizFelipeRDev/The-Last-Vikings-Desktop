using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

internal class PortalEdge : GameObject
{
	private float RotationSpeed;

	private bool IsSpinning;

	private Vector2 vScale;

	private DualSinOscillator dualsinoscillator;

	public PortalEdge(int Index, float ParentScale)
	{
		DrawRect = new Rectangle(711, 451, 92, 92);
		vScale = new Vector2(ParentScale, ParentScale);
		SetDrawOriginToCentre();
		if (Index == 0)
		{
			SetAllColours(0.79607844f, 0.29411766f, 77f / 85f);
			RotationSpeed = Game1.Rnd.Next(-50, -30);
			SetAlpha(0.9f);
		}
		if (Index == 1)
		{
			SetAllColours(0.93f, 0.3f, 0.97f);
			RotationSpeed = Game1.Rnd.Next(30, 50);
			SetAlpha(0.6f);
		}
		if (Index == 2)
		{
			SetAllColours(0.96f, 0.5f, 0.99f);
			RotationSpeed = Game1.Rnd.Next(-50, -30);
			SetAlpha(0.4f);
		}
		if (Index == 3)
		{
			SetAllColours(1f, 1f, 1f);
			RotationSpeed = Game1.Rnd.Next(30, 50);
			vScale = new Vector2(ParentScale * 0.95f, ParentScale * 0.95f);
			SetAlpha(0.3f);
		}
		RotationSpeed *= 0.02f;
		dualsinoscillator = new DualSinOscillator((float)Game1.Rnd.Next(50, 70) * 0.01f, (float)Game1.Rnd.Next(50, 70) * 0.01f, 3f, 3f);
	}

	public void UpdatePortalEdge(float DeltaTime, Vector2 EntireWidth)
	{
		if (!IsSpinning && EntireWidth.X >= 1f)
		{
			IsSpinning = true;
		}
		if (IsSpinning)
		{
			Rotation += DeltaTime * RotationSpeed;
			dualsinoscillator.UpdateDualSinOscillator(DeltaTime);
		}
	}

	public void DrawPortalEdge(SpriteBatch pointspritebatch, Vector2 Position, Vector2 EntireWidth)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Position + dualsinoscillator.CurrentOffset, vScale * EntireWidth);
	}
}
