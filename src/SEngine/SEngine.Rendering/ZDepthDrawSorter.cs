using System.Collections.Generic;

namespace SEngine.Rendering;

public class ZDepthDrawSorter
{
	public List<int> DrawOrder;

	public ZDepthDrawSorter()
	{
		DrawOrder = new List<int>();
	}

	public void SortEntrierList_useBActiveToExcludeFromList(List<GameObject> gameobjects)
	{
		DrawOrder = new List<int>();
		for (int i = 0; i < gameobjects.Count; i++)
		{
			AddNewEntryToList(i, gameobjects);
		}
	}

	public void AddNewEntryToList(int IndexOfNewEntry, List<GameObject> gameobjects)
	{
		if (DrawOrder.Count == 0)
		{
			DrawOrder.Add(IndexOfNewEntry);
			return;
		}
		bool flag = false;
		for (int i = 0; i < DrawOrder.Count; i++)
		{
			if (!flag && gameobjects[IndexOfNewEntry].GetZDepth() > gameobjects[DrawOrder[i]].GetZDepth())
			{
				DrawOrder.Insert(i, IndexOfNewEntry);
				flag = true;
			}
		}
		if (!flag)
		{
			if (gameobjects[IndexOfNewEntry].GetZDepth() > gameobjects[DrawOrder[DrawOrder.Count - 1]].GetZDepth())
			{
				DrawOrder.Insert(DrawOrder.Count - 1, IndexOfNewEntry);
				flag = true;
			}
			else
			{
				DrawOrder.Add(IndexOfNewEntry);
			}
		}
	}

	public void RemoveEntryFromListByZDepthListIndex(int IndexToRemove)
	{
		DrawOrder.RemoveAt(IndexToRemove);
	}

	public void RemoveEntryFromList(int IndexOfNewEntryToFindAndRemove)
	{
		bool flag = false;
		for (int num = DrawOrder.Count - 1; num > -1; num--)
		{
			if (!flag && DrawOrder[num] == IndexOfNewEntryToFindAndRemove)
			{
				DrawOrder.RemoveAt(num);
				flag = true;
			}
		}
	}
}
