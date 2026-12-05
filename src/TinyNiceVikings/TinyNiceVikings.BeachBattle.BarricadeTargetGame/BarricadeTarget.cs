using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

namespace TinyNiceVikings.BeachBattle.BarricadeTargetGame;

internal class BarricadeTarget
{
	private BarricadeTargetExplosion targetexplosion;

	public bool IsActive;

	public bool WillActivate;

	public bool Disabled;

	public bool HasBeenTapped;

	private bool IsFirstTarget;

	private TargetGameTargetController targetcontroller;

	private TargetRenderableObject render_object;

	private CritcalDisplayEntry criticaldisplay;

	public BarricadeTarget()
	{
		targetexplosion = new BarricadeTargetExplosion();
		render_object = new TargetRenderableObject();
		criticaldisplay = new CritcalDisplayEntry();
	}

	public void SetFlags(bool WillBeUsed)
	{
		if (WillBeUsed)
		{
			IsActive = false;
			WillActivate = true;
			Disabled = false;
			HasBeenTapped = false;
			IsFirstTarget = false;
		}
		else
		{
			IsActive = false;
			WillActivate = false;
			Disabled = true;
			HasBeenTapped = false;
			IsFirstTarget = false;
		}
		render_object.Reset();
		criticaldisplay.bActive = false;
	}

	public void ActivateTarget(bool _IsFirstTarget, Vector2 Location)
	{
		IsFirstTarget = _IsFirstTarget;
		targetcontroller = new TargetGameTargetController();
		render_object.Spawn(Location);
		IsActive = true;
	}

	public void DeactivateOnBarricadeDestruction()
	{
		render_object.Deactivate();
		HasBeenTapped = true;
	}

	public bool UpdateBarricadeTarget(float DeltaTime, Player player, float DefaultPlayerDamage, bool allowInputHit, out bool Miss, out int DamageDoneForNewMode, out bool inputConsumed)
	{
		DamageDoneForNewMode = 0;
		bool result = false;
		Miss = false;
		inputConsumed = false;
		if (!Disabled && IsActive)
		{
			targetcontroller.UpdateTargetGameTargetController(DeltaTime, IsActive, IsFirstTarget, out Miss, HasBeenTapped);
			bool flag = render_object.UpdateTargetRenderableObject(DeltaTime, IsActive, HasBeenTapped, player, allowInputHit, out inputConsumed);
			if (flag | Miss)
			{
				if (flag)
				{
					player.annalyicsSaveFlags.TappedTarget();
				}
				if (HasBeenTapped)
				{
					flag = false;
					Miss = false;
				}
				else
				{
					HasBeenTapped = true;
					DamageDoneForNewMode = render_object.PlayerHitTarget(criticaldisplay, DefaultPlayerDamage, targetcontroller.HitTarget(IsFirstTarget), Miss);
					result = true;
				}
			}
			criticaldisplay.UpdateCritcalDisplayEntry(DeltaTime);
		}
		return result;
	}

	public void DrawBarricadeTarget(SpriteBatch pointspritebatch)
	{
		if (!Disabled && IsActive)
		{
			render_object.DrawTargetRenderableObject(pointspritebatch);
		}
	}

	public void PostDrawBarricadeTarget(SpriteBatch pointspritebatch)
	{
		if (!Disabled && IsActive)
		{
			criticaldisplay.DrawCritcalDisplayEntry(pointspritebatch);
		}
	}
}
