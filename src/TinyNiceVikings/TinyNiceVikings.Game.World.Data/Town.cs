namespace TinyNiceVikings.Game.World.Data;

internal class Town
{
	public string TownName;

	public int Location;

	public Town(string _Name, int _Location)
	{
		Location = _Location;
		TownName = _Name;
	}
}
