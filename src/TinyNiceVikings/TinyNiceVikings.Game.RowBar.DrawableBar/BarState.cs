namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal enum BarState
{
	WaitingForInput,
	Active,
	WaitingForBarToLerpDownToZero,
	WaitingForNewBar,
	WaitingForNewBarToBeMade,
	newBarSpawning
}
