using Microsoft.Xna.Framework;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetBehaviours;

internal class PetBehaviourGetter
{
	internal static PetBahaviourBase GetbehaviourThePetType(PETTYPE pettype, Weapon weapontouse, int PetLevel, Player player)
	{
		PetPowerPack petPower = PetData.GetPetPower(pettype, PetLevel, player);
		if (pettype == PETTYPE.Saviour)
		{
			return new SaviourBehaviour(weapontouse, petPower.ReleoadTime, petPower.RateOfFire, petPower.AmmoCapcity, new Vector2(20f, 2f), petPower);
		}
		return new GenericFlyingEnemyBehaviour(weapontouse, petPower.ReleoadTime, petPower.RateOfFire, petPower.AmmoCapcity, new Vector2(20f, 2f), petPower);
	}
}
