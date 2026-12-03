using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.NewWave;

internal class NewWaveLogomanager : GameObject
{
	private string WAVEText;

	private string WAVETEXT2;

	private LerpHandler_Float lerper;

	private float Timer;

	public bool IsComplete;

	public NewWaveLogomanager()
	{
		scale = 6f;
		WAVEText = "NEW JOURNEY!";
		WAVETEXT2 = "WAVE: " + (WaveWrapManager.CurrentWave + 2) + " STARTED";
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1024f, 3f);
		Timer = 0f;
		IsComplete = false;
		vLocation = new Vector2(512f, 200f);
		SetColours(TargetColoursOnly: false, 0.2f, 1f, 1f, 1f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void UpdateNewWaveLogomanager(float DeltaTime)
	{
		Timer += DeltaTime;
		if (Timer > 3f)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		if (lerper.Value == 1024f)
		{
			IsComplete = true;
		}
		UpdateColours(DeltaTime);
	}

	public void DrawNewWaveLogomanager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(WAVEText, 12f, vLocation + new Vector2(0f - lerper.Value, 0f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		TextFunctions.DrawJustifiedText(WAVETEXT2, 6f, vLocation + new Vector2(0f, 100f) + new Vector2(lerper.Value, 0f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
	}
}
