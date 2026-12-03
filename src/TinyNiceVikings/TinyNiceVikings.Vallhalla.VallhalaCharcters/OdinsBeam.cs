using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class OdinsBeam
{
	private CentreBeam beam;

	private Vector2 Pos;

	private Vector2 PositionToDraw;

	private GameObject CyanBeam;

	private bool Active;

	private Vector2 Offset;

	private bool BeamHasReachedFloor;

	private float Timer;

	private Vector2 WidthScale;

	private float WaitTimer;

	private bool TelportingAway;

	private bool IsComplete;

	public bool TeleportAwayIsComplete;

	public OdinsBeam(Character Odincharacter)
	{
		beam = new CentreBeam(2f);
		Pos = Odincharacter.vLocation;
		CyanBeam = new GameObject();
		CyanBeam.DrawRect = new Rectangle(278, 1, 33, 1);
		CyanBeam.scale = 2f;
		CyanBeam.SetDrawOriginToCentre();
		CyanBeam.DrawOrigin.Y = 1f;
		Active = false;
		beam.vscale.Y = 1000f;
		Offset = new Vector2(0f, -2000f);
		BeamHasReachedFloor = false;
		IsComplete = false;
		WidthScale = new Vector2(0f, 1f);
		TelportingAway = false;
	}

	public void TeleportAway()
	{
		TelportingAway = true;
		Active = true;
		WidthScale.X = 0f;
		beam.vscale.Y = 0f;
	}

	public void UpdateOdinsBeam(float DeltaTime, bool HideMiniOdinNow, out bool TeleportOdinIn, out bool TeleportComplete)
	{
		TeleportOdinIn = false;
		TeleportComplete = false;
		if (HideMiniOdinNow)
		{
			Active = true;
		}
		if (Active && !IsComplete)
		{
			Timer += DeltaTime;
			if (Timer > 0.4f)
			{
				PositionToDraw = RenderMath.TranslateWorldSpaceToScreenSpace(Pos);
				beam.UpdateCentreBeam(DeltaTime);
				if (!BeamHasReachedFloor)
				{
					Offset.Y += 6000f * DeltaTime;
					WidthScale.X += DeltaTime * 2f;
					if (WidthScale.X > 1f)
					{
						WidthScale.X = 1f;
					}
					if (Offset.Y > 0f)
					{
						Offset.Y = 0f;
						TeleportOdinIn = true;
						BeamHasReachedFloor = true;
					}
				}
			}
			if (!BeamHasReachedFloor)
			{
				return;
			}
			WaitTimer += DeltaTime;
			if (WaitTimer > 0.3f)
			{
				beam.vscale.Y -= DeltaTime * 5000f;
				WidthScale.X -= DeltaTime * 2f;
				if (WidthScale.X < 0f)
				{
					WidthScale.X = 0f;
				}
				if (beam.vscale.Y < 0f)
				{
					beam.vscale.Y = 0f;
				}
				if (beam.vscale.Y == 0f && WidthScale.X == 0f)
				{
					TeleportComplete = true;
					IsComplete = true;
				}
			}
		}
		else if (Active && TelportingAway)
		{
			WidthScale.X += DeltaTime * 2.5f;
			if (WidthScale.X > 1f)
			{
				WidthScale.X = 1f;
			}
			if (beam.vscale.Y < 1024f)
			{
				beam.vscale.Y += 4000f * DeltaTime;
			}
			else
			{
				Offset.Y -= 6000f * DeltaTime;
			}
			if (Offset.Y < -1024f)
			{
				TeleportAwayIsComplete = true;
			}
		}
	}

	public void DrawOdinsBeam(SpriteBatch pointspritebatch)
	{
		if (Active && Timer > 0.4f && (!IsComplete || TelportingAway))
		{
			CyanBeam.Draw(pointspritebatch, AssetContainer.UISheetTwo, PositionToDraw + Offset, beam.vscale * WidthScale);
			beam.DrawCentreBeam(pointspritebatch, PositionToDraw + Offset);
		}
	}
}
