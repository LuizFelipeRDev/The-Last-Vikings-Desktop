using System.Collections.Generic;
using System.Text;

namespace SEngine;

public class ReadWriteData
{
	public List<bool> queueOfBools;

	public List<int> queueOfInts;

	public List<long> queueOfLongs;

	public List<sbyte> queueOfSBytes;

	public List<float> queueOfFloats;

	public List<string> queueOfStrings;

	public List<ushort> queueOfUShorts;

	public List<uint> queueOfUInts;

	public List<short> queueOfShorts;

	public List<byte> queueOfBytes;

	public List<char> queueOfChars;

	public List<decimal> queueOfDecimals;

	public List<double> queueOfDoubles;

	public List<ulong> queueOfULongs;

	public StringBuilder SqueueOfBools;

	public StringBuilder SqueueOfInts;

	public StringBuilder SqueueOfLongs;

	public StringBuilder SqueueOfSBytes;

	public StringBuilder SqueueOfFloats;

	public StringBuilder SqueueOfStrings;

	public StringBuilder SqueueOfUShorts;

	public StringBuilder SqueueOfUInts;

	public StringBuilder SqueueOfShorts;

	public StringBuilder SqueueOfBytes;

	public StringBuilder SqueueOfChars;

	public StringBuilder SqueueOfDecimals;

	public StringBuilder SqueueOfDoubles;

	public StringBuilder SqueueOfULongs;

	public int BoolCount;

	public int IntCount;

	public int LongCount;

	public int SByteCount;

	public int FloatCount;

	public int StringCount;

	public int UShortsCount;

	public int UIntsCount;

	public int ShortsCount;

	public int BytesCount;

	public int CharCount;

	public int DecimalsCount;

	public int DoublesCount;

	public int ULongsCount;

	public ReadWriteData(int _reserveBool = 2048, int _reserveInt = 2048, int _reserveLong = 2048, int _reserveSByte = 2048, int _reserveFloat = 2048, int _reserveString = 2048, int _reserveUShort = 2048, int _reserveUInt = 2048, int _reserveShort = 2048, int _reserveByte = 2048, int _reserveChar = 2048, int _reserveDecimal = 2048, int _reserveDouble = 2048, int _reserveULong = 2048)
	{
		queueOfBools = new List<bool>(_reserveBool);
		queueOfInts = new List<int>(_reserveInt);
		queueOfLongs = new List<long>(_reserveLong);
		queueOfSBytes = new List<sbyte>(_reserveSByte);
		queueOfFloats = new List<float>(_reserveFloat);
		queueOfStrings = new List<string>(_reserveString);
		queueOfUShorts = new List<ushort>(_reserveUShort);
		queueOfUInts = new List<uint>(_reserveUInt);
		queueOfShorts = new List<short>(_reserveShort);
		queueOfBytes = new List<byte>(_reserveByte);
		queueOfChars = new List<char>(_reserveChar);
		queueOfDecimals = new List<decimal>(_reserveDecimal);
		queueOfDoubles = new List<double>(_reserveDouble);
		queueOfULongs = new List<ulong>(_reserveULong);
	}

	public ReadWriteData(bool IsStringsNotLists, int _reserveStringLength = 2048)
	{
		SqueueOfBools = new StringBuilder(2048);
		SqueueOfInts = new StringBuilder(2048);
		SqueueOfLongs = new StringBuilder(2048);
		SqueueOfSBytes = new StringBuilder(2048);
		SqueueOfFloats = new StringBuilder(2048);
		SqueueOfStrings = new StringBuilder(2048);
		SqueueOfUShorts = new StringBuilder(2048);
		SqueueOfUInts = new StringBuilder(2048);
		SqueueOfShorts = new StringBuilder(2048);
		SqueueOfBytes = new StringBuilder(2048);
		SqueueOfChars = new StringBuilder(2048);
		SqueueOfDecimals = new StringBuilder(2048);
		SqueueOfDoubles = new StringBuilder(2048);
		SqueueOfULongs = new StringBuilder(2048);
	}
}
