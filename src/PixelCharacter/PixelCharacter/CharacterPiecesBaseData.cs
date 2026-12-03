using Microsoft.Xna.Framework;

namespace PixelCharacter;

public class CharacterPiecesBaseData
{
	public Rectangle Drawrectangle;

	public bool isAnimated;

	public Vector2 DrawOrigin;

	public Rectangle[] AlternateCostumes;

	public string pieceType;

	public int index;

	public SkeletonNode nodeData;

	public CharacterPiecesBaseData(SkeletonNode _node, Rectangle _drawRect, int _numOfAltCostumes, bool _isAnimated, Vector2 _offsetFromRoot, string _pieceTypeAsString, int _indexFromList)
	{
		Drawrectangle = _drawRect;
		isAnimated = _isAnimated;
		DrawOrigin = new Vector2((float)Drawrectangle.Width * 0.5f, Drawrectangle.Height) + _offsetFromRoot;
		pieceType = _pieceTypeAsString;
		index = _indexFromList;
		nodeData = _node;
		SetUpAlternateCostumes(_numOfAltCostumes);
	}

	private void SetUpAlternateCostumes(int _numOfAltCostumes)
	{
		if (_numOfAltCostumes <= 0)
		{
			return;
		}
		AlternateCostumes = new Rectangle[_numOfAltCostumes];
		for (int i = 0; i < AlternateCostumes.Length; i++)
		{
			if (i == 0)
			{
				AlternateCostumes[i] = new Rectangle(Drawrectangle.X, Drawrectangle.Y + Drawrectangle.Height, Drawrectangle.Width, Drawrectangle.Height);
			}
			else
			{
				AlternateCostumes[i] = new Rectangle(Drawrectangle.X, AlternateCostumes[i - 1].Y + Drawrectangle.Height, Drawrectangle.Width, Drawrectangle.Height);
			}
		}
	}
}
