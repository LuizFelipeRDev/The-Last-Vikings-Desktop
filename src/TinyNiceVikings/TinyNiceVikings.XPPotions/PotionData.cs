using Microsoft.Xna.Framework;

namespace TinyNiceVikings.XPPotions;

internal class PotionData
{
	internal static Rectangle GetSeatRect(PotionType potiontype, int Gacha0_Rack1)
	{
		return potiontype switch
		{
			PotionType.Minor => (Gacha0_Rack1 != 0) ? new Rectangle(384, 31, 6, 10) : new Rectangle(335, 13, 13, 13), 
			PotionType.Major => (Gacha0_Rack1 != 0) ? new Rectangle(395, 22, 8, 11) : new Rectangle(335, 27, 13, 13), 
			PotionType.Superior => (Gacha0_Rack1 != 0) ? new Rectangle(383, 18, 11, 12) : new Rectangle(349, 18, 15, 15), 
			PotionType.Ambrosia => (Gacha0_Rack1 != 0) ? new Rectangle(404, 22, 11, 12) : new Rectangle(365, 18, 17, 17), 
			_ => new Rectangle(0, 0, 100, 1000), 
		};
	}
}
