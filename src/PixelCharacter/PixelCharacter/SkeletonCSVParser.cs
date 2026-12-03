using System;
using System.Collections.Generic;
using SEngine.FileInOut;

namespace PixelCharacter;

public class SkeletonCSVParser
{
	public static SkeletonData ParseSkeletonData(CSVFileReader _reader, Random rnd)
	{
		SkeletonData skeletonData = new SkeletonData();
		for (int i = 1; i < _reader.GetRowCount(); i++)
		{
			List<string> row = new List<string>();
			_reader.GetRow(i, out row);
			List<char> list = new List<char>();
			string text = row[_reader.GetColumnIndexFromName("PieceType")];
			if (text.Contains('#'))
			{
				list.Add('#');
				text = text.Replace("#", "");
			}
			bool flag = false;
			flag = row[_reader.GetColumnIndexFromName("Root")] == "T";
			int animFrames = Convert.ToInt32(row[_reader.GetColumnIndexFromName("BaseNumberOfAnimationFrames")]);
			int columnIndexFromName = _reader.GetColumnIndexFromName("Children");
			int numberOfPopulatedCellsInRow = _reader.GetNumberOfPopulatedCellsInRow(i);
			numberOfPopulatedCellsInRow -= columnIndexFromName;
			int num = columnIndexFromName + numberOfPopulatedCellsInRow;
			List<string> list2 = new List<string>();
			for (int j = columnIndexFromName; j < num; j++)
			{
				list2.Add(row[j]);
			}
			string tag = string.Empty;
			int columnIndexFromName2 = _reader.GetColumnIndexFromName("Tag");
			if (-1 != columnIndexFromName2)
			{
				tag = row[columnIndexFromName2];
			}
			skeletonData.AddToSkeleton(text, flag, animFrames, list2, rnd, list, tag);
		}
		skeletonData.PopulateParents();
		return skeletonData;
	}
}
