using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Colours;

public class ColourArray
{
	public Color[,] colors2D;

	private int xaRRAYlENG;

	private int yaRRAY;

	public ColourArray(Texture2D texture)
	{
		Color[] array = new Color[texture.Width * texture.Height];
		texture.GetData(array);
		colors2D = new Color[texture.Width, texture.Height];
		for (int i = 0; i < texture.Width; i++)
		{
			for (int j = 0; j < texture.Height; j++)
			{
				colors2D[i, j] = array[i + j * texture.Width];
			}
		}
	}

	public ColourArray()
	{
	}

	public Color[,] GetDrawRect(Rectangle DrawRect)
	{
		Color[,] array = new Color[DrawRect.Width, DrawRect.Height];
		int num = 0;
		int num2 = 0;
		for (int i = DrawRect.X; i < DrawRect.X + DrawRect.Width; i++)
		{
			num2 = 0;
			for (int j = DrawRect.Y; j < DrawRect.Y + DrawRect.Height; j++)
			{
				array[num, num2] = colors2D[i, j];
				num2++;
			}
			num++;
		}
		return array;
	}

	public void CropToRectangle(Rectangle DrawRect)
	{
		colors2D = GetDrawRect(DrawRect);
	}

	public int GetFirstVerticalOpaquePixel(int XPos, int Ypos, out bool DidCollide, bool ScanDownwards = true, int MaxPixelScaneFromStartPoint = -1)
	{
		DidCollide = false;
		int num = colors2D.GetLength(1);
		if (MaxPixelScaneFromStartPoint > -1 && Ypos + num < num)
		{
			num = Ypos + num;
		}
		for (int i = Ypos; i < num; i++)
		{
			if (colors2D[XPos, i].A != 0)
			{
				DidCollide = true;
				return i;
			}
		}
		return -1;
	}
}
