using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LevelUpView.Effects;

internal class LightningPieceData
{
	internal static Rectangle getLightningPiece(bool LeftToRight, ref Vector2 DrawOrigin, ref Vector2 NextHandleOffset)
	{
		Rectangle result = new Rectangle(0, 0, 100, 100);
		if (LeftToRight)
		{
			switch (Game1.Rnd.Next(0, 4))
			{
			case 0:
				result = new Rectangle(262, 700, 75, 23);
				DrawOrigin = new Vector2(72.5f, 22.5f);
				NextHandleOffset = new Vector2(-69f, -19f);
				break;
			case 1:
				result = new Rectangle(338, 717, 41, 14);
				DrawOrigin = new Vector2(34.5f, 13.5f);
				NextHandleOffset = new Vector2(-29f, -7f);
				break;
			case 2:
				result = new Rectangle(360, 732, 25, 16);
				DrawOrigin = new Vector2(21.5f, 15.5f);
				NextHandleOffset = new Vector2(-16f, -11f);
				break;
			case 3:
				result = new Rectangle(318, 724, 17, 23);
				DrawOrigin = new Vector2(10.5f, 22.5f);
				NextHandleOffset = new Vector2(-6f, -18f);
				break;
			}
		}
		else
		{
			switch (Game1.Rnd.Next(0, 4))
			{
			case 0:
				result = new Rectangle(338, 700, 47, 16);
				DrawOrigin = new Vector2(4.5f, 15.5f);
				NextHandleOffset = new Vector2(37f, -10f);
				break;
			case 1:
				result = new Rectangle(386, 700, 48, 45);
				DrawOrigin = new Vector2(5.5f, 44.5f);
				NextHandleOffset = new Vector2(35f, -39f);
				break;
			case 2:
				result = new Rectangle(336, 732, 23, 11);
				DrawOrigin = new Vector2(5.5f, 10.5f);
				NextHandleOffset = new Vector2(12f, -6f);
				break;
			case 3:
				result = new Rectangle(300, 724, 17, 23);
				DrawOrigin = new Vector2(6.5f, 22.5f);
				NextHandleOffset = new Vector2(6f, -18f);
				break;
			}
		}
		return result;
	}
}
