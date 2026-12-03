using SEngine;

namespace TinyNiceVikings;

internal class flagpair
{
	public bool HasBeenSetForSeaBattle;

	public bool HasBeenSetForLandBattle;

	public flagpair()
	{
		HasBeenSetForLandBattle = false;
		HasBeenSetForSeaBattle = false;
	}

	public void Loadflagpair(Reader reader)
	{
		reader.ReadBool("a", ref HasBeenSetForLandBattle);
		reader.ReadBool("a", ref HasBeenSetForSeaBattle);
	}

	public void SaveFlagPair(Writer writer)
	{
		writer.WriteBool("a", HasBeenSetForLandBattle);
		writer.WriteBool("a", HasBeenSetForSeaBattle);
	}
}
