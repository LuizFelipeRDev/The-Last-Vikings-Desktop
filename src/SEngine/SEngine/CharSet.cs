using System;

namespace SEngine;

[Flags]
public enum CharSet : byte
{
	English = 1,
	CJK = 2,
	Hiragana = 4,
	ExtendedLatin = 8,
	Russian = 0x10,
	ALL = 0xFF
}
