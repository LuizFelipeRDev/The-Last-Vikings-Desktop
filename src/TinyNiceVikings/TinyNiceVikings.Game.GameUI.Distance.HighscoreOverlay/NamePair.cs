namespace TinyNiceVikings.Game.GameUI.Distance.HighscoreOverlay;

internal class NamePair
{
	public string Name;

	public bool IsPlayer;

	public NamePair(string NameOfBeatenPlayer, bool _IsPlayer)
	{
		Name = NameOfBeatenPlayer;
		IsPlayer = _IsPlayer;
	}
}
