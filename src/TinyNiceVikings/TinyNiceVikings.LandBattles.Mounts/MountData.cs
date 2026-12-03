using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.Mounts;

internal class MountData
{
	public static Rectangle getThisMount(MountType mountbunny, out int NumberOfFrames, out Texture2D texture)
	{
		texture = AssetContainer.UISheetThree;
		NumberOfFrames = 1;
		NumberOfFrames = 6;
		return Game1.Rnd.Next(0, 4) switch
		{
			0 => new Rectangle(210, 599, 35, 30), 
			1 => new Rectangle(210, 658, 35, 30), 
			2 => new Rectangle(210, 630, 35, 27), 
			_ => new Rectangle(210, 689, 36, 21), 
		};
	}

	public static Vector2 GetVerticalOffset(int Frame, MountType mounttyoe)
	{
		Vector2 zero = Vector2.Zero;
		if (mounttyoe != MountType.Bunny)
		{
		}
		switch (Frame)
		{
		case 0:
			zero.Y = -17f;
			break;
		case 1:
			zero.Y = -17f;
			break;
		case 2:
			zero.Y = -18f;
			break;
		case 3:
			zero.Y = -20f;
			break;
		case 4:
			zero.Y = -18f;
			break;
		default:
			zero.Y = -19f;
			break;
		}
		zero.Y += 3f;
		return zero;
	}
}
