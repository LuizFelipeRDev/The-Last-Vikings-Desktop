using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;

internal class HUD_Piece : GameObject
{
	public string TextToWrite;

	private LerpHandler_Float lerper;

	private float Delay;

	private float LerpOffTimer;

	private bool WaitingToLerpOff;

	private HUD_PieceBackground hudpieceBG;

	public Vector2 Offset;

	public bool LerpIsDone;

	public HUD_Piece(HUDPieceDataPair datapair, int Index)
	{
		Vector3 MiddleColor = Vector3.Zero;
		Vector3 FrameColour = Vector3.Zero;
		Vector3 FrameMiddleColour = Vector3.Zero;
		HUDPieceDataPair.GetColoursForHudPieceType(ref FrameColour, ref FrameMiddleColour, ref MiddleColor, datapair.hudpricetype);
		SetAllColours(MiddleColor);
		float targetSize = 400f;
		if (Index == 0)
		{
			vLocation.Y = 0f;
			targetSize = 450f;
		}
		else
		{
			vLocation.Y = 70 + Index * 60;
		}
		LerpIsDone = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, targetSize, 2f);
		TextToWrite = datapair.Description;
		if (TextToWrite == null)
		{
			TextToWrite = " ";
		}
		Delay = Index;
		Delay *= 0.1f;
		hudpieceBG = new HUD_PieceBackground(FrameColour, FrameMiddleColour);
		Offset = new Vector2(lerper.Value, 0f);
	}

	public HUD_Piece(string TextToDraw, int Index)
	{
		float targetSize = 500f;
		LerpIsDone = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, targetSize, 2f);
		Delay = Index;
		Delay *= 0.1f;
		TextToWrite = TextToDraw;
		hudpieceBG = new HUD_PieceBackground(Vector3.One, new Vector3(0f, 0.2f, 0.3f));
		Offset = new Vector2(lerper.Value, 0f);
	}

	public void StartLerpyExit(int Index)
	{
		WaitingToLerpOff = true;
		LerpOffTimer = (float)Index * 0.05f;
		if (LerpOffTimer == 0f)
		{
			LerpOffTimer = 0.001f;
		}
	}

	public void UpdateHUD_Piece(float DeltaTime)
	{
		if (Delay > 0f && !WaitingToLerpOff)
		{
			Delay -= DeltaTime;
			return;
		}
		if (WaitingToLerpOff && LerpOffTimer > 0f)
		{
			LerpOffTimer -= DeltaTime;
			if (LerpOffTimer < 0f)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, -100f, 3f);
			}
		}
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == lerper.TargetValue)
		{
			LerpIsDone = true;
		}
		Offset = new Vector2(lerper.Value, 0f);
	}

	public void DrawHUD_Piece(SpriteBatch pointspritebatch, Vector2 VerticalStartPoint)
	{
		hudpieceBG.DrawHUD_PieceBackground(pointspritebatch, vLocation + Offset + VerticalStartPoint);
		TextFunctions.DrawTextWithDropShadow(TextToWrite, 6f * Sengine.ScreenRationReductionMultiplier.Y, vLocation + Offset + new Vector2(-30f, -23f) + VerticalStartPoint, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, RightJustified: true);
	}
}
