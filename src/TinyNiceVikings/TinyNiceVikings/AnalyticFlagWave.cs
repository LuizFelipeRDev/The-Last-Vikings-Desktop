using SEngine;

namespace TinyNiceVikings;

internal class AnalyticFlagWave
{
	public flagpair[] flags;

	public AnalyticFlagWave()
	{
		flags = new flagpair[25];
		for (int i = 0; i < flags.Length; i++)
		{
			flags[i] = new flagpair();
		}
	}

	public void LoadAnalyticFlagWave(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("a", ref _out);
		for (int i = 0; i < _out; i++)
		{
			flags[i].Loadflagpair(reader);
		}
	}

	public void SaveAnalyticFlagWave(Writer writer)
	{
		writer.WriteInt("a", flags.Length);
		for (int i = 0; i < flags.Length; i++)
		{
			flags[i].SaveFlagPair(writer);
		}
	}
}
