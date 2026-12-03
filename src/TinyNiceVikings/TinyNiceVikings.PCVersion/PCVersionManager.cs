using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.PCVersion;

internal class PCVersionManager
{
	private PC_Cursor pccursor;

	public PCVersionManager()
	{
		pccursor = new PC_Cursor();
	}

	public void UpdatePCVersionManager(Player player)
	{
		pccursor.UpdatePC_Cursor(player);
	}

	public void DrawPCVersionManager(SpriteBatch pointspritebatch, Player player)
	{
		pccursor.DrawPC_Cursor(pointspritebatch, player);
	}
}
