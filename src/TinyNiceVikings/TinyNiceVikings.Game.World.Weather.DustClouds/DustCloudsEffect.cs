using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.DustClouds;

internal class DustCloudsEffect
{
	public bool IsActive;

	private DustCloudsPiece[,] dustcloudpieces;

	private GameObject Fader;

	private bool Deactivating;

	public DustCloudsEffect()
	{
		dustcloudpieces = new DustCloudsPiece[3, 4];
		for (int i = 0; i < dustcloudpieces.GetLength(0); i++)
		{
			for (int j = 0; j < dustcloudpieces.GetLength(1); j++)
			{
				dustcloudpieces[i, j] = new DustCloudsPiece(i * 140 * 3, j * 70 * 3);
			}
		}
		Fader = new GameObject();
		Fader.SetAlpha(0f);
	}

	public void ActivateDustCloudsEffect()
	{
		Deactivating = false;
		IsActive = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0.5f);
	}

	public void DeactivateDustCloudsEffect()
	{
		Deactivating = true;
		Fader.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
	}

	public void UpdateDustCloudsEffect(float DeltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		Fader.UpdateColours(DeltaTime);
		for (int i = 0; i < dustcloudpieces.GetLength(0); i++)
		{
			for (int j = 0; j < dustcloudpieces.GetLength(1); j++)
			{
				dustcloudpieces[i, j].UpdateDustCloudsPiece(DeltaTime, Fader.fAlpha);
			}
		}
		if (Fader.fTargetAlpha == 0f && Fader.fAlpha == 0f && Deactivating)
		{
			IsActive = false;
		}
	}

	public void DrawDustCloudsEffect(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < dustcloudpieces.GetLength(0); i++)
		{
			for (int j = 0; j < dustcloudpieces.GetLength(1); j++)
			{
				dustcloudpieces[i, j].DrawDustCloudsPiece(pointspritebatch, Vector2.Zero);
			}
		}
	}
}
