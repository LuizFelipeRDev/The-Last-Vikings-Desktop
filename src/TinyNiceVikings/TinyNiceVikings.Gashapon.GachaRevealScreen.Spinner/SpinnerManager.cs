using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;

internal class SpinnerManager
{
	private List<SpinnerPiece> spinnerpieces;

	private float Speed;

	private Vector2 vLocation;

	public SpinnerManager(Vector2 Centre, bool Thin = true, float _Speed = 1.1f, float _ScaleLerpSpeed = 1.1f, float StartScale = 0.2f, float EndScale = 0.7f)
	{
		spinnerpieces = new List<SpinnerPiece>();
		vLocation = Centre;
		for (int i = 0; i < 16; i++)
		{
			SpinnerPiece item = new SpinnerPiece(0.03f * (float)i, StartScale, EndScale, Thin, _ScaleLerpSpeed)
			{
				Rotation = MathStuff.GetDegreesToRadians(22.5f * (float)i)
			};
			spinnerpieces.Add(item);
		}
		Speed = _Speed;
	}

	public void UpdateSpeiinerManager(float DeltaTIme)
	{
		float num = Speed * DeltaTIme;
		for (int i = 0; i < spinnerpieces.Count; i++)
		{
			spinnerpieces[i].UpdateSpinnerPiece(DeltaTIme);
			spinnerpieces[i].Rotation += num;
		}
	}

	public void DrawSpeiinerManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < spinnerpieces.Count; i++)
		{
			spinnerpieces[i].DrawSpinnerPiece(pointspritebatch, Offset + vLocation);
		}
	}
}
