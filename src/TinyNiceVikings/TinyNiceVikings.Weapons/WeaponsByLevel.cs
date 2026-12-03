using System.Collections.Generic;

namespace TinyNiceVikings.Weapons;

internal class WeaponsByLevel
{
	public List<int> weaponsInThisLevel;

	public WeaponsByLevel()
	{
		weaponsInThisLevel = new List<int>();
	}
}
