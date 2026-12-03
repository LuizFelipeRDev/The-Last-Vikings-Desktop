using SEngine;

namespace PixelCharacter;

public class CharacterPiece : AnimatedGameObject
{
	public CharacterPiecesBaseData cosPiece;

	public SkeletonNode nodeData;

	public CharacterPiece(CharacterPiecesBaseData _newPiece)
	{
		cosPiece = _newPiece;
		nodeData = _newPiece.nodeData;
	}
}
