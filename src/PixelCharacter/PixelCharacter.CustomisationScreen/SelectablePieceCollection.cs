using System.Collections.Generic;
using PixelCharacter.Costumes;

namespace PixelCharacter.CustomisationScreen;

internal class SelectablePieceCollection
{
	private List<CharacterPiecesBaseData> pieces;

	private SubPieceType type;

	private CostumeData cosDataRef;

	private SkeletonData skelDataRef;

	public int Count => pieces.Count;

	public List<CharacterPiecesBaseData> Pieces => pieces;

	public SubPieceType PieceType => type;

	public SelectablePieceCollection(SubPieceType pieceType, CostumeData cosData, SkeletonData skelData)
	{
		cosDataRef = cosData;
		skelDataRef = skelData;
		ChangeToNewPiece(pieceType);
		type = pieceType;
	}

	public void ChangeToNewPiece(SubPieceType pieceType)
	{
		pieces = new List<CharacterPiecesBaseData>();
		pieces = cosDataRef.GetPieceDataFor(skelDataRef, GetPieceToString(pieceType));
		type = pieceType;
	}

	internal static string GetPieceToString(SubPieceType pieceType)
	{
		string result = "";
		switch (pieceType)
		{
		case SubPieceType.FULL:
			result = "full";
			break;
		case SubPieceType.PANTS:
			result = "pants";
			break;
		case SubPieceType.SKIRT:
			result = "skirt";
			break;
		case SubPieceType.SHIRT:
			result = "shirt";
			break;
		case SubPieceType.HAT:
			result = "hat";
			break;
		case SubPieceType.HAIR:
			result = "hair";
			break;
		}
		return result;
	}
}
