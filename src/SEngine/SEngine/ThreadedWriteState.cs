namespace SEngine;

public enum ThreadedWriteState
{
	Writing,
	Reading,
	ReadSuccess,
	ReadError,
	WriteSuccess,
	WriteError,
	Cancel,
	Count
}
