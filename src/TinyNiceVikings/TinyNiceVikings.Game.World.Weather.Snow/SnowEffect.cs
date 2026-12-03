using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.Snow;

internal class SnowEffect
{
	public bool IsActive;

	private SnowPiece[,] snowpieces;

	private GameObject Snow;

	private bool Deactivating;

	public SnowEffect()
	{
		snowpieces = new SnowPiece[3, 4];
		for (int i = 0; i < snowpieces.GetLength(0); i++)
		{
			for (int j = 0; j < snowpieces.GetLength(1); j++)
			{
				snowpieces[i, j] = new SnowPiece(i * 140 * 3, j * 70 * 3);
			}
		}
		Snow = new GameObject();
		Snow.SetAlpha(0.7f);
	}

	public void ActivateSnowEffect()
	{
		Deactivating = false;
		IsActive = true;
	}

	public void DeactivateSnowEffect()
	{
		Deactivating = true;
		Snow.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
	}

	public void UpdateSnowEffect(float DeltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		Snow.UpdateColours(DeltaTime);
		for (int i = 0; i < snowpieces.GetLength(0); i++)
		{
			for (int j = 0; j < snowpieces.GetLength(1); j++)
			{
				snowpieces[i, j].UpdateSnowPiece(DeltaTime, Snow.fAlpha);
			}
		}
		if (Snow.fTargetAlpha == 0f && Snow.fAlpha == 0f && Deactivating)
		{
			IsActive = false;
		}
	}

	public void DrawSnowEffect(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < snowpieces.GetLength(0); i++)
		{
			for (int j = 0; j < snowpieces.GetLength(1); j++)
			{
				snowpieces[i, j].DrawSnowPiece(pointspritebatch, Vector2.Zero);
			}
		}
	}
}
