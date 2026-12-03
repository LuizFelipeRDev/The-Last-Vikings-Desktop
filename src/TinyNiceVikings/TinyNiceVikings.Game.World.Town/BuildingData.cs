using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.Town;

internal class BuildingData
{
	public TownStructure townstructure;

	public float OffsetFromX;

	public BuildingData(TownStructure townstructuretype, float _PositionFromX)
	{
		OffsetFromX = _PositionFromX;
		townstructure = townstructuretype;
	}
}
