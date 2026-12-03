using System;
using System.IO;
using System.Linq;

namespace SEngine.FileInOut;

public static class FilePathUtils
{
	public static string StripToFileNameOnly(string _originalFilePath)
	{
		string[] source = _originalFilePath.Split(new string[2] { "/", "\\" }, StringSplitOptions.RemoveEmptyEntries);
		return source.Last();
	}

	public static string GetFilePath_UnityWebPlayer(string fileName)
	{
		string[] array = ((!fileName.Contains('/')) ? fileName.Split('\'') : fileName.Split('/'));
		return "CSV/" + array[array.Count() - 1].Split('.')[0];
	}

	public static string GetFilePath_Server(string fileName)
	{
		string text = fileName;
		string[] array = ((!text.Contains('/')) ? text.Split('\'') : text.Split('/'));
		text = array[array.Count() - 1];
		return "CSV/" + text;
	}

	public static long GetStringSize(string inData)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Desktop equivalent of the Android external-files-dir helper.
	/// </summary>
	public static string WritableRoot
	{
		get
		{
			string root = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"TheLastVikings");
			Directory.CreateDirectory(root);
			return root;
		}
	}

	public static string GetWritableFilePath_Android(string _originalPath)
	{
		return Path.Combine(WritableRoot, _originalPath);
	}

	public static bool StorageHasEnoughFreeSpace(long minMemoryRequired = 1048576L)
	{
		try
		{
			string rootPath = Path.GetPathRoot(WritableRoot);
			DriveInfo drive = new DriveInfo(rootPath);
			return drive.AvailableFreeSpace > minMemoryRequired;
		}
		catch
		{
			return true;
		}
	}
}
