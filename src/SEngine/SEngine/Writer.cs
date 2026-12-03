using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework;
using SEngine.FileInOut;
using SEngine.Utils;

namespace SEngine;

public class Writer
{
	private SortedDictionary<string, ReadWriteData> m_data;

	private string m_originalFileName = string.Empty;

	private string m_backupFileName = string.Empty;

	private static string m_backupAppend = "_bk";

	private bool m_isEncryptionDecryptionEnabled;

	private static WriterStatus writerstatus = WriterStatus.IsReady;

	private ReadWriteData rwd_forcedkey;

	public string OriginalFileName => m_originalFileName;

	public bool IsEncryptionDecryptionEnabled => m_isEncryptionDecryptionEnabled;

	public Writer(string _fileName, bool _isEncryptionDecryptionEnabled)
	{
		m_isEncryptionDecryptionEnabled = _isEncryptionDecryptionEnabled;
		m_originalFileName = _fileName;
		m_data = new SortedDictionary<string, ReadWriteData>();
		if (FlagSettings.IgnoreKeysForSave)
		{
			m_data.Add(FlagSettings.ForcedKey, new ReadWriteData(IsStringsNotLists: true));
			rwd_forcedkey = m_data[FlagSettings.ForcedKey];
		}
	}

	public Writer(string _fileName, string _backupFileName, bool _isEncryptionDecryptionEnabled)
	{
		m_isEncryptionDecryptionEnabled = _isEncryptionDecryptionEnabled;
		m_originalFileName = _fileName;
		m_backupFileName = _backupFileName;
		m_data = new SortedDictionary<string, ReadWriteData>();
		if (FlagSettings.IgnoreKeysForSave)
		{
			m_data.Add(FlagSettings.ForcedKey, new ReadWriteData(IsStringsNotLists: true));
			rwd_forcedkey = m_data[FlagSettings.ForcedKey];
		}
	}

	public static WriterStatus GetWriterStatus()
	{
		return writerstatus;
	}

	public static void SetWriterStatus(WriterStatus newstatus)
	{
		writerstatus = newstatus;
	}

	public Writer(Reader _reader)
	{
		m_data = _reader.GetCopyOfAllData();
		m_originalFileName = _reader.OriginalFileName;
		m_isEncryptionDecryptionEnabled = _reader.IsEncryptionDecryptionEnabled;
	}

	public Writer(Writer _rhs)
	{
		m_data = new SortedDictionary<string, ReadWriteData>(_rhs.m_data);
		m_originalFileName = _rhs.m_originalFileName;
		m_isEncryptionDecryptionEnabled = _rhs.m_isEncryptionDecryptionEnabled;
	}

	private void ReplaceNullWithEmpty(ref string _replaceableStr)
	{
		if (_replaceableStr == null)
		{
			_replaceableStr = string.Empty;
		}
	}

	private void BlockRestrictedCharacters(string _input)
	{
		if (_input.Contains(Delimiters.g_saveLoadPerQueueDelim) || _input.Contains(Delimiters.g_saveLoadObjectDelim))
		{
			Logger.Print("input value " + _input + " contains restricted chars: " + Delimiters.g_saveLoadPerQueueDelim + " or " + Delimiters.g_saveLoadObjectDelim);
			Debugger.Break();
			throw new Exception("input value " + _input + " contains restricted chars: " + Delimiters.g_saveLoadPerQueueDelim + " or " + Delimiters.g_saveLoadObjectDelim);
		}
	}

	public void RemoveObjectByKey(string _key)
	{
		BlockRestrictedCharacters(_key);
		m_data.Remove(_key);
	}

	public static string BoolToString(bool _b)
	{
		if (!_b)
		{
			return "0";
		}
		return "1";
	}

	public static bool StringToBool(string _s)
	{
		if (!("0" != _s))
		{
			return false;
		}
		return true;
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

	public string PrepareAndGetDataToWrite(int _suggestedStartingSizeOfBuffer = 1048576)
	{
		StringBuilder stringBuilder = new StringBuilder(_suggestedStartingSizeOfBuffer);
		if (FlagSettings.IgnoreKeysForSave)
		{
			stringBuilder.Append(FlagSettings.ForcedKey);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.BoolCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.IntCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.LongCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.SByteCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.FloatCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.StringCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.UShortsCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.UIntsCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.ShortsCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.BytesCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.CharCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.DecimalsCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.DoublesCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.ULongsCount);
			stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
			stringBuilder.Append(rwd_forcedkey.SqueueOfBools);
			stringBuilder.Append(rwd_forcedkey.SqueueOfInts);
			stringBuilder.Append(rwd_forcedkey.SqueueOfLongs);
			stringBuilder.Append(rwd_forcedkey.SqueueOfSBytes);
			stringBuilder.Append(rwd_forcedkey.SqueueOfFloats);
			stringBuilder.Append(rwd_forcedkey.SqueueOfStrings);
			stringBuilder.Append(rwd_forcedkey.SqueueOfUShorts);
			stringBuilder.Append(rwd_forcedkey.SqueueOfUInts);
			stringBuilder.Append(rwd_forcedkey.SqueueOfShorts);
			stringBuilder.Append(rwd_forcedkey.SqueueOfBytes);
			stringBuilder.Append(rwd_forcedkey.SqueueOfChars);
			stringBuilder.Append(rwd_forcedkey.SqueueOfDecimals);
			stringBuilder.Append(rwd_forcedkey.SqueueOfDoubles);
			stringBuilder.Append(rwd_forcedkey.SqueueOfULongs);
		}
		else
		{
			foreach (KeyValuePair<string, ReadWriteData> datum in m_data)
			{
				stringBuilder.Append(datum.Key);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfBools.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfInts.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfLongs.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfSBytes.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfFloats.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfStrings.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfUShorts.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfUInts.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfShorts.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfBytes.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfChars.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfDecimals.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfDoubles.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				stringBuilder.Append(datum.Value.queueOfULongs.Count);
				stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				for (int i = 0; i < datum.Value.queueOfBools.Count; i++)
				{
					stringBuilder.Append(BoolToString(datum.Value.queueOfBools[i]));
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int j = 0; j < datum.Value.queueOfInts.Count; j++)
				{
					stringBuilder.Append(datum.Value.queueOfInts[j]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int k = 0; k < datum.Value.queueOfLongs.Count; k++)
				{
					stringBuilder.Append(datum.Value.queueOfLongs[k]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int l = 0; l < datum.Value.queueOfSBytes.Count; l++)
				{
					stringBuilder.Append(datum.Value.queueOfSBytes[l]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int m = 0; m < datum.Value.queueOfFloats.Count; m++)
				{
					stringBuilder.Append(datum.Value.queueOfFloats[m].ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int n = 0; n < datum.Value.queueOfStrings.Count; n++)
				{
					stringBuilder.Append(datum.Value.queueOfStrings[n]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num = 0; num < datum.Value.queueOfUShorts.Count; num++)
				{
					stringBuilder.Append(datum.Value.queueOfUShorts[num]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num2 = 0; num2 < datum.Value.queueOfUInts.Count; num2++)
				{
					stringBuilder.Append(datum.Value.queueOfUInts[num2]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num3 = 0; num3 < datum.Value.queueOfShorts.Count; num3++)
				{
					stringBuilder.Append(datum.Value.queueOfShorts[num3]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num4 = 0; num4 < datum.Value.queueOfBytes.Count; num4++)
				{
					stringBuilder.Append(datum.Value.queueOfBytes[num4]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num5 = 0; num5 < datum.Value.queueOfChars.Count; num5++)
				{
					stringBuilder.Append(datum.Value.queueOfChars[num5]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num6 = 0; num6 < datum.Value.queueOfDecimals.Count; num6++)
				{
					stringBuilder.Append(datum.Value.queueOfDecimals[num6].ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num7 = 0; num7 < datum.Value.queueOfDoubles.Count; num7++)
				{
					stringBuilder.Append(datum.Value.queueOfDoubles[num7].ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				for (int num8 = 0; num8 < datum.Value.queueOfULongs.Count; num8++)
				{
					stringBuilder.Append(datum.Value.queueOfULongs[num8]);
					stringBuilder.Append(Delimiters.g_saveLoadPerQueueDelim);
				}
				stringBuilder.Append(Delimiters.g_saveLoadObjectDelim);
			}
			stringBuilder.Length--;
		}
		return stringBuilder.ToString();
	}

	public void Close(bool shoudlBackup = false, int _suggestedStartingSizeOfBuffer = 1048576)
	{
		Close(shoudlBackup, 1048576, -1);
	}

	public void Close(int UID, bool shoudlBackup = false)
	{
		Close(shoudlBackup, 1048576, UID);
	}

	private void Close(bool shoudlBackup, int _suggestedStartingSizeOfBuffer, int playerslot = -1)
	{
		Logger.Print("Writer.Close");
		string text = PrepareAndGetDataToWrite(_suggestedStartingSizeOfBuffer);
		if (m_isEncryptionDecryptionEnabled)
		{
			text = StringCipher.Encrypt(text, PassPhrases.UserPrivateKey);
		}
		if (text == null || text.Length == 0)
		{
			throw new NullReferenceException("final should not be null or empty! Don't proceed to save!");
		}
		if (shoudlBackup)
		{
			try
			{
				if (File.Exists(FilePathUtils.GetWritableFilePath_Android(m_originalFileName)))
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder(m_originalFileName);
						stringBuilder.Append(m_backupAppend);
						File.Copy(FilePathUtils.GetWritableFilePath_Android(m_originalFileName), FilePathUtils.GetWritableFilePath_Android(stringBuilder.ToString()), overwrite: true);
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception)
			{
			}
		}
		try
		{
			using StreamWriter streamWriter = new StreamWriter(FilePathUtils.GetWritableFilePath_Android(m_originalFileName));
			streamWriter.Write(text);
		}
		catch (Exception ex3)
		{
			Logger.Print(ex3.Message);
			Logger.Log("Writer", ex3.Message);
		}
	}

	public void WriteBool(string _key, bool _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfBools.Append(BoolToString(_x));
			rwd_forcedkey.SqueueOfBools.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.BoolCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfBools.Add(_x);
	}

	public void ReplaceBool(string _key, int _index, bool _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfBools.Append(BoolToString(_x));
			rwd_forcedkey.SqueueOfBools.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.BoolCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfBools.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfBools[_index] = _x;
	}

	public void WriteInt(string _key, int _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfInts.Append(_x);
			rwd_forcedkey.SqueueOfInts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.IntCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfInts.Add(_x);
	}

	public void ReplaceInt(string _key, int _index, int _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfInts.Append(_x);
			rwd_forcedkey.SqueueOfInts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.IntCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfInts.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfInts[_index] = _x;
	}

	public void WriteInt32(string _key, int _x)
	{
		ReplaceNullWithEmpty(ref _key);
		BlockRestrictedCharacters(_key);
		WriteInt(_key, _x);
	}

	public void ReplaceInt32(string _key, int _index, int _x)
	{
		ReplaceInt(_key, _index, _x);
	}

	public void WriteDateTime(string _key, DateTime datetime)
	{
		WriteLong(_key, datetime.Ticks);
	}

	public void WriteVector3(string _key, Vector3 vector3)
	{
		WriteFloat(_key, vector3.X);
		WriteFloat(_key, vector3.Y);
		WriteFloat(_key, vector3.Z);
	}

	public void WriteVector2(string _key, Vector2 vector2)
	{
		WriteFloat(_key, vector2.X);
		WriteFloat(_key, vector2.Y);
	}

	public void WriteLong(string _key, long _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfLongs.Append(_x);
			rwd_forcedkey.SqueueOfLongs.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.LongCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfLongs.Add(_x);
	}

	public void ReplaceLong(string _key, int _index, long _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfLongs.Append(_x);
			rwd_forcedkey.SqueueOfLongs.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.LongCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfLongs.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfLongs[_index] = _x;
	}

	public void WriteInt64(string _key, long _x)
	{
		WriteLong(_key, _x);
	}

	public void ReplaceInt64(string _key, int _index, long _x)
	{
		ReplaceLong(_key, _index, _x);
	}

	public void WriteSbyte(string _key, sbyte _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfSBytes.Append(_x);
			rwd_forcedkey.SqueueOfSBytes.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.SByteCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfSBytes.Add(_x);
	}

	public void ReplaceSbyte(string _key, int _index, sbyte _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfSBytes.Append(_x);
			rwd_forcedkey.SqueueOfSBytes.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.SByteCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfSBytes.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfSBytes[_index] = _x;
	}

	public void WriteFloat(string _key, float _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfFloats.Append(_x);
			rwd_forcedkey.SqueueOfFloats.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.FloatCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfFloats.Add(_x);
	}

	public void ReplaceFloat(string _key, int _index, float _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfFloats.Append(_x);
			rwd_forcedkey.SqueueOfFloats.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.FloatCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfFloats.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfFloats[_index] = _x;
	}

	public void WriteString(string _key, string _x)
	{
		ReplaceNullWithEmpty(ref _key);
		ReplaceNullWithEmpty(ref _x);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfStrings.Append(_x);
			rwd_forcedkey.SqueueOfStrings.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.StringCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfStrings.Add(_x);
	}

	public void ReplaceString(string _key, int _index, string _x)
	{
		ReplaceNullWithEmpty(ref _key);
		ReplaceNullWithEmpty(ref _x);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfStrings.Append(_x);
			rwd_forcedkey.SqueueOfStrings.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.StringCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfStrings.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfStrings[_index] = _x;
	}

	public void WriteUShort(string _key, ushort _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfUShorts.Append(_x);
			rwd_forcedkey.SqueueOfUShorts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.UShortsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfUShorts.Add(_x);
	}

	public void ReplaceUShort(string _key, int _index, ushort _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfUShorts.Append(_x);
			rwd_forcedkey.SqueueOfUShorts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.UShortsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfUShorts.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfUShorts[_index] = _x;
	}

	public void WriteUInt(string _key, uint _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfUInts.Append(_x);
			rwd_forcedkey.SqueueOfUInts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.UIntsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfUInts.Add(_x);
	}

	public void ReplaceUInt(string _key, int _index, uint _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfUInts.Append(_x);
			rwd_forcedkey.SqueueOfUInts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.UIntsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfUInts.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfUInts[_index] = _x;
	}

	public void WriteShort(string _key, short _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfShorts.Append(_x);
			rwd_forcedkey.SqueueOfShorts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.ShortsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfShorts.Add(_x);
	}

	public void ReplaceShort(string _key, int _index, short _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfShorts.Append(_x);
			rwd_forcedkey.SqueueOfShorts.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.ShortsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfShorts.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfShorts[_index] = _x;
	}

	public void WriteByte(string _key, byte _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfBytes.Append(_x);
			rwd_forcedkey.SqueueOfBytes.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.BytesCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfBytes.Add(_x);
	}

	public void ReplaceByte(string _key, int _index, byte _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfBytes.Append(_x);
			rwd_forcedkey.SqueueOfBytes.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.BytesCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfBytes.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfBytes[_index] = _x;
	}

	public void WriteChar(string _key, char _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfChars.Append(_x);
			rwd_forcedkey.SqueueOfChars.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.CharCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfChars.Add(_x);
	}

	public void ReplaceChar(string _key, int _index, char _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfChars.Append(_x);
			rwd_forcedkey.SqueueOfChars.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.CharCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfChars.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfChars[_index] = _x;
	}

	public void WriteDecimal(string _key, decimal _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfDecimals.Append(_x);
			rwd_forcedkey.SqueueOfDecimals.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.DecimalsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfDecimals.Add(_x);
	}

	public void ReplaceDecimal(string _key, int _index, decimal _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfDecimals.Append(_x);
			rwd_forcedkey.SqueueOfDecimals.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.DecimalsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfDecimals.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfDecimals[_index] = _x;
	}

	public void WriteDouble(string _key, double _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfDoubles.Append(_x);
			rwd_forcedkey.SqueueOfDoubles.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.DoublesCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfDoubles.Add(_x);
	}

	public void ReplaceDouble(string _key, int _index, double _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfDoubles.Append(_x);
			rwd_forcedkey.SqueueOfDoubles.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.DoublesCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfDoubles.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfDoubles[_index] = _x;
	}

	public void WriteULong(string _key, ulong _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfULongs.Append(_x);
			rwd_forcedkey.SqueueOfULongs.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.ULongsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			m_data.Add(_key, new ReadWriteData());
		}
		m_data[_key].queueOfULongs.Add(_x);
	}

	public void ReplaceULong(string _key, int _index, ulong _x)
	{
		ReplaceNullWithEmpty(ref _key);
		if (FlagSettings.IgnoreKeysForSave)
		{
			rwd_forcedkey.SqueueOfULongs.Append(_x);
			rwd_forcedkey.SqueueOfULongs.Append(Delimiters.g_saveLoadPerQueueDelim);
			rwd_forcedkey.ULongsCount++;
			return;
		}
		if (!m_data.ContainsKey(_key))
		{
			throw new ArgumentException("this key does not exist: " + _key);
		}
		if (_index >= m_data[_key].queueOfULongs.Count)
		{
			throw new ArgumentException("index out of range: " + _index);
		}
		m_data[_key].queueOfULongs[_index] = _x;
	}

	public void Write(string _key, bool _x)
	{
		WriteBool(_key, _x);
	}

	public void Write(string _key, byte _x)
	{
		WriteByte(_key, _x);
	}

	public void Write(string _key, char _x)
	{
		WriteChar(_key, _x);
	}

	public void Write(string _key, decimal _x)
	{
		WriteDecimal(_key, _x);
	}

	public void Write(string _key, double _x)
	{
		WriteDouble(_key, _x);
	}

	public void Write(string _key, float _x)
	{
		WriteFloat(_key, _x);
	}

	public void Write(string _key, int _x)
	{
		WriteInt(_key, _x);
	}

	public void Write(string _key, long _x)
	{
		WriteLong(_key, _x);
	}

	public void Write(string _key, sbyte _x)
	{
		WriteSbyte(_key, _x);
	}

	public void Write(string _key, short _x)
	{
		WriteShort(_key, _x);
	}

	public void Write(string _key, string _x)
	{
		WriteString(_key, _x);
	}

	public void Write(string _key, uint _x)
	{
		WriteUInt(_key, _x);
	}

	public void Write(string _key, ulong _x)
	{
		WriteULong(_key, _x);
	}

	public void Write(string _key, ushort _x)
	{
		WriteUShort(_key, _x);
	}
}
