using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.Pets;

internal class InGamePetManager
{
	private List<Pet> pets;

	internal static bool SaviourIsActive;

	public InGamePetManager(Player player)
	{
		pets = new List<Pet>();
		SaviourIsActive = false;
		for (int i = 0; i < player.petinventory.EquipedPets.Count; i++)
		{
			Pet item = new Pet((PETTYPE)player.petinventory.EquipedPets[i], i + 1, player.petinventory.petstatuses[player.petinventory.EquipedPets[i]].GetEXPLevel(), player);
			pets.Add(item);
		}
	}

	public void ActivateSaviorPet(Player player)
	{
		if (!SaviourIsActive)
		{
			player.petinventory.AtivatePhoenix();
			SaviourIsActive = true;
			Pet item = new Pet(PETTYPE.Saviour, 0, 0, player);
			pets.Add(item);
		}
	}

	public void UpdateInGamePetManager(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager)
	{
		for (int i = 0; i < pets.Count; i++)
		{
			pets[i].UpdatePet(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager);
		}
	}

	public void DrawPetManager(SpriteBatch pointspritebatch, Vector2 BoatLocation)
	{
		for (int i = 0; i < pets.Count; i++)
		{
			pets[i].DrawPet(pointspritebatch, BoatLocation);
		}
	}
}
