using SEngine;

namespace TinyNiceVikings.MessageDisplaySystem.MessageButtonHandlers;

internal class UpdateTheGame
{
	public void UpdateUpdateTheGame(messageDisplayCharacter messagedisplayguy, Player player)
	{
		if (messagedisplayguy.TextCounter >= 2)
		{
			AppStoreLinker.OpenAppStore(ExternalLinks.TheLastVikings);
		}
	}

	public void DrawUpdateTheGame()
	{
	}
}
