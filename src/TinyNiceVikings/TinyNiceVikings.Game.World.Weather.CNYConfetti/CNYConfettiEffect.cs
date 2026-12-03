using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.CNYConfetti;

internal class CNYConfettiEffect
{
	public bool IsActive;

	private CNYConfettiPiece[,] cnyconfettipieces;

	private GameObject Fader;

	private bool Deactivating;

	public CNYConfettiEffect()
	{
		cnyconfettipieces = new CNYConfettiPiece[3, 4];
		for (int i = 0; i < cnyconfettipieces.GetLength(0); i++)
		{
			for (int j = 0; j < cnyconfettipieces.GetLength(1); j++)
			{
				cnyconfettipieces[i, j] = new CNYConfettiPiece(i * 140 * 3, j * 70 * 3);
			}
		}
		Fader = new GameObject();
		Fader.SetAlpha(0f);
	}

	public void ActivateCNYConfettiEffect()
	{
		Deactivating = false;
		IsActive = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0.8f);
	}

	public void DeactivateCNYConfettiEffect()
	{
		Deactivating = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
	}

	public void UpdateCNYConfettiEffect(float DeltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		Fader.UpdateColours(DeltaTime);
		for (int i = 0; i < cnyconfettipieces.GetLength(0); i++)
		{
			for (int j = 0; j < cnyconfettipieces.GetLength(1); j++)
			{
				cnyconfettipieces[i, j].UpdateCNYConfettiPiece(DeltaTime, Fader.fAlpha);
			}
		}
		if (Fader.fTargetAlpha == 0f && Fader.fAlpha == 0f && Deactivating)
		{
			IsActive = false;
		}
	}

	public void DrawCNYConfettiEffect(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < cnyconfettipieces.GetLength(0); i++)
		{
			for (int j = 0; j < cnyconfettipieces.GetLength(1); j++)
			{
				cnyconfettipieces[i, j].DrawCNYConfettiPiece(pointspritebatch, Vector2.Zero);
			}
		}
	}
}
