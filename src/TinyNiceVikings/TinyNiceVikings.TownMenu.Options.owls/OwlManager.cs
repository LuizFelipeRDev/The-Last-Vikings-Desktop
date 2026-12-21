using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.Options.owls;

internal class OwlManager
{
	private List<OwlButton> owlbuttons;

	internal IReadOnlyList<OwlButton> Buttons => owlbuttons;

	public OwlManager(Player player)
	{
		owlbuttons = new List<OwlButton>();
		for (int i = 0; i < 9; i++)
		{
			OwlButton item = new OwlButton(i, player);
			owlbuttons.Add(item);
		}
	}

	public void FlyBackIn(Player player)
	{
		for (int i = 0; i < owlbuttons.Count; i++)
		{
			owlbuttons[i].FlyBackIn(player);
		}
	}

	public void FlyOff()
	{
		for (int i = 0; i < owlbuttons.Count; i++)
		{
			owlbuttons[i].FlyOff();
		}
	}

	public OwlButtonType UpdateOwlManager(float DeltaTime, TouchInput touchinput, bool AllowButtonUpdates, Player player)
	{
		OwlButtonType result = OwlButtonType.None;
		for (int i = 0; i < owlbuttons.Count; i++)
		{
			OwlButtonType owlButtonType = owlbuttons[i].UpdateOwlButton(DeltaTime, touchinput, player);
			if (owlButtonType != OwlButtonType.None && AllowButtonUpdates)
			{
				if (FlagSettings.DisableLeaderboads && owlButtonType == OwlButtonType.Leaderboards)
				{
					owlButtonType = OwlButtonType.None;
				}
				if (FlagSettings.DisableCloudSave && owlButtonType == OwlButtonType.CloudSave)
				{
					owlButtonType = OwlButtonType.None;
				}
				if (owlButtonType == OwlButtonType.Facebook)
				{
					owlButtonType = OwlButtonType.None;
				}
				result = owlButtonType;
			}
		}
		return result;
	}

	public void DrawOwlManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < owlbuttons.Count; i++)
		{
			if ((!FlagSettings.DisableLeaderboads || owlbuttons[i].owlbuttontype != OwlButtonType.Leaderboards) && (!FlagSettings.DisableCloudSave || owlbuttons[i].owlbuttontype != OwlButtonType.CloudSave) && owlbuttons[i].owlbuttontype != OwlButtonType.Facebook)
			{
				owlbuttons[i].DrawOwlButton(pointspritebatch);
			}
		}
	}
}
