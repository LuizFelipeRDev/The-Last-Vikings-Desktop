using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class TunnelData
{
	public static Rectangle GetBackground()
	{
		return new Rectangle(682, 0, 342, 256);
	}

	public static Rectangle GetCenterSpinningVortex()
	{
		return new Rectangle(595, 321, 58, 57);
	}

	public static Rectangle GetExpandingVortex()
	{
		return new Rectangle(425, 61, 85, 86);
	}

	public static Rectangle GetExpandingVortex2()
	{
		return new Rectangle(654, 292, 85, 86);
	}
}
