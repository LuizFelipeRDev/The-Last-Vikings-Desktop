using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace PixelCharacter.AI;

public class AI_HorizontalWalkPause
{
	private Character character;

	private float Timer;

	private bool Walking;

	private float XMin;

	private float XMax;

	public Character GetCharacter()
	{
		return character;
	}

	public AI_HorizontalWalkPause(Character _character, float _XMin, float _XMax, Random Rnd, bool StartRandom = true, float StartingPoint = -1f)
	{
		XMax = _XMax;
		XMin = _XMin;
		character = _character;
		int num = Rnd.Next(0, 3);
		if (StartRandom)
		{
			character.vLocation.X = Rnd.Next((int)XMin, (int)XMax);
		}
		else
		{
			character.vLocation.X = StartingPoint;
		}
		if (num == 0)
		{
			Walking = false;
			SetTimer(Rnd);
		}
		else
		{
			SetNewWalkTarget(Rnd);
		}
	}

	private void SetTimer(Random Rnd)
	{
		Timer = Rnd.Next(1, 30);
		Timer *= 0.1f;
	}

	private void SetNewWalkTarget(Random Rnd)
	{
		character.TargetLocation.X = Rnd.Next((int)XMin, (int)XMax);
	}

	public void ResetToRandomTownPosition(Random Rnd)
	{
		Vector2 townLocation = new Vector2(Rnd.Next((int)XMin, (int)XMax), 0f);
		character.vLocation = townLocation;
		character.TargetLocation = townLocation;
		character.FacingRightMultiplier = 1f;
		character.ForceSTopAndResetToFrameZero();
		if (character.CharacterPieces != null)
		{
			for (int i = 0; i < character.CharacterPieces.Count; i++)
			{
				character.CharacterPieces[i].ForceSTopAndResetToFrameZero();
			}
		}
		Walking = false;
		SetTimer(Rnd);
	}

	public void ForceWalkToPoint()
	{
	}

	public void Update_AI_HorizontalWalkPause(Random Rnd, float DeltaTime, bool enable)
	{
		if (enable)
		{
			if (Walking)
			{
				if (character.vLocation == character.TargetLocation)
				{
					Walking = false;
					SetTimer(Rnd);
				}
			}
			else
			{
				Timer -= DeltaTime;
				if (Timer < 0f)
				{
					Walking = true;
					SetNewWalkTarget(Rnd);
				}
			}
		}
		character.UpdateCharacter(DeltaTime);
	}

	public void Draw_AI_HorizontalWalkPause(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Vector2 Offset_NoEffectOnWorldOffset)
	{
		character.DrawCharacter(pointspritebatch, SpriteSheet, Offset_NoEffectOnWorldOffset);
	}

	public void Draw_AI_HorizontalWalkPauseWithInternalTexture(SpriteBatch pointspritebatch, SpriteFont GameFont, Vector2 Offset_NoEffectOnWorldOffset)
	{
		character.DrawCharacterWithInternalTexturePointer(pointspritebatch, GameFont, Offset_NoEffectOnWorldOffset);
	}

	public void Draw_AI_HorizontalWalkPauseWithInternalTexture(SpriteBatch pointspritebatch, SpringFont springFont, Vector2 Offset_NoEffectOnWorldOffset)
	{
		character.DrawCharacterWithInternalTexturePointer(pointspritebatch, springFont, Offset_NoEffectOnWorldOffset);
	}
}
