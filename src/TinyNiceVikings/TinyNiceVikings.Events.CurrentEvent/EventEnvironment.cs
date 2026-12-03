using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Weather;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class EventEnvironment
{
	public Vector3 TintElements;

	public Vector3 TintSky;

	public Vector3 TintWeather;

	public Vector3 TintOcean;

	public DistantMountainType Event_DistantMountainType;

	public TreeLineType Event_TreeLinetype;

	public ClosestIslandType Event_ClosestIslandType;

	public VillageLineType Event_VillageLineType;

	public GameSkyType Event_Skytype;

	public GameCloudType Event_Cloudtype;

	public OceanType Event_OceanType;

	public WEATHERTYPE Event_WeatherType;

	public void SetUp(Vector3 _TintElements, Vector3 _TintSky, Vector3 _TintWeather, Vector3 _TintOcean, DistantMountainType _Event_DistantMountainType, TreeLineType _Event_TreeLinetype, ClosestIslandType _Event_ClosestIslandType, VillageLineType _Event_VillageLineType, GameSkyType _Event_Skytype, GameCloudType _Event_Cloudtype, OceanType _Event_OceanType, WEATHERTYPE _Event_WeatherType)
	{
		TintElements = _TintElements;
		TintSky = _TintSky;
		TintWeather = _TintWeather;
		TintOcean = _TintOcean;
		Event_DistantMountainType = _Event_DistantMountainType;
		Event_TreeLinetype = _Event_TreeLinetype;
		Event_ClosestIslandType = _Event_ClosestIslandType;
		Event_VillageLineType = _Event_VillageLineType;
		Event_Skytype = _Event_Skytype;
		Event_Cloudtype = _Event_Cloudtype;
		Event_OceanType = _Event_OceanType;
		Event_WeatherType = _Event_WeatherType;
	}

	public BackgroundTypePair[] GetBackgroundRouteData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_DistantMountainType, 0f)
		};
	}

	public BackgroundTypePair[] GetTreelineData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_TreeLinetype, 0f)
		};
	}

	public BackgroundTypePair[] GetClosestIslandTypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_ClosestIslandType, 0f)
		};
	}

	public BackgroundTypePair[] GetVillageLineTypeTypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_VillageLineType, 0f)
		};
	}

	public BackgroundTypePair[] GetEvent_SkytypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_Skytype, 0f)
		};
	}

	public BackgroundTypePair[] GetEvent_CloudtypetypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_Cloudtype, 0f)
		};
	}

	public BackgroundTypePair[] GetEvent_OceanTypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_OceanType, 0f)
		};
	}

	public BackgroundTypePair[] GetEvent_WeatherTypeData()
	{
		return new BackgroundTypePair[1]
		{
			new BackgroundTypePair((int)Event_WeatherType, 0f)
		};
	}
}
