using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleTextureData
{
	public static Texture2D GatherCosmeticTexture2D(ENEMY_VEHICLE_TYPE _ParentVehicleType, int index)
	{
		Texture2D result = null;
		switch (_ParentVehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
			result = WhaleCosmeticTexture(index);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT:
			result = SerpentCosmeticTexture(index);
			break;
		}
		return result;
	}

	private static Texture2D WhaleCosmeticTexture(int TextureID)
	{
		Texture2D result = null;
		switch (TextureID)
		{
		case 0:
			result = AssetContainer.WhaleFrames;
			break;
		case 1:
			result = AssetContainer.WhaleFrames2;
			break;
		case 2:
			result = AssetContainer.WhaleFrames;
			break;
		}
		return result;
	}

	private static Texture2D SerpentCosmeticTexture(int TextureID)
	{
		Texture2D result = null;
		switch (TextureID)
		{
		case 0:
			result = AssetContainer.SerpentFrames;
			break;
		case 1:
			result = AssetContainer.SerpentFrames;
			break;
		}
		return result;
	}
}
