using Microsoft.Xna.Framework;

namespace PixelCharacter;

public class CostumePiece
{
	public string pieceName;

	public string pieceType;

	public Rectangle DrawRect;

	public int animFrames;

	public Vector2 DrawOrigin;

	public int numOfAltCostumes;

	public int index;

	public bool isUnlocked;

	public CostumePiece(string _pieceName, string _pieceType, Rectangle _rect, Vector2 _origin, int _frames, int _numOfAlts)
	{
		pieceName = _pieceName;
		pieceType = _pieceType;
		DrawRect = _rect;
		DrawOrigin = _origin;
		animFrames = _frames;
		numOfAltCostumes = _numOfAlts;
		isUnlocked = false;
	}

	public CostumePiece(CostumePiece copy)
	{
		pieceName = copy.pieceName;
		pieceType = copy.pieceType;
		DrawRect = copy.DrawRect;
		DrawOrigin = copy.DrawOrigin;
		animFrames = copy.animFrames;
		numOfAltCostumes = copy.numOfAltCostumes;
		isUnlocked = copy.isUnlocked;
		index = copy.index;
	}
}
