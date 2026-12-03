using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Weather.Rain;

namespace TinyNiceVikings.Game.World.Weather;

internal class RainEffect
{
	public bool IsActive;

	private RainPiece[,] rainpieces;

	private GameObject Fader;

	private bool Deactivating;

	public RainEffect()
	{
		rainpieces = new RainPiece[3, 4];
		for (int i = 0; i < rainpieces.GetLength(0); i++)
		{
			for (int j = 0; j < rainpieces.GetLength(1); j++)
			{
				rainpieces[i, j] = new RainPiece(i * 140 * 3, j * 70 * 3);
			}
		}
		Fader = new GameObject();
		Fader.SetAlpha(0f);
	}

	public void ActivateRainEffect()
	{
		Deactivating = false;
		IsActive = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0.5f);
	}

	public void DeactivateRainEffect()
	{
		Deactivating = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
	}

	public void UpdateRainEffect(float DeltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		Fader.UpdateColours(DeltaTime);
		for (int i = 0; i < rainpieces.GetLength(0); i++)
		{
			for (int j = 0; j < rainpieces.GetLength(1); j++)
			{
				rainpieces[i, j].UpdateRainPiece(DeltaTime, Fader.fAlpha);
			}
		}
		if (Fader.fTargetAlpha == 0f && Fader.fAlpha == 0f && Deactivating)
		{
			IsActive = false;
		}
	}

	public void DrawRainEffect(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < rainpieces.GetLength(0); i++)
		{
			for (int j = 0; j < rainpieces.GetLength(1); j++)
			{
				rainpieces[i, j].DrawRainPiece(pointspritebatch, Vector2.Zero);
			}
		}
	}
}
