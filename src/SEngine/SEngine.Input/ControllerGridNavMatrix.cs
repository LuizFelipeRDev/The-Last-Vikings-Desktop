using System;
using SEngine.Buttons;

namespace SEngine.Input;

public class ControllerGridNavMatrix
{
	private ButtonRepeater repeater;

	public int SelectedIndex;

	public int TotalPerRow;

	private int Total;

	public int TotalRows;

	private bool ExitUp;

	private bool ExitDown;

	private bool ExitLeft;

	private bool ExitRight;

	public ControllerGridNavMatrix(int _TotalPerRow, int _Total, int ForceSelectThis = -1)
	{
		TotalPerRow = _TotalPerRow;
		Total = _Total;
		SelectedIndex = ForceSelectThis;
		repeater = new ButtonRepeater();
		TotalRows = (int)Math.Ceiling((float)Total / (float)TotalPerRow);
	}

	public void SetExitRow(DirectionPressed ExitByPressingTHisDirection)
	{
		switch (ExitByPressingTHisDirection)
		{
		case DirectionPressed.Up:
			ExitUp = true;
			break;
		case DirectionPressed.Down:
			ExitDown = true;
			break;
		case DirectionPressed.Left:
			ExitLeft = true;
			break;
		case DirectionPressed.Right:
			ExitRight = true;
			break;
		}
	}

	public void ForceNonInstant(bool IsFirstInterval)
	{
		repeater.ForceNonInstant(IsFirstInterval);
	}

	public bool UpdateGridNavigatorMatrix(bool UpHeld, bool DownHeld, bool LeftHeld, bool RightHeld, float DeltaTime, out DirectionPressed ExitedGrid, bool AllowDiagonals = false)
	{
		ExitedGrid = DirectionPressed.None;
		bool result = false;
		if (repeater.UpdateMenuRepeats(DeltaTime, out var Direction, DownHeld, UpHeld, LeftHeld, RightHeld, AllowDiagonals))
		{
			switch (Direction)
			{
			case DirectionPressed.Left:
				if (SelectedIndex > 0)
				{
					result = true;
					SelectedIndex--;
				}
				else if (ExitLeft)
				{
					ExitedGrid = DirectionPressed.Left;
				}
				break;
			case DirectionPressed.Right:
				if (SelectedIndex < Total - 1)
				{
					result = true;
					SelectedIndex++;
				}
				else if (ExitRight)
				{
					ExitedGrid = DirectionPressed.Right;
				}
				break;
			case DirectionPressed.Up:
				if (SelectedIndex >= TotalPerRow)
				{
					result = true;
					SelectedIndex -= TotalPerRow;
				}
				else if (ExitUp)
				{
					ExitedGrid = DirectionPressed.Up;
				}
				break;
			case DirectionPressed.Down:
				if (SelectedIndex < Total - TotalPerRow)
				{
					result = true;
					SelectedIndex += TotalPerRow;
				}
				else if (ExitDown)
				{
					ExitedGrid = DirectionPressed.Down;
				}
				break;
			}
		}
		return result;
	}
}
