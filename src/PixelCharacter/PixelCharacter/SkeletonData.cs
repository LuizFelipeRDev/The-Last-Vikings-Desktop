using System;
using System.Collections.Generic;
using System.Linq;

namespace PixelCharacter;

public class SkeletonData
{
	private List<SkeletonNode> nodes;

	private int numberOfRootPieces;

	public List<SkeletonNode> Nodes => nodes;

	public SkeletonData()
	{
		nodes = new List<SkeletonNode>();
	}

	public void AddToSkeleton(string _pieceType, bool _isRoot, int _animFrames, List<string> _childPieces, Random rnd, List<char> _specialChars, string _tag)
	{
		nodes.Add(new SkeletonNode(_pieceType, _isRoot, _animFrames, _childPieces, _specialChars, _tag));
		if (_isRoot)
		{
			numberOfRootPieces++;
		}
	}

	public void AddToSkeleton(SkeletonNode _newNode)
	{
		nodes.Add(_newNode);
		if (_newNode.isRoot)
		{
			numberOfRootPieces++;
		}
	}

	public SkeletonNode GetNode(string _pieceType)
	{
		try
		{
			return nodes[nodes.FindIndex((SkeletonNode SkeletonNode) => SkeletonNode.pieceType == _pieceType)];
		}
		catch
		{
			return null;
		}
	}

	public SkeletonNode GetRandomRootNode(Random rnd)
	{
		IEnumerable<SkeletonNode> source = nodes.Where((SkeletonNode SkeletonNode) => SkeletonNode.isRoot);
		int index = rnd.Next(0, source.Count());
		return source.ElementAt(index);
	}

	public void PopulateParents()
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			foreach (SkeletonNode node in nodes)
			{
				foreach (string item in nodes[i].Children())
				{
					if (item.Contains(node.pieceType))
					{
						node.AddParent(nodes[i].pieceType);
					}
				}
			}
		}
	}

	public List<string> OtherPiecesAtMyTier(string _pieceType)
	{
		List<string> list = new List<string>();
		foreach (SkeletonNode node in nodes)
		{
			List<string> list2 = node.Children();
			foreach (string item2 in list2)
			{
				if (!item2.Contains(_pieceType))
				{
					continue;
				}
				foreach (string item3 in node.Children())
				{
					string[] array = item3.Split(',');
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (!text.Contains(_pieceType))
						{
							string item = text.Split('~')[0];
							if (!list.Contains(item))
							{
								list.Add(item);
							}
						}
					}
				}
			}
		}
		return list;
	}

	public List<string> ChildrenOf(string _pieceType)
	{
		List<string> list = new List<string>();
		string[] array = null;
		foreach (SkeletonNode node in nodes)
		{
			if (node.pieceType == _pieceType)
			{
				array = node.Children().ToArray();
				break;
			}
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(',');
			string[] array4 = array3;
			foreach (string text2 in array4)
			{
				string[] array5 = text2.Split('~');
				list.Add(array5[0]);
			}
		}
		return list;
	}

	public List<string> ParentsOf(string _pieceType)
	{
		List<string> result = new List<string>();
		foreach (SkeletonNode node in nodes)
		{
			if (node.pieceType == _pieceType)
			{
				result = node.Parents();
				break;
			}
		}
		return result;
	}

	public List<string> GetChildrenAfterWeightage(string _pieceType, Random rnd)
	{
		List<string> list = new List<string>();
		SkeletonNode skeletonNode = nodes[nodes.FindIndex((SkeletonNode SkeletonNode) => SkeletonNode.pieceType == _pieceType)];
		int num = 0;
		foreach (string item in skeletonNode.Children())
		{
			string[] array = item.Split(',');
			if (array.Length > 1)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split('~');
					dictionary.Add(array3[0], Convert.ToInt32(array3[1]));
					num += Convert.ToInt32(array3[1]);
				}
				int num3 = rnd.Next(0, num);
				int num4 = 0;
				bool flag = false;
				foreach (KeyValuePair<string, int> item2 in dictionary)
				{
					if (!flag)
					{
						if (num3 <= num4 + item2.Value)
						{
							list.Add(item2.Key);
							flag = true;
						}
						num4 += item2.Value;
					}
				}
			}
			else
			{
				list.Add(array[0]);
			}
		}
		return list;
	}

	public string GetRandomChildForThisLayerAfterWeightage(string _pieceType, Random rnd, int index)
	{
		return GetChildrenAfterWeightage(_pieceType, rnd)[index];
	}

	public bool IsRoot(string _pieceType)
	{
		bool result = false;
		foreach (SkeletonNode node in nodes)
		{
			if (node.pieceType == _pieceType)
			{
				result = node.isRoot;
			}
		}
		return result;
	}
}
