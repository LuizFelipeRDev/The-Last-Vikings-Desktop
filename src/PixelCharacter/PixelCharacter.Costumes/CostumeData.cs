using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace PixelCharacter.Costumes;

public class CostumeData
{
	private Dictionary<string, List<CostumePiece>> pieces;

	private Dictionary<string, int> pieceCount;

	public CostumeData()
	{
		pieces = new Dictionary<string, List<CostumePiece>>();
		pieceCount = new Dictionary<string, int>();
	}

	public int PieceCountFor(string _pieceType)
	{
		return pieceCount[_pieceType];
	}

	public void RearrangePiecesAndPutAllUnlockedPiecesAtTheFront()
	{
		Dictionary<string, List<CostumePiece>> dictionary = new Dictionary<string, List<CostumePiece>>();
		for (int i = 0; i < pieces.Count; i++)
		{
			List<CostumePiece> list = new List<CostumePiece>();
			List<CostumePiece> list2 = new List<CostumePiece>();
			List<CostumePiece> list3 = new List<CostumePiece>();
			for (int j = 0; j < pieces.ElementAt(i).Value.Count; j++)
			{
				CostumePiece copy = pieces.ElementAt(i).Value[j];
				if (pieces.ElementAt(i).Value[j].isUnlocked)
				{
					list.Add(new CostumePiece(copy));
				}
				else
				{
					list2.Add(new CostumePiece(copy));
				}
			}
			list3.AddRange(list);
			list3.AddRange(list2);
			dictionary.Add(pieces.ElementAt(i).Key, list3);
		}
		pieces = new Dictionary<string, List<CostumePiece>>(dictionary);
	}

	public List<CostumePiece> GetPiecesFor(string _pieceType)
	{
		string key = _pieceType.ToLower();
		if (pieces.ContainsKey(key))
		{
			return new List<CostumePiece>(pieces[key]);
		}
		return null;
	}

	public void UnlockPiece(string _pieceType, int index)
	{
		if (pieces.ContainsKey(_pieceType) && index < pieces[_pieceType].Count)
		{
			pieces[_pieceType][index].isUnlocked = true;
		}
	}

	public void UnlockPieceRange(string _pieceType, int startElement, int numberOfPieces)
	{
		if (pieces.ContainsKey(_pieceType))
		{
			for (int i = startElement; i < numberOfPieces; i++)
			{
				pieces[_pieceType][i].isUnlocked = true;
			}
		}
	}

	public void UnlockAll()
	{
		foreach (KeyValuePair<string, List<CostumePiece>> piece in pieces)
		{
			foreach (CostumePiece item in piece.Value)
			{
				item.isUnlocked = true;
			}
		}
	}

	public int GetTotalPieceCountExcludingThesePieces(string[] piecesToExclude)
	{
		int num = 0;
		foreach (KeyValuePair<string, List<CostumePiece>> piece in pieces)
		{
			if (!piecesToExclude.Contains(piece.Key))
			{
				num += piece.Value.Count;
			}
		}
		return num;
	}

	public List<CharacterPiecesBaseData> GetPieceDataFor(SkeletonData _data, string _pieceType)
	{
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		if (pieces.ContainsKey(_pieceType))
		{
			foreach (CostumePiece item in pieces[_pieceType])
			{
				list.Add(ConvertToPieceBaseData(_data, item));
			}
		}
		return list;
	}

	public List<CostumePiece> ConvertJSONDataToCostumePieces(Dictionary<string, string> json)
	{
		List<CostumePiece> list = new List<CostumePiece>();
		foreach (KeyValuePair<string, string> item in json)
		{
			string key = item.Key;
			int index = Convert.ToInt32(item.Value);
			list.Add(GetPiecesFor(key)[index]);
		}
		return list;
	}

	public CostumePiece GetPieceByName(string _pieceName)
	{
		CostumePiece result = null;
		bool flag = false;
		foreach (KeyValuePair<string, List<CostumePiece>> piece in pieces)
		{
			foreach (CostumePiece item in piece.Value)
			{
				if (string.Equals(item.pieceName, _pieceName, StringComparison.OrdinalIgnoreCase))
				{
					result = item;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		return result;
	}

	public void AddPiece(CostumePiece _newPiece)
	{
		if (pieces != null && _newPiece != null)
		{
			AddToPieceCount(_newPiece.pieceType);
			_newPiece.index = pieceCount[_newPiece.pieceType] - 1;
			if (pieces.ContainsKey(_newPiece.pieceType))
			{
				pieces[_newPiece.pieceType].Add(_newPiece);
				return;
			}
			List<CostumePiece> list = new List<CostumePiece>();
			list.Add(_newPiece);
			pieces.Add(_newPiece.pieceType, list);
			return;
		}
		throw new Exception("Something is null");
	}

	private void AddToPieceCount(string _pieceType)
	{
		if (pieceCount.ContainsKey(_pieceType))
		{
			Dictionary<string, int> dictionary = pieceCount;
			int value = dictionary[_pieceType] + 1;
			dictionary[_pieceType] = value;
		}
		else
		{
			pieceCount.Add(_pieceType, 1);
		}
	}

	public CharacterPiecesBaseData GetPieceBaseDataFor(SkeletonData _data, string _pieceType, int index)
	{
		Rectangle drawRect = pieces[_pieceType][index].DrawRect;
		int numOfAltCostumes = pieces[_pieceType][index].numOfAltCostumes;
		Vector2 drawOrigin = pieces[_pieceType][index].DrawOrigin;
		bool flag = false;
		return new CharacterPiecesBaseData(_isAnimated: pieces[_pieceType][index].animFrames > 1, _node: _data.GetNode(_pieceType), _drawRect: drawRect, _numOfAltCostumes: numOfAltCostumes, _offsetFromRoot: drawOrigin, _pieceTypeAsString: _pieceType, _indexFromList: index);
	}

	public CharacterPiecesBaseData ConvertToPieceBaseData(SkeletonData _data, CostumePiece _piece)
	{
		bool flag = false;
		return new CharacterPiecesBaseData(_isAnimated: _piece.animFrames > 1, _node: _data.GetNode(_piece.pieceType), _drawRect: _piece.DrawRect, _numOfAltCostumes: _piece.numOfAltCostumes, _offsetFromRoot: _piece.DrawOrigin, _pieceTypeAsString: _piece.pieceType, _indexFromList: _piece.index);
	}

	public CostumePiece GetRandomPiece(Random rnd, string _pieceTypeToGet)
	{
		int num = 0;
		num = pieceCount[_pieceTypeToGet];
		int index = rnd.Next(0, num);
		return pieces[_pieceTypeToGet][index];
	}

	public List<CharacterPiecesBaseData> ConvertProfileDataToCharacterPiecesList(SkeletonData _data, CharacterProfile _profile)
	{
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (KeyValuePair<string, int> item in _profile.currentOutfit)
		{
			CharacterPiecesBaseData pieceBaseDataFor = GetPieceBaseDataFor(_data, item.Key, item.Value);
			list.Add(pieceBaseDataFor);
		}
		return list;
	}

	public List<CostumePiece> ConvertPieceDataToCostumePieces(List<CharacterPiecesBaseData> _basePieces)
	{
		List<CostumePiece> list = new List<CostumePiece>();
		foreach (CharacterPiecesBaseData _basePiece in _basePieces)
		{
			list.Add(GetPiecesFor(_basePiece.pieceType)[_basePiece.index]);
		}
		return list;
	}
}
