using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.Save_Or_Load;

internal class SaveOfLoadScreenManager
{
	private SaveOrLoadButton savebuttons;

	public bool ExitNow;

	public SaveOfLoadScreenManager(ValkyrieWithTextBox valkyriewithtextbox)
	{
		savebuttons = new SaveOrLoadButton();
		valkyriewithtextbox.SetTargetAndText(Localization.GetText(1745), SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(100f, 200f));
	}

	public bool UpdateSaveOfLoadScreenManager(Player player, float DeltaTime)
	{
		bool TouchedSave;
		bool TouchedLoad;
		return savebuttons.UpdateSaveOrLoadButton(out TouchedSave, out TouchedLoad, player, DeltaTime, ref ExitNow);
	}

	public void DrawSaveOfLoadScreenManager(SpriteBatch pointspritebatch)
	{
		savebuttons.DrawSaveOrLoadButton(pointspritebatch);
	}
}
