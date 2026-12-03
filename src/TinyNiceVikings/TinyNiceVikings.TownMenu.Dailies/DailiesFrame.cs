using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Dailies;

internal class DailiesFrame
{
	private GenericFrame_Revised frame;

	public DailiesFrame()
	{
		frame = new GenericFrame_Revised(600f, 900f, new Vector2(512f, 80f), 0f, 0f);
		frame.SetHeading("DAILY REWARDS");
	}

	public void UpdateDailiesFrame(float DeltaTime)
	{
	}

	public void DrawDailiesFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		frame.DrawGenericFrame_Revised(pointspritebatch, Offset);
	}
}
