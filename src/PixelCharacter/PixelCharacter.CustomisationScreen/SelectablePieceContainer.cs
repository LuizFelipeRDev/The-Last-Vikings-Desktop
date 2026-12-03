using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class SelectablePieceContainer
{
	private Vector2 parentLocation;

	private List<SelectablePiece> pieces;

	public float leftBound = 120f;

	public float rightBound = 904f;

	private int maxPiecesInOneContainer = 7;

	private int maxPagesForThisContainer;

	private int currentPage;

	private int pageWithSelection = -1;

	private bool showingNoPiecesText;

	private int currentSelectedIndexOutOfMaxPieces = -1;

	public Vector2 vLocation;

	private CostumeData cosDataRef;

	public int MaxPages => maxPagesForThisContainer;

	public SelectablePieceContainer(SpriteFont GameFont, SelectablePieceCollection newPieces, Vector2 locationOfParent, CostumeData cosData, SpringFont springFont = null)
	{
		parentLocation = locationOfParent;
		cosDataRef = cosData;
		if (newPieces.Count > 0)
		{
			ChangePieces(newPieces, 0);
			CheckBounds(newPieces);
		}
		else
		{
			showingNoPiecesText = true;
		}
	}

	private void CheckBounds(SelectablePieceCollection newPieces)
	{
		float num = (float)pieces[0].DrawRect.Width * pieces[0].scale + 10f;
		int numberOfUnlockedPieces = GetNumberOfUnlockedPieces(SelectablePieceCollection.GetPieceToString(newPieces.PieceType));
		maxPagesForThisContainer = (int)Math.Ceiling((float)numberOfUnlockedPieces / (float)maxPiecesInOneContainer);
	}

	private int GetNumberOfUnlockedPieces(string pieceType)
	{
		int num = 0;
		foreach (CostumePiece item in cosDataRef.GetPiecesFor(pieceType))
		{
			if (item.isUnlocked)
			{
				num++;
			}
		}
		return num;
	}

	private List<SelectablePiece> ExtractAllUnlockablePieces(SelectablePieceCollection newPieces)
	{
		List<SelectablePiece> list = new List<SelectablePiece>();
		List<CostumePiece> piecesFor = cosDataRef.GetPiecesFor(SubPieceGroupPicker.GetStringForThisPieceTypeForButtons(newPieces.PieceType));
		for (int i = 0; i < piecesFor.Count; i++)
		{
			if (piecesFor[i].isUnlocked)
			{
				list.Add(new SelectablePiece(newPieces.Pieces[i], newPieces.Pieces[i].index, cosDataRef));
			}
		}
		return list;
	}

	public void ChangePieces(SelectablePieceCollection newPieces, int pageNumber)
	{
		pieces = new List<SelectablePiece>();
		List<SelectablePiece> list = ExtractAllUnlockablePieces(newPieces);
		int num = pageNumber * maxPiecesInOneContainer;
		int num2 = num + maxPiecesInOneContainer;
		if (num2 > list.Count)
		{
			num2 = list.Count;
		}
		int num3 = num2 - num;
		for (int i = num; i < num + num3; i++)
		{
			pieces.Add(list[i]);
		}
		CheckBounds(newPieces);
		RepositionPieces();
		currentPage = pageNumber;
		if (pageWithSelection != -1 && pageWithSelection == currentPage && currentSelectedIndexOutOfMaxPieces != -1)
		{
			pieces[currentSelectedIndexOutOfMaxPieces].SetAsCurrentlySelected();
		}
	}

	private void RepositionPieces()
	{
		pieces[0].vLocation = vLocation + new Vector2(-360f, 0f);
		for (int i = 1; i < pieces.Count; i++)
		{
			pieces[i].vLocation = pieces[i - 1].vLocation + new Vector2((float)pieces[i].DrawRect.Width * pieces[i].scale + 10f, 0f);
		}
		CentralisePieces();
	}

	private void CentralisePieces()
	{
		float num = pieces[0].vLocation.X + (pieces[pieces.Count - 1].vLocation.X - pieces[0].vLocation.X) * 0.5f;
		float num2 = vLocation.X - num;
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].vLocation.X += num2;
		}
	}

	private void NewSelectablePiecePicked(SelectablePiece newPiece)
	{
		CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.OUTFIT_CHANGED, newPiece);
	}

	public void UnselectAllPieces()
	{
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].SetAsCurrentlyUnselected();
		}
		currentSelectedIndexOutOfMaxPieces = -1;
	}

	public void UpdateContainer(float deltaTime, TouchInput touchInput, Vector2 locationOfParent)
	{
		parentLocation = locationOfParent;
		bool flag = false;
		if (showingNoPiecesText)
		{
			return;
		}
		RepositionPieces();
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].UpdateBoundsAlphaCheck(leftBound, rightBound);
			if (pieces[i].UpdateSelectablePiece(deltaTime, touchInput))
			{
				if (pageWithSelection == currentPage && currentSelectedIndexOutOfMaxPieces != -1)
				{
					pieces[currentSelectedIndexOutOfMaxPieces].SetAsCurrentlyUnselected();
				}
				if (pageWithSelection != currentPage)
				{
					NewSelectablePiecePicked(pieces[i]);
				}
				else if (currentSelectedIndexOutOfMaxPieces != i)
				{
					NewSelectablePiecePicked(pieces[i]);
				}
				pageWithSelection = currentPage;
				pieces[i].SetAsCurrentlySelected();
				currentSelectedIndexOutOfMaxPieces = i;
			}
		}
	}

	public void DrawContainer(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (!showingNoPiecesText)
		{
			for (int i = 0; i < pieces.Count; i++)
			{
				pieces[i].DrawSelectablePiece(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
			}
		}
		else if (GameFont != null)
		{
			TextFunctions.DrawJustifiedText("NO PIECES OBTAINED YET", 4f, vLocation + new Vector2(0f, -70f), Color.Black, 1f, GameFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
		else if (springFont != null)
		{
			TextFunctions.DrawJustifiedText("NO PIECES OBTAINED YET", 4f, vLocation + new Vector2(0f, -70f), Color.Black, 1f, springFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}
}
