using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Texture;

public class EmptyPixels
{
	public static int[] GetFirstOpaquePixelArray(Texture2D texture, Rectangle DrawRect, PixelDirection direction, int AlphaTollerance_Byte = 0)
	{
		int[] array = new int[DrawRect.Width];
		if (direction == PixelDirection.Left_TrackFromLeftTowardImageCenter || direction == PixelDirection.Right)
		{
			array = new int[DrawRect.Height];
		}
		Color[] array2 = new Color[texture.Width * texture.Height];
		texture.GetData(array2);
		for (int i = 0; i < array.Length; i++)
		{
			if (direction == PixelDirection.Down)
			{
				array[i] = GetPixel(texture, new Vector2Int(DrawRect.X + i, DrawRect.Y), DrawRect.Height, new Vector2Int(0, 1), array2, AlphaTollerance_Byte);
			}
			if (direction == PixelDirection.Up)
			{
				array[i] = GetPixel(texture, new Vector2Int(DrawRect.X + i, DrawRect.Y + DrawRect.Height - 1), DrawRect.Height, new Vector2Int(0, -1), array2, AlphaTollerance_Byte);
			}
			if (direction == PixelDirection.Left_TrackFromLeftTowardImageCenter)
			{
				array[i] = GetPixel(texture, new Vector2Int(DrawRect.X, DrawRect.Y + i), DrawRect.Width, new Vector2Int(1, 0), array2, AlphaTollerance_Byte);
			}
			if (direction == PixelDirection.Right)
			{
				array[i] = GetPixel(texture, new Vector2Int(DrawRect.X + (DrawRect.Width - 1), DrawRect.Y + i), DrawRect.Width, new Vector2Int(-1, 0), array2, AlphaTollerance_Byte);
			}
		}
		return array;
	}

	private static int GetPixel(Texture2D texture, Vector2Int StartingPoint, int Length, Vector2Int Direction, Color[] ColourArray, int Tollerance)
	{
		for (int i = 0; i < Length; i++)
		{
			if (ColourArray[StartingPoint.Y * texture.Width + StartingPoint.X].A > Tollerance)
			{
				return i;
			}
			StartingPoint += Direction;
		}
		return -1;
	}
}
