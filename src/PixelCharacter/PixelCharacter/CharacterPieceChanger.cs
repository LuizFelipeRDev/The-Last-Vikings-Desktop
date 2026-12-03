using System;
using System.Collections.Generic;
using PixelCharacter.Costumes;

namespace PixelCharacter;

public class CharacterPieceChanger
{
	private List<CharacterPiecesBaseData> currentOutfit;

	private List<CharacterPiecesBaseData> newOutfit;

	private List<CharacterPiecesBaseData> defaultOutfitToRestoreTo;

	private Dictionary<string, int> lastOutfitByIndex;

	public void SetDefaultOutfit(Character editedCharacter)
	{
		defaultOutfitToRestoreTo = new List<CharacterPiecesBaseData>();
		foreach (CharacterPiece characterPiece in editedCharacter.CharacterPieces)
		{
			defaultOutfitToRestoreTo.Add(characterPiece.cosPiece);
		}
		lastOutfitByIndex = new Dictionary<string, int>();
		foreach (CharacterPiecesBaseData item in defaultOutfitToRestoreTo)
		{
			lastOutfitByIndex.Add(item.pieceType, item.index);
		}
	}

	public CharacterProfile RetrieveLastCommitedOutfit(CostumeData cosData)
	{
		CharacterProfile characterProfile = new CharacterProfile();
		characterProfile.UpdateProfileOutfit(cosData.ConvertPieceDataToCostumePieces(defaultOutfitToRestoreTo));
		return characterProfile;
	}

	public void HandleNewCostumePieceChange(ref Character editedCharacter, string pieceType, int pieceIndex, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		currentOutfit = new List<CharacterPiecesBaseData>();
		foreach (CharacterPiece characterPiece in editedCharacter.CharacterPieces)
		{
			currentOutfit.Add(characterPiece.cosPiece);
		}
		SwapWithNewPiece(pieceType, pieceIndex, cosData, skelData, rnd);
		editedCharacter.SetUpCharacterPieces(newOutfit.ToArray(), editedCharacter.scale, 4, 0.08f, 1f, rnd);
	}

	public void RestoreOutfitToDefault(ref Character editedCharacter, Random rnd)
	{
		editedCharacter.SetUpCharacterPieces(defaultOutfitToRestoreTo.ToArray(), editedCharacter.scale, 4, 0.08f, 1f, rnd);
	}

	public void SwapWithNewPiece(string pieceType, int index, CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		newOutfit = new List<CharacterPiecesBaseData>();
		bool flag = false;
		for (int i = 0; i < currentOutfit.Count; i++)
		{
			if (!flag && skelData.ChildrenOf(currentOutfit[i].pieceType).Contains(pieceType))
			{
				newOutfit.Add(currentOutfit[i]);
				if (i < currentOutfit.Count - 1 && skelData.ChildrenOf(pieceType).Contains(currentOutfit[i + 1].pieceType))
				{
					newOutfit.Add(cosData.GetPieceBaseDataFor(skelData, pieceType, index));
				}
				else if (i < currentOutfit.Count - 1 && !skelData.ChildrenOf(pieceType).Contains(currentOutfit[i + 1].pieceType))
				{
					newOutfit.Add(cosData.GetPieceBaseDataFor(skelData, pieceType, index));
					flag = true;
				}
			}
			else if (!flag && i < currentOutfit.Count - 1 && skelData.ChildrenOf(pieceType).Contains(currentOutfit[i + 1].pieceType))
			{
				newOutfit.Add(cosData.GetPieceBaseDataFor(skelData, pieceType, index));
			}
			else
			{
				if (!flag)
				{
					newOutfit.Add(currentOutfit[i]);
				}
				flag = false;
			}
		}
		ValidateNewOutfit(cosData, skelData, rnd);
		UpdateOutfitHistory(skelData);
	}

	private void ValidateNewOutfit(CostumeData cosData, SkeletonData skelData, Random rnd)
	{
		bool flag = false;
		while (!flag)
		{
			flag = true;
			for (int i = 0; i < newOutfit.Count; i++)
			{
				if (i >= newOutfit.Count - 1 || skelData.ChildrenOf(newOutfit[i].pieceType).Contains(newOutfit[i + 1].pieceType))
				{
					continue;
				}
				flag = false;
				bool flag2 = false;
				for (int j = i; j < newOutfit.Count; j++)
				{
					if (skelData.ChildrenOf(newOutfit[i].pieceType).Contains(newOutfit[j].pieceType))
					{
						newOutfit.RemoveRange(i + 1, j - (i + 1));
						flag2 = true;
					}
				}
				if (flag2)
				{
					continue;
				}
				bool flag3 = false;
				foreach (string item in skelData.ChildrenOf(newOutfit[i].pieceType))
				{
					if (lastOutfitByIndex.ContainsKey(item) && skelData.ChildrenOf(item).Contains(newOutfit[i + 1].pieceType))
					{
						newOutfit.Insert(i + 1, cosData.GetPieceBaseDataFor(skelData, item, lastOutfitByIndex[item]));
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					continue;
				}
				foreach (string item2 in skelData.ChildrenOf(newOutfit[i].pieceType))
				{
					if (skelData.ChildrenOf(item2).Contains(newOutfit[i + 1].pieceType))
					{
						newOutfit.Insert(i + 1, cosData.ConvertToPieceBaseData(skelData, cosData.GetRandomPiece(rnd, item2)));
						break;
					}
					if (skelData.ChildrenOf(newOutfit[i].pieceType).Contains(item2))
					{
						newOutfit.Insert(i + 1, cosData.ConvertToPieceBaseData(skelData, cosData.GetRandomPiece(rnd, item2)));
						break;
					}
				}
			}
		}
	}

	private void UpdateOutfitHistory(SkeletonData skelData)
	{
		for (int i = 0; i < newOutfit.Count; i++)
		{
			List<string> list = skelData.OtherPiecesAtMyTier(newOutfit[i].pieceType);
			foreach (string item in list)
			{
				if (lastOutfitByIndex.ContainsKey(item))
				{
					lastOutfitByIndex.Remove(item);
				}
			}
			if (lastOutfitByIndex.ContainsKey(newOutfit[i].pieceType))
			{
				lastOutfitByIndex[newOutfit[i].pieceType] = newOutfit[i].index;
			}
			else
			{
				lastOutfitByIndex.Add(newOutfit[i].pieceType, newOutfit[i].index);
			}
		}
	}
}
