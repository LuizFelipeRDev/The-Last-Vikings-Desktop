using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine.FileInOut;

namespace PixelCharacter.Costumes;

public class CostumeCSVParser
{
	public static CostumeData ParseCSVData(CSVFileReader _reader, SkeletonData _skeletonData)
	{
		CostumeData costumeData = new CostumeData();
		for (int i = 1; i < _reader.GetRowCount(); i++)
		{
			List<string> row = new List<string>();
			_reader.GetRow(i, out row);
			string pieceType = row[8].Trim();
			SkeletonNode node = _skeletonData.GetNode(pieceType);
			Rectangle rect = new Rectangle(Convert.ToInt32(row[1]), Convert.ToInt32(row[2]), Convert.ToInt32(row[3]), Convert.ToInt32(row[4]));
			float y = float.Parse(row[5]);
			float num = 0f;
			if (!string.IsNullOrEmpty(row[6]))
			{
				string text = row[6];
				float num2 = 1f;
				int num3 = 0;
				int num4 = 0;
				bool flag = true;
				string text2 = "";
				try
				{
					for (int j = 0; j < text.Length; j++)
					{
						if (text[j] == '-')
						{
							num2 = -1f;
						}
						else if (text[j] == '.')
						{
							num = float.Parse(text2);
							flag = false;
							text2 = "";
						}
						else
						{
							text2 += text[j];
						}
					}
					if (text2.Length > 0)
					{
						num = ((!flag) ? (num + float.Parse(text2) * 0.1f) : float.Parse(text2));
					}
					num *= num2;
				}
				catch
				{
				}
			}
			string text3 = row[7];
			int frames = 0;
			if (node != null)
			{
				frames = ((!(text3 != "")) ? node.animFrames : Convert.ToInt32(text3));
			}
			costumeData.AddPiece(new CostumePiece(row[0], pieceType, rect, new Vector2(num, y), frames, 0));
		}
		return costumeData;
	}
}
