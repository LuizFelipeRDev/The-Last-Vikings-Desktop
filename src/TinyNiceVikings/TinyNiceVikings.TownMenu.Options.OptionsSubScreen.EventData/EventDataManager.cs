using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.EventData;

internal class EventDataManager
{
	private bool Exiting;

	private EventDataButtonManager buttonmanager;

	private SubScreenTitle subscreentitle;

	private ConfirmationManager confirmationmanager;

	private bool ShowingConfirm;

	public EventDataManager()
	{
		buttonmanager = new EventDataButtonManager();
		subscreentitle = new SubScreenTitle(SignInSCreenState.ManageData);
		confirmationmanager = new ConfirmationManager();
	}

	public bool UpdateEventDataManager(Vector2 Offset, float DeltaTime, Player player)
	{
		bool result = false;
		bool flag = false;
		if (ShowingConfirm)
		{
			flag = confirmationmanager.UpdateConfirmationManager(DeltaTime, player, Offset);
		}
		else
		{
			flag = buttonmanager.UpdateEventDataButtonManager(Offset, DeltaTime, player, out var PressedDelete);
			if (PressedDelete)
			{
				ShowingConfirm = true;
			}
		}
		if (player.inputmap.BackTapped)
		{
			flag = true;
			player.inputmap.ConsumBackButton();
		}
		if (!Exiting && flag)
		{
			Exiting = true;
			result = true;
			buttonmanager.Exit();
		}
		return result;
	}

	public void DrawEventDataManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buttonmanager.DrawEventDataButtonManager(pointspritebatch, Offset + confirmationmanager.CompletionOffset);
		subscreentitle.DrawSubScreenTitle(Offset + confirmationmanager.CompletionOffset, pointspritebatch);
		confirmationmanager.DrawConfirmationManager(pointspritebatch, Offset);
	}
}
