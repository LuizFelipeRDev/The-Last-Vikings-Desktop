using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Game.AttackButton;

internal class AttackButtonManager
{
	internal static int AddAmmoFromTakingDamage = 0;

	public AttackButton attackbutton;

	private NewAmmoCollection newammocollectionmanager;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public AttackButtonManager(Player player)
	{
		AddAmmoFromTakingDamage = 0;
		lerper = new LerpHandler_Float();
		attackbutton = new AttackButton(player);
		newammocollectionmanager = new NewAmmoCollection();
	}

	public void SetGameOver()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -512f, 3f);
	}

	public bool UpdateAttackButtonManager(float DeltaTime, TouchInput touchinput, TargetZone targetzonebarlandedon, RowBarManager rowbarmanager, InputMap inputmap, Vector2 ExtraOffset, Player player)
	{
		bool result = false;
		if (!GameTutorialChecker.DisablePlayerFireButton && ExtraOffset.X == 0f)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Offset = new Vector2(lerper.Value, 0f);
			if (targetzonebarlandedon == TargetZone.Arrows)
			{
				newammocollectionmanager.AddNewAmmo(targetzonebarlandedon, rowbarmanager);
			}
			int num = newammocollectionmanager.UpdateNewAmmoCollection(DeltaTime);
			bool forcePurpleBecauseOfAmmoBonusFromHeroSkillForDeathOfViking = false;
			if (AddAmmoFromTakingDamage > 0)
			{
				num += AddAmmoFromTakingDamage;
				AddAmmoFromTakingDamage = 0;
				forcePurpleBecauseOfAmmoBonusFromHeroSkillForDeathOfViking = true;
			}
			result = attackbutton.UpdateAttackButton(touchinput, DeltaTime, num, inputmap, forcePurpleBecauseOfAmmoBonusFromHeroSkillForDeathOfViking, player);
		}
		return result;
	}

	public void DrawAttackButtonManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		if (!GameTutorialChecker.DisablePlayerFireButton)
		{
			attackbutton.DrawAttackButton(pointspritebatch, Offset + ExtraOffset);
			newammocollectionmanager.DrawNewAmmoCollection(pointspritebatch, Offset + ExtraOffset);
		}
	}
}
