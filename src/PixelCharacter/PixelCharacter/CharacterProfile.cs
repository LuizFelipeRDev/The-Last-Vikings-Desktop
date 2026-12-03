using System;
using System.Collections.Generic;
using PixelCharacter.Costumes;

namespace PixelCharacter;

public class CharacterProfile
{
	private Dictionary<string, int> _currentOutfit;

	private Dictionary<string, int> lastOutfitByIndex;

	public Dictionary<string, int> currentOutfit => _currentOutfit;

	public CharacterProfile()
	{
		_currentOutfit = new Dictionary<string, int>();
	}

	public CharacterProfile(CharacterProfile oldProfile)
	{
		_currentOutfit = new Dictionary<string, int>();
		foreach (KeyValuePair<string, int> item in oldProfile.currentOutfit)
		{
			_currentOutfit.Add(item.Key, item.Value);
		}
	}

	public CharacterProfile(string commaDelimitedString)
	{
		string[] array = commaDelimitedString.Split(',');
		_currentOutfit = new Dictionary<string, int>();
		for (int i = 0; i < array.Length; i += 2)
		{
			_currentOutfit.Add(array[i], int.Parse(array[i + 1]));
		}
	}

	public void UpdateProfileOutfit(List<CostumePiece> _pieces)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (CostumePiece _piece in _pieces)
		{
			dictionary.Add(_piece.pieceType, _piece.index);
		}
		_currentOutfit = dictionary;
	}

	public void AddToCurrentOutfit(CostumePiece _newPiece)
	{
		_currentOutfit.Add(_newPiece.pieceType, _newPiece.index);
	}

	public void AddToCurrentOutfit(string _piece, int _index)
	{
		Console.WriteLine("ADD TO OUTFIT CALLED");
		_currentOutfit.Add(_piece, _index);
	}

	public void ChangeOutfitPiece(string _piece, int _index)
	{
		Console.WriteLine("CHANGE OUTFIT CALLED");
		_currentOutfit[_piece] = _index;
	}

	public void ReplacePiece(SkeletonData skelly, CostumeData costumes, string pieceType, string pieceByName)
	{
		lastOutfitByIndex = currentOutfit;
		Console.WriteLine("REPLACE PIECE CALLED");
		try
		{
			if (currentOutfit.ContainsKey(pieceType))
			{
				_currentOutfit[pieceType] = costumes.ConvertToPieceBaseData(skelly, costumes.GetPieceByName(pieceByName)).index;
			}
			else
			{
				List<string> list = skelly.OtherPiecesAtMyTier(pieceType);
				if (list.Count > 0)
				{
					foreach (string item in list)
					{
						if (currentOutfit.ContainsKey(item))
						{
							_currentOutfit.Remove(item);
							_currentOutfit.Add(pieceType, costumes.ConvertToPieceBaseData(skelly, costumes.GetPieceByName(pieceByName)).index);
							break;
						}
					}
				}
			}
		}
		catch
		{
			throw new Exception("something weird happened");
		}
		ValidateCurrentProfile(skelly, costumes);
	}

	public void ValidateCurrentProfile(SkeletonData skelly, CostumeData costumes)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in currentOutfit)
		{
			list.Add(item.Key);
		}
		bool flag = false;
		while (!flag)
		{
			flag = true;
			for (int i = 0; i < list.Count; i++)
			{
				if (i >= list.Count - 1 || skelly.ChildrenOf(list[i]).Contains(list[i + 1]))
				{
					continue;
				}
				flag = false;
				bool flag2 = false;
				for (int j = i; j < list.Count; j++)
				{
					if (skelly.ChildrenOf(list[i]).Contains(list[j]))
					{
						list.RemoveRange(i + 1, j - (i + 1));
						flag2 = true;
					}
				}
				if (flag2)
				{
					continue;
				}
				bool flag3 = false;
				foreach (string item2 in skelly.ChildrenOf(list[i]))
				{
					if (lastOutfitByIndex.ContainsKey(item2) && skelly.ChildrenOf(item2).Contains(list[i + 1]))
					{
						list.Insert(i + 1, costumes.GetPieceBaseDataFor(skelly, item2, lastOutfitByIndex[item2]).pieceType);
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					continue;
				}
				foreach (string item3 in skelly.ChildrenOf(list[i]))
				{
					if (skelly.ChildrenOf(item3).Contains(list[i + 1]))
					{
						list.Insert(i + 1, costumes.ConvertToPieceBaseData(skelly, costumes.GetRandomPiece(new Random(), item3)).pieceType);
						break;
					}
					if (skelly.ChildrenOf(list[i]).Contains(item3))
					{
						list.Insert(i + 1, costumes.ConvertToPieceBaseData(skelly, costumes.GetRandomPiece(new Random(), item3)).pieceType);
						break;
					}
				}
			}
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string item4 in list)
		{
			if (currentOutfit.ContainsKey(item4))
			{
				dictionary.Add(item4, currentOutfit[item4]);
			}
		}
		_currentOutfit = dictionary;
	}

	public List<CharacterPiecesBaseData> AsCharacterPieceBaseData(SkeletonData skelly, CostumeData costumes)
	{
		Console.WriteLine("AS BASE DATA CALLED");
		return costumes.ConvertProfileDataToCharacterPiecesList(skelly, this);
	}

	public List<CostumePiece> AsCostumePieces(CostumeData costumes)
	{
		List<CostumePiece> list = new List<CostumePiece>();
		foreach (KeyValuePair<string, int> item in _currentOutfit)
		{
			list.Add(costumes.GetPiecesFor(item.Key)[item.Value]);
		}
		return list;
	}

	public string AsCommaDelimitedString()
	{
		string text = "";
		int num = _currentOutfit.Count;
		foreach (KeyValuePair<string, int> item in currentOutfit)
		{
			text = text + item.Key + ",";
			text = ((num <= 1) ? (text + item.Value) : (text + item.Value + ","));
			num--;
		}
		return text;
	}
}
