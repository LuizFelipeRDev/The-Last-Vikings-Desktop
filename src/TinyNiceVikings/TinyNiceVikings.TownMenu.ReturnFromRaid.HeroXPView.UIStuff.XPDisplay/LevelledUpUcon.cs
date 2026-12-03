using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class LevelledUpUcon : GameObject
{
	private NewWeaponFoundIcon newweaponfoundcomponent_ForLevelUp;

	private LerpHandler_Float lerper;

	public LevelledUpUcon(float HeroXPosition)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 1f);
		newweaponfoundcomponent_ForLevelUp = new NewWeaponFoundIcon(ICONTYPE.HeroIsReadyToLevelUp);
		vLocation = new Vector2(HeroXPosition, 350f);
		scale = 6f;
	}

	public void UpdateLevelledUpUcon(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		newweaponfoundcomponent_ForLevelUp.UpdateNewWeaponFoundIcon(DeltaTime);
	}

	public void DrawLevelUpIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		newweaponfoundcomponent_ForLevelUp.SpecialDrawNewWeaponFoundIcon(pointspritebatch, Offset + vLocation, scale * lerper.Value);
	}
}
