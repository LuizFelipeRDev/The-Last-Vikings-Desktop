using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using PixelCharacter.Costumes;
using SEngine;

namespace PixelCharacter;

public class CharacterGenerator
{
	public static Character GetCharacter(Random rnd, SkeletonData skelly, CostumeData costumes, CharacterProfile profile, float _scale, bool _useWorldOffsetDraw, float _animationFrameRate = 0.08f)
	{
		List<CharacterPiecesBaseData> list = profile.AsCharacterPieceBaseData(skelly, costumes);
		return new Character(new Rectangle(1, 1, 1, 1), rnd, _scale, 25f, 1f, _useWorldOffsetDraw, 5, _animationFrameRate, list.ToArray());
	}

	public static ComponentCharacter GetComponentCharacter(Random rnd, SkeletonData skelly, CostumeData costumes, CharacterProfile profile, float _scale, bool _useWorldOffsetDraw, float _animationFrameRate = 0.08f)
	{
		List<CharacterPiecesBaseData> list = profile.AsCharacterPieceBaseData(skelly, costumes);
		return new ComponentCharacter(new Rectangle(1, 1, 1, 1), rnd, _scale, 25f, 1f, _useWorldOffsetDraw, 5, _animationFrameRate, list.ToArray());
	}

	public static CharacterProfile GetFullRandomCharacterProfile(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, string _startPiece)
	{
		CharacterProfile characterProfile = new CharacterProfile();
		CostumePiece randomPiece = _costumeData.GetRandomPiece(rnd, _startPiece);
		List<CostumePiece> listToPopulate = new List<CostumePiece>();
		listToPopulate.Add(randomPiece);
		RecursivelyGetRandomChildPieces(rnd, _costumeData, _skeletonData, randomPiece, ref listToPopulate);
		foreach (CostumePiece item in listToPopulate)
		{
			characterProfile.AddToCurrentOutfit(item);
		}
		return characterProfile;
	}

	public static Character GetFullRandomCharacter(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, string _startPiece, float _scale, bool _useWorldOffsetDraw)
	{
		CostumePiece randomPiece = _costumeData.GetRandomPiece(rnd, _startPiece);
		List<CostumePiece> listToPopulate = new List<CostumePiece>();
		listToPopulate.Add(randomPiece);
		RecursivelyGetRandomChildPieces(rnd, _costumeData, _skeletonData, randomPiece, ref listToPopulate);
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (CostumePiece item2 in listToPopulate)
		{
			CharacterPiecesBaseData item = _costumeData.ConvertToPieceBaseData(_skeletonData, item2);
			list.Add(item);
		}
		return new Character(new Rectangle(1, 1, 0, 0), rnd, _scale, 25f, 1f, _useWorldOffsetDraw, 5, 0.08f, list.ToArray());
	}

	public static List<CharacterPiecesBaseData> GetFullRandomOutfit(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, string _startPiece)
	{
		CostumePiece randomPiece = _costumeData.GetRandomPiece(rnd, _startPiece);
		List<CostumePiece> listToPopulate = new List<CostumePiece>();
		listToPopulate.Add(randomPiece);
		RecursivelyGetRandomChildPieces(rnd, _costumeData, _skeletonData, randomPiece, ref listToPopulate);
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (CostumePiece item2 in listToPopulate)
		{
			CharacterPiecesBaseData item = _costumeData.ConvertToPieceBaseData(_skeletonData, item2);
			list.Add(item);
		}
		return list;
	}

	public static ComponentCharacter GetRandomComponentCharacter(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, string _startPiece, float _scale, bool _useWorldOffsetDraw)
	{
		CostumePiece randomPiece = _costumeData.GetRandomPiece(rnd, _startPiece);
		List<CostumePiece> listToPopulate = new List<CostumePiece>();
		listToPopulate.Add(randomPiece);
		RecursivelyGetRandomChildPieces(rnd, _costumeData, _skeletonData, randomPiece, ref listToPopulate);
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (CostumePiece item2 in listToPopulate)
		{
			CharacterPiecesBaseData item = _costumeData.ConvertToPieceBaseData(_skeletonData, item2);
			list.Add(item);
		}
		return new ComponentCharacter(new Rectangle(1, 1, 1, 1), rnd, _scale, 25f, 1f, _useWorldOffsetDraw, 5, 0.08f, list.ToArray());
	}

	public static List<CostumePiece> GetDefaultOutfit(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, string _startPiece)
	{
		List<CostumePiece> listToPopulate = new List<CostumePiece>();
		if (_costumeData == null)
		{
			Logger.Print("_costumeData null");
			throw new Exception("_costumeData null");
		}
		if (_costumeData.GetPiecesFor(_startPiece) == null)
		{
			Logger.Print("_costumeData.GetPiecesFor(_startPiece) null");
			throw new Exception("_costumeData.GetPiecesFor(_startPiece) null");
		}
		if (_skeletonData == null)
		{
			Logger.Print("_skeletonData null");
			throw new Exception("_skeletonData null");
		}
		if (_skeletonData.GetNode(_startPiece) == null)
		{
			Logger.Print("_skeletonData.GetNode(_startPiece) null");
			throw new Exception("_skeletonData.GetNode(_startPiece) null");
		}
		listToPopulate.Add(_costumeData.GetPiecesFor(_startPiece)[_skeletonData.GetNode(_startPiece).defaultPieceIndex]);
		RecursivelyGetDefaultOutfitPieces(rnd, _costumeData, _skeletonData, listToPopulate[0], ref listToPopulate);
		return listToPopulate;
	}

	public static void RecursivelyGetDefaultOutfitPieces(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, CostumePiece _currentPiece, ref List<CostumePiece> listToPopulate)
	{
		if (_skeletonData.ChildrenOf(_currentPiece.pieceType).Count() == 0)
		{
			return;
		}
		for (int i = 0; i < _skeletonData.GetNode(_currentPiece.pieceType).Children().Count(); i++)
		{
			if (!string.Equals(_skeletonData.GetNode(_currentPiece.pieceType).Children()[i], "none", StringComparison.OrdinalIgnoreCase))
			{
				string pieceType = _skeletonData.GetChildrenAfterWeightage(_currentPiece.pieceType, rnd)[i];
				CostumePiece costumePiece = _costumeData.GetPiecesFor(pieceType)[_skeletonData.GetNode(pieceType).defaultPieceIndex];
				listToPopulate.Add(costumePiece);
				RecursivelyGetDefaultOutfitPieces(rnd, _costumeData, _skeletonData, costumePiece, ref listToPopulate);
			}
		}
	}

	public static void RecursivelyGetRandomChildPieces(Random rnd, CostumeData _costumeData, SkeletonData _skeletonData, CostumePiece _currentPiece, ref List<CostumePiece> listToPopulate)
	{
		if (_skeletonData.ChildrenOf(_currentPiece.pieceType).Count() == 0)
		{
			return;
		}
		for (int i = 0; i < _skeletonData.GetNode(_currentPiece.pieceType).Children().Count(); i++)
		{
			if (_skeletonData.GetNode(_currentPiece.pieceType).Children()[i] != "none")
			{
				string pieceTypeToGet = _skeletonData.GetChildrenAfterWeightage(_currentPiece.pieceType, rnd)[i];
				CostumePiece randomPiece = _costumeData.GetRandomPiece(rnd, pieceTypeToGet);
				listToPopulate.Add(randomPiece);
				RecursivelyGetRandomChildPieces(rnd, _costumeData, _skeletonData, randomPiece, ref listToPopulate);
			}
		}
	}
}
