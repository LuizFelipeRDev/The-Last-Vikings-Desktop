using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison;

internal class PlayerInfoPanel
{
	private DaysCheckedIn dayscheckedin;

	private PlayerInfoLoot lootinfo;

	private ItemBackground itembg;

	private TotalHeroes totalheroes;

	private UseButton usebutton;

	private bool IsLeft;

	public PlayerInfoPanel(Player player, bool _IsLeft)
	{
		IsLeft = _IsLeft;
		itembg = new ItemBackground(IsLeft);
		dayscheckedin = new DaysCheckedIn(player, IsLeft);
		lootinfo = new PlayerInfoLoot(player);
		usebutton = new UseButton(IsLeft);
		totalheroes = new TotalHeroes(player);
	}

	public bool UpdatePlayerInfoPanel(float DeltaTime, Vector2 Offset, Player player)
	{
		lootinfo.UpdatePlayerInfoLoot(DeltaTime);
		bool result = usebutton.UpdateUseButton(player, Offset);
		if (player.inputmap.BackTapped && IsLeft)
		{
			player.inputmap.ConsumBackButton();
			result = true;
		}
		return result;
	}

	public void DrawPlayerInfoPanel(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		itembg.DrawItemBackground(Offset, pointspritebatch);
		dayscheckedin.DrawDaysCheckedIn(ref Offset, pointspritebatch);
		lootinfo.DrawPlayerInfoLoot(pointspritebatch, ref Offset);
		totalheroes.DrawTotalHeroes(ref Offset, pointspritebatch);
		usebutton.DrawUseButton(pointspritebatch, Offset);
	}
}
