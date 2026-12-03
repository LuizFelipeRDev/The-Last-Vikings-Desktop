using System.Collections.Generic;

namespace PixelCharacter.CustomisationScreen;

internal class SubPieceGroupCollection
{
	public List<SubPieceType> pieceTypes;

	public int Count => pieceTypes.Count;

	public SubPieceGroupCollection(RootPieceType rootPieceType)
	{
		ChangeCollection(rootPieceType);
	}

	public void ChangeCollection(RootPieceType mainPieceType)
	{
		switch (mainPieceType)
		{
		case RootPieceType.HEAD:
			pieceTypes = new List<SubPieceType>
			{
				SubPieceType.HAT,
				SubPieceType.HAIR
			};
			break;
		case RootPieceType.BODY:
			pieceTypes = new List<SubPieceType>
			{
				SubPieceType.FULL,
				SubPieceType.SHIRT
			};
			break;
		case RootPieceType.FEET:
			pieceTypes = new List<SubPieceType>
			{
				SubPieceType.SKIRT,
				SubPieceType.PANTS
			};
			break;
		case RootPieceType.NONE:
			pieceTypes = new List<SubPieceType>();
			break;
		}
	}
}
