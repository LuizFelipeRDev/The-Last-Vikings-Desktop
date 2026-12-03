using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.Events.HUD.PowerBar;

internal class PowerBarBG
{
	private GameObject CentrePice;

	private Vector2 CentreScale;

	private GameObject TopPiece;

	private Vector2 TopScale;

	private GameObject BottomPiece;

	private Vector2 BottomScale;

	private GameObject EndFrame;

	public LerpHandler_Float lerper;

	private Vector2 LateralScaleMultiplier;

	private GameObject Text;

	private string TextString;

	private float HoldTime;

	private float Timer;

	private bool Active;

	private bool ClrFliped;

	public PowerBarBG()
	{
		Active = false;
		CentrePice = new GameObject();
		CentrePice.DrawRect = new Rectangle(125, 444, 1, 1);
		CentrePice.SetDrawOriginToCentre();
		CentreScale = new Vector2(1024f, 0f);
		CentrePice.SetAlpha(0.3f);
		TopPiece = new GameObject();
		TopPiece.DrawRect = new Rectangle(120, 429, 1, 2);
		TopPiece.DrawOrigin = new Vector2(0.5f, 2f);
		TopScale = new Vector2(1024f, 3f);
		BottomPiece = new GameObject();
		BottomPiece.DrawRect = new Rectangle(130, 464, 1, 2);
		BottomPiece.DrawOrigin = new Vector2(0.5f, 0f);
		BottomScale = new Vector2(1024f, 3f);
		lerper = new LerpHandler_Float();
		LateralScaleMultiplier = new Vector2(0f, 1f);
		Text = new GameObject();
		Text.SetAllColours(ColourData.GoldTextColour);
		Text.scale = 12f;
		Text.vLocation.Y += 10f;
		Text.vLocation.X = 512f;
	}

	public void StartOpening(int Wave)
	{
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f, ForceResetSpeed: true);
		TextString = "WAVE " + Wave;
		Timer = 2f;
		Active = true;
		ClrFliped = false;
		Text.SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdatePowerBarBG(float DeltaTime)
	{
		if (!Active)
		{
			return;
		}
		if (Timer > 0f)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				lerper.SetLerp(SetStartingSize: false, 1f, 0f, 3f, ForceResetSpeed: true);
			}
		}
		lerper.UpdateLerpHandler(DeltaTime);
		CentrePice.UpdateColours(DeltaTime);
		BottomPiece.UpdateColours(DeltaTime);
		TopPiece.UpdateColours(DeltaTime);
		CentreScale = new Vector2(1024f, lerper.Value * 100f);
		LateralScaleMultiplier.X = Math.Max(0f, lerper.Value * 1024f * 2f);
		LateralScaleMultiplier.Y = 1f;
		if (lerper.TargetValue > 0f && lerper.Value > 0.8f)
		{
			if (Text.fTargetAlpha < 1f)
			{
				Text.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
			}
			if (!ClrFliped)
			{
				ClrFliped = true;
				Text.SetColours(TargetColoursOnly: false, 0.8f, 1f, 1f, 1f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
			}
		}
		else if (lerper.TargetValue < 1f && lerper.Value < 1f)
		{
			if (Text.fTargetAlpha > 0f)
			{
				Text.SetAlpha(AlphaTargetOnly: false, 0.2f, 1f, 0f);
			}
			if (lerper.Value < 0.01f)
			{
				Active = false;
			}
		}
		Text.UpdateColours(DeltaTime);
	}

	public void DrawPowerBarBG(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			CentrePice.Draw(pointspritebatch, AssetContainer.UISheet, Offset + new Vector2(0f, lerper.Value * 0.5f), CentreScale * LateralScaleMultiplier);
			TopPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset + new Vector2(0f, lerper.Value * -0.5f * CentreScale.Y), TopScale * LateralScaleMultiplier);
			BottomPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset + new Vector2(0f, lerper.Value * 0.5f * CentreScale.Y), BottomScale * LateralScaleMultiplier);
			TextFunctions.DrawJustifiedText(TextString, Text.scale * lerper.Value, Text.vLocation + Offset, Text.GetColour(), Text.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
