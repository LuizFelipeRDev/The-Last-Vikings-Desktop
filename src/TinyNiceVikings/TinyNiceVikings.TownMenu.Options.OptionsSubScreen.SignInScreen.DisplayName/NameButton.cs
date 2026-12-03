using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.PreBattleDisplay.Status;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;

internal class NameButton
{
	public StatusEntryBar entry;

	public NameButton(string Name, int Index)
	{
		entry = new StatusEntryBar(Index, Name, Index == 0, 100f, -1f, 60f);
	}

	public bool Updatentry(float DeltaTime, Player player)
	{
		entry.UpdateStatusEntryBar(DeltaTime);
		bool flag = entry.CheckCollisionOnThisBar(player);
		if (flag)
		{
			bool flag2 = true;
		}
		return flag;
	}

	public void Select(bool IsSelect)
	{
		entry.Select(IsSelect);
	}

	public void Drawentry(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		entry.DrawStatusEntryBar(pointspritebatch, Offset);
	}
}
