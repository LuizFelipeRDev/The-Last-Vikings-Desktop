using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.Vallhalla;

internal class HeroStarManager
{
	private GameObject BigStar;

	private float BigStarTargetScale;

	private DualSinOscillator dualsinoscillator;

	private float BigStartRotSpeed;

	private float BiStarScaleSpeed;

	private float OscilattorMultiplier;

	private Vector2 Location;

	private LerpHandler_Vector2 lerper;

	private bool IsLerpingInToSky;

	private float TargetOscilationMultiplier;

	private bool IsReviving;

	private Vector2 OrigiginalLocation;

	private bool HasInitiatedFinalStepTopRevive;

	public HeroStarManager(Character heroguy)
	{
		IsReviving = false;
		BigStar = new GameObject();
		BigStar.DrawRect = new Rectangle(995, 992, 29, 29);
		BigStar.SetDrawOriginToCentre();
		BigStar.scale = 0f;
		heroguy.SetColours(TargetColoursOnly: true, 1f, 0f, 0f, 0f, 0f, 0f, 0f);
		heroguy.SetAlpha(AlphaTargetOnly: true, 1f, 2f, 0f);
		Location = heroguy.vLocation;
		Location.Y -= (float)heroguy.DrawRect.Height * 0.5f * heroguy.scale;
		OrigiginalLocation = Location;
		dualsinoscillator = new DualSinOscillator(1f, 1.3f);
		BigStartRotSpeed = 9f;
		BigStarTargetScale = 3f;
		BiStarScaleSpeed = 0.1f;
		OscilattorMultiplier = 1f;
		TargetOscilationMultiplier = 2f;
		lerper = new LerpHandler_Vector2();
		lerper.SetLerp(SetStartingSize: true, Location, new Vector2(Game1.Rnd.Next(-400, 100), -600f), 0.2f);
		IsLerpingInToSky = false;
		HasInitiatedFinalStepTopRevive = false;
	}

	public void Revive()
	{
		lerper.SetLerp(SetStartingSize: false, Vector2.Zero, OrigiginalLocation, 0.3f);
		IsReviving = true;
		BigStarTargetScale = 3f;
	}

	public void UpdateHeroStarManager(Character heroguy, float DeltaTime)
	{
		heroguy.UpdateColours(DeltaTime);
		BigStar.Rotation += BigStartRotSpeed * DeltaTime;
		if (BigStarTargetScale != BigStar.scale)
		{
			BigStar.scale += (BigStarTargetScale - BigStar.scale) * BiStarScaleSpeed;
			if (BigStar.scale > 2.95f && BigStarTargetScale == 3f)
			{
				BigStarTargetScale = 1f;
				IsLerpingInToSky = true;
				TargetOscilationMultiplier = 0f;
			}
		}
		if (OscilattorMultiplier != TargetOscilationMultiplier)
		{
			OscilattorMultiplier += (TargetOscilationMultiplier - OscilattorMultiplier) * 0.1f;
		}
		dualsinoscillator.UpdateDualSinOscillator(DeltaTime);
		if (IsLerpingInToSky)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (BigStartRotSpeed > 0.2f && (lerper.Value - lerper.TargetValue).Length() < 10f)
			{
				BigStartRotSpeed -= (BigStartRotSpeed - 2f) * 0.01f;
			}
		}
		if (IsReviving && !HasInitiatedFinalStepTopRevive && (lerper.Value - lerper.TargetValue).Length() < 10f)
		{
			heroguy.SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 1f);
			heroguy.SetColours(TargetColoursOnly: true, 0.5f, 1f, 1f, 1f, 1f, 1f, 1f);
			BigStarTargetScale = 0f;
			HasInitiatedFinalStepTopRevive = true;
		}
		Location = lerper.Value;
	}

	public void DrawHeroStarManager(SpriteBatch pointspritebatch)
	{
		if (BigStar.scale > 0.02f)
		{
			BigStar.vLocation = Location + dualsinoscillator.CurrentOffset * OscilattorMultiplier;
			BigStar.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		}
	}
}
