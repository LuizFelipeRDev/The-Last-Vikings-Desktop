using Microsoft.Xna.Framework;

namespace SEngine.Colours;

public class ComplimentaryColour
{
	public static Vector3 GetComplimetaryColour(Vector3 BaseColour)
	{
		Color source = new Color(BaseColour.X, BaseColour.Y, BaseColour.Z);
		source = HSV_RGB.GetComplimentaryColour(source, preserveOpacity: false);
		return new Vector3((float)(int)source.R / 255f, (float)(int)source.G / 255f, (float)(int)source.B / 255f);
	}
}
