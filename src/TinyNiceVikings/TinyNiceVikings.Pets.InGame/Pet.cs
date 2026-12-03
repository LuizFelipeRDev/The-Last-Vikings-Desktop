using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Pets.InGame.PetBehaviours;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame;

internal class Pet : AnimatedGameObject
{
	private PetBahaviourBase behaviour;

	private Texture2D texture;

	public Pet(PETTYPE pettype, int Index, int EXPLevel, Player player)
	{
		Weapon weapon = Weapon.BattleAxe;
		int Farmes = 0;
		float FrameRate = 0f;
		DrawRect = PetData.GetPetAnimation(pettype, ref Farmes, ref FrameRate, ref texture, ref weapon);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		behaviour = PetBehaviourGetter.GetbehaviourThePetType(pettype, weapon, EXPLevel, player);
		SetUpAnimation(DrawRect, Farmes, StartOnRandomFrame: true, FrameRate, FrameRate, Game1.Rnd);
		if (Farmes > 0)
		{
			IsAnimating = true;
		}
		else
		{
			IsAnimating = false;
		}
		vLocation = new Vector2(-250f, -200f);
		switch (Index)
		{
		case 0:
			vLocation = new Vector2(vLocation.X + 20f, vLocation.Y - 10f);
			break;
		case 1:
			vLocation = new Vector2(vLocation.X - 15f, vLocation.Y + 15f);
			break;
		case 2:
			vLocation = new Vector2(vLocation.X + 35f, vLocation.Y - 25f);
			break;
		case 3:
			vLocation = new Vector2(vLocation.X + 29f, vLocation.Y + 33f);
			break;
		case 4:
			vLocation = new Vector2(vLocation.X - 10f, vLocation.Y - 65f);
			break;
		case 5:
			vLocation = new Vector2(vLocation.X - 50f, vLocation.Y - 10f);
			break;
		case 6:
			vLocation = new Vector2(vLocation.X - 25f, vLocation.Y - 24f);
			break;
		}
	}

	public void UpdatePet(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager)
	{
		behaviour.UpdatePetBahaviourBase(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager, vLocation);
		UpdateAnimation(DeltaTime);
	}

	public void DrawPet(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		behaviour.DrawPetBahaviourBase(pointspritebatch, vLocation + behaviour.AdditionalOffsetForPet + BoatPosition);
		WorldOffsetDraw(pointspritebatch, texture, vLocation + behaviour.AdditionalOffsetForPet + BoatPosition, scale, Rotation);
	}
}
