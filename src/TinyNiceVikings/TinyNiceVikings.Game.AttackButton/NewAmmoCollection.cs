using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.Game.AttackButton;

internal class NewAmmoCollection
{
	private NewAmmoIcon AmmoIcon;

	private LerpHandler_Vector2 lerper;

	private bool IsActive;

	private bool HasReturnedAmmo;

	public NewAmmoCollection()
	{
		AmmoIcon = new NewAmmoIcon();
		lerper = new LerpHandler_Vector2();
		IsActive = false;
	}

	public void AddNewAmmo(TargetZone targetzonebarlandedon, RowBarManager rowbarmanager)
	{
		AmmoIcon.SetUpNewAmmoIcon(rowbarmanager.barbackground.PositionOfArrowCollectable);
		lerper.SetLerp(SetStartingSize: true, Vector2.Zero, AttackButton.FireButtonPosition - AmmoIcon.vLocation, 3f);
		HasReturnedAmmo = false;
		IsActive = true;
	}

	public int UpdateNewAmmoCollection(float DeltaTime)
	{
		int result = 0;
		if (IsActive)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			AmmoIcon.UpdateNewAmmoIcon(DeltaTime);
			if (AmmoIcon.fAlpha < 1f && !HasReturnedAmmo)
			{
				HasReturnedAmmo = true;
				result = 5;
			}
			if (AmmoIcon.fAlpha == 0f)
			{
				IsActive = false;
			}
		}
		return result;
	}

	public void DrawNewAmmoCollection(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		if (IsActive)
		{
			AmmoIcon.DrawNewAmmoIcon(pointspritebatch, lerper.Value + ExtraOffset);
		}
	}
}
