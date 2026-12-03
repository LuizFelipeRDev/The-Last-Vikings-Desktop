using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class LevelFrame : GameObject
{
	public int CurrentFilledInPieces;

	public int TotaleFiledInPices;

	private List<Nugget> Nuggets;

	public LevelFrame(int Value, float _Scale)
	{
		DrawRect = Game1.WHitePixelRect;
		scale = 19f * _Scale;
		SetDrawOriginToCentre();
		SetAllColours(ColourData.HeroSpecialPurpleTextColour);
		CurrentFilledInPieces = 0;
		SetNewCount(Value);
	}

	public void SetNewFilledIn(int NumberFilledIn)
	{
		int num = 0;
		for (int num2 = Nuggets.Count - 1; num2 > -1; num2--)
		{
			if (num < NumberFilledIn)
			{
				num++;
				Nuggets[num2].SetFilledIn(IsFilledIn: true);
			}
			else
			{
				Nuggets[num2].SetFilledIn(IsFilledIn: false);
			}
		}
	}

	public void SetNewCount(int NewValue)
	{
		TotaleFiledInPices = NewValue;
		Nuggets = new List<Nugget>();
		for (int i = 0; i < NewValue; i++)
		{
			Nugget item = new Nugget(NewValue, i);
			Nuggets.Add(item);
		}
	}

	public void UpdateLevelFrame()
	{
	}

	public void DrawLevelFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
		for (int i = 0; i < Nuggets.Count; i++)
		{
			Nuggets[i].DrawNugget(pointspritebatch, Offset);
		}
	}
}
