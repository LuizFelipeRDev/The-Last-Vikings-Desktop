using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.Debug;

internal class VikingViewer
{
	private Vector2 firstTopLeftPosition;

	private int horizontalSpaceBetweenCharacters = 6;

	private int verticalSpaceBetweenCharacters = 16;

	private float charWidth;

	private float charHeight;

	private float vikingScale = 4f;

	private int numOfCharsHorizontal;

	private int numOfCharsVertical;

	private Character character;

	private List<Character> singleGrid;

	private List<List<Character>> fullGrid;

	public VikingViewer()
	{
		character = GetViking.GetRandomViking(vikingScale, useWorldOffsetDraw: false);
		firstTopLeftPosition = new Vector2(character.GetMaxWidth() * 0.5f + (float)horizontalSpaceBetweenCharacters, character.GetHeightOfCharacter() + (float)verticalSpaceBetweenCharacters);
		charWidth = character.GetMaxWidth();
		charHeight = character.GetHeightOfCharacter();
		numOfCharsHorizontal = (int)(Sengine.ReferenceScreenRes.X / character.GetMaxWidth());
		numOfCharsVertical = (int)(Sengine.ReferenceScreenRes.Y / character.GetHeightOfCharacter());
		numOfCharsHorizontal = (int)(1920f / character.GetMaxWidth());
		numOfCharsVertical = (int)(1080f / character.GetHeightOfCharacter());
		numOfCharsHorizontal -= 2;
		numOfCharsVertical -= 2;
		fullGrid = new List<List<Character>>();
		for (int i = 0; i < numOfCharsVertical; i++)
		{
			fullGrid.Add(new List<Character>(numOfCharsHorizontal));
			for (int j = 0; j < numOfCharsHorizontal; j++)
			{
				fullGrid[i].Add(GetViking.GetRandomViking(vikingScale, useWorldOffsetDraw: false));
				fullGrid[i][j].vLocation = (fullGrid[i][j].TargetLocation = new Vector2(firstTopLeftPosition.X + (charWidth + (float)horizontalSpaceBetweenCharacters) * (float)j, firstTopLeftPosition.Y + (charHeight + (float)verticalSpaceBetweenCharacters) * (float)i));
			}
			CentraliseVikingGrid(fullGrid[i]);
		}
	}

	private void CentraliseVikingGrid(List<Character> singleGrid)
	{
		float num = Sengine.ReferenceScreenRes.X * 0.5f;
		float num2 = singleGrid[singleGrid.Count - 1].vLocation.X - singleGrid[0].vLocation.X;
		num2 *= 0.5f;
		float num3 = num - num2;
		for (int i = 0; i < singleGrid.Count; i++)
		{
			singleGrid[i].vLocation.X = (singleGrid[i].TargetLocation.X += num3);
		}
	}

	public void UpdateVikingViewer(float deltaTime)
	{
		for (int i = 0; i < numOfCharsVertical; i++)
		{
			for (int j = 0; j < numOfCharsHorizontal; j++)
			{
				fullGrid[i][j].UpdateCharacter(deltaTime);
			}
		}
	}

	public void DrawVikingViewer(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < numOfCharsVertical; i++)
		{
			for (int j = 0; j < numOfCharsHorizontal; j++)
			{
				fullGrid[i][j].DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero, _isDrawingBaseObject: false);
			}
		}
	}
}
