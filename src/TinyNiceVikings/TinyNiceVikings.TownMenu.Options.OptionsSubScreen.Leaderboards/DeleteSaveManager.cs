using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Leaderboards;

internal class DeleteSaveManager
{
	private bool Exiting;

	public DeleteSaveManager(Player player)
	{
		Exiting = false;
	}

	public bool UpdateDeleteSaveManager(TouchInput touchinput, float DeltaTime, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		if (!Exiting && touchinput.ReleaseTapArray[0].X >= 0f)
		{
			StartedExit = true;
			touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			result = true;
			Exiting = true;
		}
		return result;
	}

	public void DrawDeleteSaveManager(SpriteBatch pointspritebatch)
	{
	}
}
