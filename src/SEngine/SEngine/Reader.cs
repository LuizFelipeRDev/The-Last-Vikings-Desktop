using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework;
using SEngine.FileInOut;
using SEngine.Utils;

namespace SEngine;

public class Reader
{
	public enum ERROR_CODE
	{
		SUCCESS,
		NO_KEY_FOUND,
		NO_VALUE_FOUND
	}

	public enum ReaderWriterIOExceptionType
	{
		READ_FAIL,
		WRITE_FAIL,
		FILE_MISSING,
		MISC
	}

	public class ReaderWriterIOException : Exception
	{
		public string ErrorString { get; protected set; }

		public ReaderWriterIOExceptionType ErrorCode { get; protected set; }

		protected internal ReaderWriterIOException()
		{
		}

		protected internal ReaderWriterIOException(string inError)
		{
			ErrorString = inError;
			ErrorCode = ReaderWriterIOExceptionType.MISC;
		}

		protected internal ReaderWriterIOException(string inError, ReaderWriterIOExceptionType inECode)
		{
			ErrorString = inError;
			ErrorCode = inECode;
		}
	}

	private SortedDictionary<string, ReadWriteData> m_data;

	private string m_originalFileName = string.Empty;

	private static string m_backupAppend = "_bk";

	private bool m_isEncryptionDecryptionEnabled;

	private ReadWriteData rwd_forcedkey;

	public string OriginalFileName => m_originalFileName;

	public bool IsEncryptionDecryptionEnabled => m_isEncryptionDecryptionEnabled;

	public static string GetBackupFileName(string _fileName)
	{
		return new StringBuilder(_fileName).Append(m_backupAppend).ToString();
	}

	public static bool DoesFileExist(string _fileName, string directory = null)
	{
		try
		{
			return File.Exists(FilePathUtils.GetWritableFilePath_Android(_fileName));
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void DeleteFile(string _fileName)
	{
		try
		{
			File.Delete(FilePathUtils.GetWritableFilePath_Android(_fileName));
		}
		catch (Exception)
		{
		}
	}

	public Reader()
	{
		m_data = new SortedDictionary<string, ReadWriteData>();
	}

	public Reader(string _fileName, bool _isEncryptionDecryptionEnabled)
	{
		ReadFromFile(_fileName, _isEncryptionDecryptionEnabled);
	}

	public Reader(Reader _rhs)
	{
		m_data = _rhs.GetCopyOfAllData();
		m_originalFileName = _rhs.m_originalFileName;
		m_isEncryptionDecryptionEnabled = _rhs.m_isEncryptionDecryptionEnabled;
	}

	public void ReadFromFile(string _fileName, bool _isEncryptionDecryptionEnabled, int userID = -1)
	{
		m_isEncryptionDecryptionEnabled = _isEncryptionDecryptionEnabled;
		m_originalFileName = _fileName;
		m_data = new SortedDictionary<string, ReadWriteData>();
		string text = string.Empty;
		try
		{
			using StreamReader streamReader = new StreamReader(FilePathUtils.GetWritableFilePath_Android(m_originalFileName));
			text = streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			Logger.Print(ex.Message);
			Logger.Log("Reader", ex.Message);
			try
			{
				StringBuilder stringBuilder = new StringBuilder(m_originalFileName);
				stringBuilder.Append(m_backupAppend);
				using StreamReader streamReader2 = new StreamReader(FilePathUtils.GetWritableFilePath_Android(m_originalFileName));
				text = streamReader2.ReadToEnd();
			}
			catch (Exception)
			{
				Logger.Print(ex.Message);
				Logger.Log("Reader", ex.Message);
			}
		}
		if (ThreadedSaveStatus.GetIsThreadedSave() && !ThreadedSaveStatus.AutoSimForPC)
		{
			return;
		}
		Logger.Print("Reader::read from file: " + _fileName + ", encrypted name: " + m_originalFileName);
		if (!string.IsNullOrEmpty(text))
		{
			if (m_isEncryptionDecryptionEnabled)
			{
				text = StringCipher.Decrypt(text, PassPhrases.UserPrivateKey);
			}
			FromString(text);
			if (ThreadedSaveStatus.AutoSimForPC)
			{
				ThreadedSaveStatus.LastLoadedString = text;
				ThreadedSaveStatus.threadedWriteState = ThreadedWriteState.ReadSuccess;
			}
		}
	}

	public void FromString(string _content)
	{
		char[] separator = new char[1] { Delimiters.g_saveLoadPerQueueDelim[0] };
		char[] separator2 = new char[1] { Delimiters.g_saveLoadObjectDelim[0] };
		string[] array = _content.Split(separator2, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(separator, StringSplitOptions.None);
				string text = array2[0];
				int num = Convert.ToInt32(array2[1]);
				int num2 = Convert.ToInt32(array2[2]);
				int num3 = Convert.ToInt32(array2[3]);
				int num4 = Convert.ToInt32(array2[4]);
				int num5 = Convert.ToInt32(array2[5]);
				int num6 = Convert.ToInt32(array2[6]);
				int num7 = Convert.ToInt32(array2[7]);
				int num8 = Convert.ToInt32(array2[8]);
				int num9 = Convert.ToInt32(array2[9]);
				int num10 = Convert.ToInt32(array2[10]);
				int num11 = Convert.ToInt32(array2[11]);
				int num12 = Convert.ToInt32(array2[12]);
				int num13 = Convert.ToInt32(array2[13]);
				int num14 = Convert.ToInt32(array2[14]);
				ReadWriteData readWriteData = new ReadWriteData(num, num2, num3, num4, num5, num6, num7, num8, num9, num10, num11, num12, num13, num14);
				int num15 = 14;
				for (int j = 0; j < num; j++)
				{
					readWriteData.queueOfBools.Add(Writer.StringToBool(array2[++num15]));
				}
				for (int k = 0; k < num2; k++)
				{
					readWriteData.queueOfInts.Add(Convert.ToInt32(array2[++num15]));
				}
				for (int l = 0; l < num3; l++)
				{
					readWriteData.queueOfLongs.Add(Convert.ToInt64(array2[++num15]));
				}
				for (int m = 0; m < num4; m++)
				{
					readWriteData.queueOfSBytes.Add(Convert.ToSByte(array2[++num15]));
				}
				for (int n = 0; n < num5; n++)
				{
					readWriteData.queueOfFloats.Add(Convert.ToSingle(array2[++num15], CultureInfo.InvariantCulture));
				}
				for (int num16 = 0; num16 < num6; num16++)
				{
					readWriteData.queueOfStrings.Add(array2[++num15]);
				}
				for (int num17 = 0; num17 < num7; num17++)
				{
					readWriteData.queueOfUShorts.Add(Convert.ToUInt16(array2[++num15]));
				}
				for (int num18 = 0; num18 < num8; num18++)
				{
					readWriteData.queueOfUInts.Add(Convert.ToUInt32(array2[++num15]));
				}
				for (int num19 = 0; num19 < num9; num19++)
				{
					readWriteData.queueOfShorts.Add(Convert.ToInt16(array2[++num15]));
				}
				for (int num20 = 0; num20 < num10; num20++)
				{
					readWriteData.queueOfBytes.Add(Convert.ToByte(array2[++num15]));
				}
				for (int num21 = 0; num21 < num11; num21++)
				{
					readWriteData.queueOfChars.Add(Convert.ToChar(array2[++num15]));
				}
				for (int num22 = 0; num22 < num12; num22++)
				{
					readWriteData.queueOfDecimals.Add(Convert.ToDecimal(array2[++num15], CultureInfo.InvariantCulture));
				}
				for (int num23 = 0; num23 < num13; num23++)
				{
					readWriteData.queueOfDoubles.Add(Convert.ToDouble(array2[++num15], CultureInfo.InvariantCulture));
				}
				for (int num24 = 0; num24 < num14; num24++)
				{
					readWriteData.queueOfULongs.Add(Convert.ToUInt64(array2[++num15]));
				}
				if (!FlagSettings.IgnoreKeysForSave && m_data.ContainsKey(text))
				{
					Logger.Print("overriding data because a duplicate key is found: " + text);
					m_data[text] = readWriteData;
				}
				else
				{
					m_data.Add(text, readWriteData);
				}
				if (FlagSettings.IgnoreKeysForSave)
				{
					rwd_forcedkey = m_data[FlagSettings.ForcedKey];
				}
			}
		}
	}

	public int ElementCount()
	{
		int num = 0;
		foreach (KeyValuePair<string, ReadWriteData> datum in m_data)
		{
			num += datum.Value.queueOfBools.Count;
			num += datum.Value.queueOfInts.Count;
			num += datum.Value.queueOfLongs.Count;
			num += datum.Value.queueOfSBytes.Count;
			num += datum.Value.queueOfFloats.Count;
			num += datum.Value.queueOfStrings.Count;
			num += datum.Value.queueOfUShorts.Count;
			num += datum.Value.queueOfBytes.Count;
			num += datum.Value.queueOfChars.Count;
			num += datum.Value.queueOfDecimals.Count;
			num += datum.Value.queueOfDoubles.Count;
			num += datum.Value.queueOfULongs.Count;
		}
		return num;
	}

	public int Count<T>()
	{
		int num = 0;
		if (typeof(T) == typeof(bool))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum in m_data)
			{
				num += datum.Value.queueOfBools.Count;
			}
		}
		else if (typeof(T) == typeof(int))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum2 in m_data)
			{
				num += datum2.Value.queueOfInts.Count;
			}
		}
		else if (typeof(T) == typeof(long))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum3 in m_data)
			{
				num += datum3.Value.queueOfLongs.Count;
			}
		}
		else if (typeof(T) == typeof(sbyte))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum4 in m_data)
			{
				num += datum4.Value.queueOfSBytes.Count;
			}
		}
		else if (typeof(T) == typeof(float))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum5 in m_data)
			{
				num += datum5.Value.queueOfFloats.Count;
			}
		}
		else if (typeof(T) == typeof(string))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum6 in m_data)
			{
				num += datum6.Value.queueOfStrings.Count;
			}
		}
		else if (typeof(T) == typeof(ushort))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum7 in m_data)
			{
				num += datum7.Value.queueOfUShorts.Count;
			}
		}
		else if (typeof(T) == typeof(byte))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum8 in m_data)
			{
				num += datum8.Value.queueOfBytes.Count;
			}
		}
		else if (typeof(T) == typeof(char))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum9 in m_data)
			{
				num += datum9.Value.queueOfChars.Count;
			}
		}
		else if (typeof(T) == typeof(decimal))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum10 in m_data)
			{
				num += datum10.Value.queueOfDecimals.Count;
			}
		}
		else if (typeof(T) == typeof(double))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum11 in m_data)
			{
				num += datum11.Value.queueOfDoubles.Count;
			}
		}
		else if (typeof(T) == typeof(ulong))
		{
			foreach (KeyValuePair<string, ReadWriteData> datum12 in m_data)
			{
				num += datum12.Value.queueOfULongs.Count;
			}
		}
		return num;
	}

	public ERROR_CODE GetDataBlock(string _key, ref ReadWriteData _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey;
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		_out = m_data[_key];
		return ERROR_CODE.SUCCESS;
	}

	public SortedDictionary<string, ReadWriteData> GetCopyOfAllData()
	{
		return new SortedDictionary<string, ReadWriteData>(m_data);
	}

	public ERROR_CODE ReadBool(string _key, ref bool _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfBools[0];
			rwd_forcedkey.queueOfBools.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfBools.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfBools[0];
		readWriteData.queueOfBools.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadInt(string _key, ref int _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfInts[0];
			rwd_forcedkey.queueOfInts.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfInts.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfInts[0];
		_ = _out;
		_ = 12345;
		readWriteData.queueOfInts.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadInt32(string _key, ref int _out)
	{
		return ReadInt(_key, ref _out);
	}

	public ERROR_CODE ReadLong(string _key, ref long _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfLongs[0];
			rwd_forcedkey.queueOfLongs.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfLongs.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfLongs[0];
		readWriteData.queueOfLongs.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadInt64(string _key, ref long _out)
	{
		return ReadLong(_key, ref _out);
	}

	public ERROR_CODE ReadSByte(string _key, ref sbyte _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfSBytes[0];
			rwd_forcedkey.queueOfSBytes.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfSBytes.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfSBytes[0];
		readWriteData.queueOfSBytes.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadFloat(string _key, ref float _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfFloats[0];
			rwd_forcedkey.queueOfFloats.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfFloats.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfFloats[0];
		readWriteData.queueOfFloats.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadString(string _key, ref string _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfStrings[0];
			rwd_forcedkey.queueOfStrings.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfStrings.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfStrings[0];
		readWriteData.queueOfStrings.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public Vector2 ReadVector2(string _key)
	{
		float _out = 0f;
		ReadFloat(_key, ref _out);
		Vector2 result = default(Vector2);
		result.X = _out;
		ReadFloat(_key, ref _out);
		result.Y = _out;
		return result;
	}

	public Vector3 ReadVector3(string _key)
	{
		float _out = 0f;
		ReadFloat(_key, ref _out);
		Vector3 result = default(Vector3);
		result.X = _out;
		ReadFloat(_key, ref _out);
		result.Y = _out;
		ReadFloat(_key, ref _out);
		result.Z = _out;
		return result;
	}

	public ERROR_CODE ReadUShort(string _key, ref ushort _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfUShorts[0];
			rwd_forcedkey.queueOfUShorts.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfUShorts.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfUShorts[0];
		readWriteData.queueOfUShorts.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public DateTime ReadDateTime(string _key)
	{
		long _out = 0L;
		ReadLong(_key, ref _out);
		return new DateTime(_out);
	}

	public ERROR_CODE ReadUInt(string _key, ref uint _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfUInts[0];
			rwd_forcedkey.queueOfUInts.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfUInts.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfUInts[0];
		readWriteData.queueOfUInts.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadShort(string _key, ref short _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfShorts[0];
			rwd_forcedkey.queueOfShorts.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfShorts.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfShorts[0];
		readWriteData.queueOfShorts.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadByte(string _key, ref byte _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfBytes[0];
			rwd_forcedkey.queueOfBytes.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfBytes.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfBytes[0];
		readWriteData.queueOfBytes.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadChar(string _key, ref char _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfChars[0];
			rwd_forcedkey.queueOfChars.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfChars.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfChars[0];
		readWriteData.queueOfChars.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadDecimal(string _key, ref decimal _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfDecimals[0];
			rwd_forcedkey.queueOfDecimals.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfDecimals.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfDecimals[0];
		readWriteData.queueOfDecimals.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadDouble(string _key, ref double _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfDoubles[0];
			rwd_forcedkey.queueOfDoubles.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfDoubles.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfDoubles[0];
		readWriteData.queueOfDoubles.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}

	public ERROR_CODE ReadULong(string _key, ref ulong _out)
	{
		if (FlagSettings.IgnoreKeysForSave)
		{
			_out = rwd_forcedkey.queueOfULongs[0];
			rwd_forcedkey.queueOfULongs.RemoveAt(0);
			return ERROR_CODE.SUCCESS;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new Exception("Reader::ERROR_CODE.NO_KEY_FOUND: " + _key);
		}
		ReadWriteData readWriteData = m_data[_key];
		if (readWriteData.queueOfULongs.Count == 0)
		{
			throw new Exception("Reader::ERROR_CODE.NO_VALUE_FOUND for this key: " + _key);
		}
		_out = readWriteData.queueOfULongs[0];
		readWriteData.queueOfULongs.RemoveAt(0);
		return ERROR_CODE.SUCCESS;
	}
}
