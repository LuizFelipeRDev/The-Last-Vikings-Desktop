using System;
using System.IO;
using Microsoft.Xna.Framework;
using SEngine.Utils;

namespace SEngine.FileInOut;

public class EncryptedCSVFileReader
{
	public CSVFileReader myCSVFileReader = new CSVFileReader();

	public bool Read(string fileName, bool _isEncryptionDecryptionEnabled)
	{
		if (!_isEncryptionDecryptionEnabled)
		{
			return myCSVFileReader.Read(fileName);
		}
		try
		{
			string fileName2 = Path.Combine("Content/CSV", fileName);
			string desktopPath = Path.Combine(AppContext.BaseDirectory, fileName2);
			if (!File.Exists(desktopPath))
			{
				desktopPath = fileName2;
			}
			using (StreamReader streamReader = new StreamReader(File.OpenRead(desktopPath)))
			{
				string cipherText = streamReader.ReadToEnd();
				cipherText = StringCipher.Decrypt(cipherText, PassPhrases.UserPrivateKey);
				using StreamReader sr = new StreamReader(CSVFileReader.GenerateStreamFromString(cipherText));
				myCSVFileReader.ReadFromStreamReader(sr);
			}
			return true;
		}
		catch (Exception ex)
		{
			Logger.Print("EncryptedCSVFileReader::Read exception: " + ex.Message);
			return false;
		}
	}
}
