using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class VolumeDisplayer : GameObject
{
	private GameObject VerticalBar;

	private Vector2 VerticalBarScale;

	private float VerticalBarIncrement;

	private Vector2 FrameSize;

	private GameObject Base;

	public VolumeDisplayer()
	{
		VerticalBar = new GameObject();
		VerticalBar.DrawRect = Game1.WHitePixelRect;
		VerticalBar.DrawOrigin = new Vector2(0.5f, 1f);
		VerticalBar.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		VerticalBarScale = new Vector2(15f, 0f);
		VerticalBarIncrement = 8f;
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		FrameSize = new Vector2(100f, 50f);
		SetAllColours(ColourData.PaleBrownTextColourForRouteIcons.X, ColourData.PaleBrownTextColourForRouteIcons.Y, ColourData.PaleBrownTextColourForRouteIcons.Z);
		Base = new GameObject();
		Base.DrawRect = Game1.WHitePixelRect;
		Base.SetDrawOriginToCentre();
		Base.SetAllColours(Vector3.Zero);
	}

	public void DrawVolumeDisplayer(SpriteBatch pointspritebatch, float Value, Vector2 Position)
	{
		Base.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, FrameSize + new Vector2(6f, 6f));
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, FrameSize);
		int num = (int)Math.Round(Value * 5f);
		for (int i = 0; i < num; i++)
		{
			VerticalBar.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position + new Vector2(-60 + (i + 1) * 20, 20f), new Vector2(VerticalBarScale.X, VerticalBarIncrement * (float)(i + 1)));
		}
	}
}
