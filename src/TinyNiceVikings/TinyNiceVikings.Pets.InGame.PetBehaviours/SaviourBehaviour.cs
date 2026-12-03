using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Pets.InGame.PetComponents;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetBehaviours;

internal class SaviourBehaviour : PetBahaviourBase
{
	private LerpHandler_Float lerper;

	private SaviourTextBox textbox;

	public SaviourBehaviour(Weapon weapontouse, float _ReloadTime, float _RateOfFire, int _AmmoCapacity, Vector2 _OffsetForFiring, PetPowerPack petpower)
		: base(weapontouse, _ReloadTime, _RateOfFire, _AmmoCapacity, _OffsetForFiring, petpower)
	{
		lerper = new LerpHandler_Float();
		dualsin = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
		textbox = new SaviourTextBox();
		BringOnSaviour();
	}

	public void BringOnSaviour()
	{
		lerper.SetLerp(SetStartingSize: true, -400f, 0f, 2f);
	}

	public override void UpdatePetBahaviourBase(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, Vector2 ParentPetPosition)
	{
		dualsin.UpdateDualSinOscillator(DeltaTime);
		AdditionalOffsetForPet = dualsin.CurrentOffset;
		lerper.UpdateLerpHandler(DeltaTime);
		AdditionalOffsetForPet.X += lerper.Value;
		base.UpdatePetBahaviourBase(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager, ParentPetPosition);
		textbox.UpdateSaviourTextBox(DeltaTime);
	}

	public override void DrawPetBahaviourBase(SpriteBatch pointspritebatch, Vector2 PositionInWorldSpace)
	{
		textbox.DrawSaviourTextBox(pointspritebatch, PositionInWorldSpace);
	}
}
