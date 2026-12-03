using System.Collections.Generic;

namespace PixelCharacter;

public class SkeletonNode
{
	private string _pieceType;

	private bool _isRoot;

	private int _animFrames;

	private List<string> children;

	private List<string> parents;

	private List<char> _components;

	private int _indexOfDefaultPiece;

	public string tag { get; private set; }

	public string pieceType => _pieceType;

	public bool isRoot => _isRoot;

	public int animFrames => _animFrames;

	public int defaultPieceIndex => _indexOfDefaultPiece;

	public List<char> components => _components;

	public SkeletonNode(string pieceType, bool isRoot, int numOfAnimFrames, List<string> _children, List<char> components, string tag)
	{
		this.tag = tag;
		_pieceType = pieceType;
		_isRoot = isRoot;
		_animFrames = numOfAnimFrames;
		children = _children;
		parents = new List<string>();
		_components = components;
		_indexOfDefaultPiece = 0;
	}

	public void AddParent(string _parent)
	{
		parents.Add(_parent);
	}

	public List<string> Children()
	{
		return children;
	}

	public List<string> Parents()
	{
		return parents;
	}
}
