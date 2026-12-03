using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class SelectedIcon : GameObject
{
	private float BaseScale;

	private float OscillatorTime;

	private float SinValue;

	public SelectedIcon()
	{
		DrawRect = new Rectangle(639, 173, 29, 29);
		SetDrawOriginToCentre();
		BaseScale = SceneData.PixelScale;
	}

	public void UpdateSelectedIcon(float DeltaTime)
	{
		ColourCycle(1f, 1f, 1f, 1f, ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
		AlphaCycle(0.25f, 0.5f, 0.5f);
		UpdateColours(DeltaTime);
		SinValue = SinOscillator.OscillateWithSin(ref OscillatorTime, 2f, DeltaTime);
		scale = BaseScale + (SinValue * 0.2f + 0.2f);
	}

	public void DrawSelectedIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
