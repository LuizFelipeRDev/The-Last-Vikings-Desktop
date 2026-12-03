using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem.PopUpMessage;

internal class PopUpMessageHandler
{
	private TryToAssignWeaponResult typeofpopup;

	private PopUpHandler placeholderclass;

	private string TempString;

	public PopUpMessageHandler(TryToAssignWeaponResult trytoassignweaponresult, Player player, Weapon weapon = Weapon.None)
	{
		typeofpopup = trytoassignweaponresult;
		placeholderclass = new PopUpHandler(typeofpopup, weapon, player);
	}

	public bool UpdatePopUpMessageHandler(TouchInput touchinput, float DeltaTime, out bool PlacemantWasMade_NotCancelled)
	{
		PlacemantWasMade_NotCancelled = false;
		bool result = placeholderclass.UpdatePopUpHandler(DeltaTime, touchinput);
		touchinput.EmptyTouchInput();
		return result;
	}

	public void DrawPopUpMessageHandler(SpriteBatch pointspritebatch)
	{
		placeholderclass.DrawPopUpHandler(pointspritebatch);
	}
}
