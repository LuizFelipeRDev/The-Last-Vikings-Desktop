using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;

namespace SEngine.FileInOut;

public class CSVFileReader
{
	public List<List<string>> csvFile = new List<List<string>>();

	private static string CSVMainFilePath = "";

	private static bool CSVFromServer = false;

	public static void CSVSetCustomFilePath(string inFilePath, bool isServer = true)
	{
		CSVMainFilePath = inFilePath;
		CSVFromServer = true;
	}

	public static Stream GenerateStreamFromString(string s)
	{
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(s);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		return memoryStream;
	}

	public void ReadFromStreamReader(StreamReader sr)
	{
		csvFile.Clear();
		int num = -1;
		while (sr.Peek() != -1)
		{
			csvFile.Add(new List<string>());
			num++;
			string[] array = ParseRow(ReadRow(sr));
			string[] array2 = array;
			foreach (string item in array2)
			{
				csvFile[num].Add(item);
			}
		}
	}

	public bool Read(string fileName, string _csvLocation)
	{
		return Read(fileName);
	}

	public bool Read(string fileName)
	{
		if (CSVFromServer)
		{
			fileName = FilePathUtils.GetFilePath_Server(fileName);
		}
		fileName = CSVMainFilePath + fileName;
		try
		{
			string name = Path.Combine("Content/CSV", fileName);
			using (StreamReader sr = new StreamReader(TitleContainer.OpenStream(name)))
			{
				ReadFromStreamReader(sr);
			}
			return true;
		}
		catch (Exception ex)
		{
			Logger.Print("CSVFileReader:: Read exception: " + ex.Message);
			return false;
		}
	}

	public int GetRowCount()
	{
		return csvFile.Count();
	}

	public int GetNumberOfPopulatedCellsInRow(int _index)
	{
		return csvFile[_index].Count();
	}

	public int GetColumnCount()
	{
		if (csvFile.Count() > 0)
		{
			return csvFile[0].Count();
		}
		return 0;
	}

	private bool GetColumnName(int index, out string columnName)
	{
		if (csvFile.Count() > 0 && index < csvFile[0].Count())
		{
			columnName = csvFile[0].ElementAt(index);
			return true;
		}
		columnName = "";
		return false;
	}

	public int GetColumnIndexFromName(string columnName)
	{
		if (csvFile.Count() > 0)
		{
			return csvFile[0].FindIndex((string x) => x.Contains(columnName));
		}
		return -1;
	}

	public bool GetRow(int index, out List<string> row)
	{
		if (index < csvFile.Count())
		{
			row = csvFile.ElementAt(index);
			return true;
		}
		row = new List<string>();
		return false;
	}

	public bool GetRow(int index, int startColumn, out List<string> row)
	{
		row = new List<string>();
		if (index < csvFile.Count() && startColumn < csvFile[index].Count())
		{
			List<string> list = csvFile.ElementAt(index);
			for (int i = 0; i < list.Count(); i++)
			{
				if (i >= startColumn)
				{
					row.Add(list[i]);
				}
			}
			return true;
		}
		return false;
	}

	public bool GetColumn(int index, out List<string> column)
	{
		column = new List<string>();
		if (csvFile.Count() > 0 && index < csvFile[0].Count())
		{
			for (int i = 0; i < csvFile.Count(); i++)
			{
				column.Add(csvFile[i].ElementAt(index));
			}
			return true;
		}
		return false;
	}

	public string GetCell(int Row, int Column)
	{
		string result = "Cell Empty";
		if (GetRowCount() > Row && GetColumnCount() > Column)
		{
			result = csvFile[Row].ElementAt(Column);
		}
		return result;
	}

	public bool GetColumn(int index, int startRow, out List<string> column)
	{
		column = new List<string>();
		if (csvFile.Count() > 0 && index < csvFile[0].Count() && startRow < csvFile.Count())
		{
			column.Clear();
			for (int i = 0; i < csvFile.Count(); i++)
			{
				if (i >= startRow)
				{
					column.Add(csvFile[i].ElementAt(index));
				}
			}
			return true;
		}
		return false;
	}

	private string ReadRow(StreamReader fileStream)
	{
		return fileStream.ReadLine();
	}

	private string[] ParseRow(string input)
	{
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = false;
		if (input.Count() > 0)
		{
			while (num2 < input.Count())
			{
				num3 = input.IndexOf(",", num2, StringComparison.CurrentCulture);
				if (num3 == -1)
				{
					num3 = input.Count();
					flag = true;
				}
				if (IsBreakEndOfColumn(input, num, num3))
				{
					list.Add(CleanString(input, num, num3));
					num = num3 + 1;
					num2 = num;
				}
				else
				{
					num2 = num3 + 1;
				}
				if ((flag || num2 >= input.Count()) && input.Count() > 0 && input[input.Count() - 1] == ',')
				{
					list.Add("");
				}
			}
		}
		else
		{
			list.Add("");
		}
		string[] array = new string[list.Count()];
		for (int i = 0; i < list.Count(); i++)
		{
			array[i] = list.ElementAt(i);
		}
		return array;
	}

	private string CleanString(string input, int startIndex, int stopIndex)
	{
		if (startIndex == stopIndex)
		{
			return "";
		}
		if (input.ElementAt(startIndex) != '"')
		{
			return input.Substring(startIndex, stopIndex - startIndex);
		}
		string text = input.Substring(startIndex, stopIndex - startIndex);
		text = text.Remove(0, 1);
		for (int i = 0; i < text.Count(); i++)
		{
			if (text[i] == '"' && i + 1 < text.Count() && text[i + 1] == '"')
			{
				text = text.Remove(i, 1);
			}
		}
		return text.Remove(text.Count() - 1, 1);
	}

	private bool IsBreakEndOfColumn(string input, int startIndex, int stopIndex)
	{
		if (startIndex == stopIndex)
		{
			return true;
		}
		if (input.ElementAt(startIndex) != '"')
		{
			return true;
		}
		if (input.Count() > 2 && stopIndex > 2 && input.ElementAt(stopIndex - 1) == '"' && input.ElementAt(stopIndex - 2) != '"')
		{
			return true;
		}
		return false;
	}

	public static string ConvertStringToCSVFormat(string input)
	{
		if (input.Contains('"') || input.Contains(','))
		{
			input = input.Replace("\"", "\"\"");
			input = input.Insert(0, "\"");
			input = input.Insert(input.Count(), "\"");
		}
		return input;
	}
}
