using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Namegenerator;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;

internal class NewNameTable
{
	private List<NameButton> namebuttons;

	public string SelectedString;

	private bool Switching;

	private float SwitchTimer;

	private bool Male;

	private bool Female;

	public NewNameTable(bool _Male, bool _Female, Player player)
	{
		Male = _Male;
		Female = _Female;
		MakeTable(player);
	}

	private void MakeTable(Player player)
	{
		SelectedString = "";
		namebuttons = new List<NameButton>();
		NameButton item = new NameButton(Localization.GetText(1684), 0);
		namebuttons.Add(item);
		bool flag = false;
		bool HasName;
		string sPecificDisplayName = player.socialData.getSPecificDisplayName(SocialType.Facebook, out HasName);
		if (HasName && sPecificDisplayName != player.socialData.GetMainDisplayName())
		{
			flag = true;
			NameButton item2 = new NameButton(sPecificDisplayName, 1);
			namebuttons.Add(item2);
		}
		int num = 0;
		if (flag)
		{
			num = 1;
		}
		for (int i = num; i < 7; i++)
		{
			NameButton item3 = new NameButton(NameGeneratorData.GetName(Male, Female), i + 1);
			namebuttons.Add(item3);
		}
	}

	public void Switch()
	{
		SwitchTimer = 0.3f;
		Switching = true;
		for (int i = 0; i < namebuttons.Count; i++)
		{
			namebuttons[i].entry.Exit();
		}
	}

	public bool UpdateNewNameTable(float DeltaTime, Player player)
	{
		bool flag = false;
		for (int i = 0; i < namebuttons.Count; i++)
		{
			if (flag)
			{
				continue;
			}
			flag = namebuttons[i].Updatentry(DeltaTime, player);
			if (Switching)
			{
				continue;
			}
			if (flag && i != 0)
			{
				for (int j = 0; j < namebuttons.Count; j++)
				{
					namebuttons[j].Select(IsSelect: false);
				}
				namebuttons[i].Select(IsSelect: true);
				SelectedString = namebuttons[i].entry.Text;
			}
			if (flag && i == 0)
			{
				flag = false;
			}
		}
		if (Switching)
		{
			SwitchTimer -= DeltaTime;
			if (SwitchTimer < 0f)
			{
				Switching = false;
				MakeTable(player);
			}
		}
		return flag;
	}

	public void DrawNewNameTable(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < namebuttons.Count; i++)
		{
			namebuttons[i].Drawentry(pointspritebatch, Offset);
		}
	}
}
