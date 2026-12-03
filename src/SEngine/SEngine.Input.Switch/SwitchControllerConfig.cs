using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input.Switch;

public class SwitchControllerConfig
{
	private static byte MaxNumberOfPlayers;

	private static byte MinNumberOfPlayers;

	private static bool KeepCurrentControllers;

	private static bool SingleMode;

	private static bool NoGapsInIndex;

	private static bool ColourIdentify;

	private static bool PermitDual;

	private static bool ExplainText;

	public static AppletResultType appletResult = AppletResultType.None;

	public static readonly int numberOfSupportedJoycons = 8;

	private static bool useOwnControllerApplet = false;

	public static void InitializeNativeController(byte _minPlayers, byte _maxPlayers, bool _keepCurrentControllers, bool _singleMode, bool _noGapsInIndex, bool _colourIdentify, bool _permitDual, bool _explainText)
	{
		MaxNumberOfPlayers = _maxPlayers;
		MinNumberOfPlayers = _minPlayers;
		KeepCurrentControllers = _keepCurrentControllers;
		SingleMode = _singleMode;
		NoGapsInIndex = _noGapsInIndex;
		ColourIdentify = _colourIdentify;
		PermitDual = _permitDual;
		ExplainText = _explainText;
	}

	public static bool ShouldThisControllerButtonBeColoured(ControllerButton controllerbutton)
	{
		if (controllerbutton == ControllerButton.LB || controllerbutton == ControllerButton.RB || controllerbutton == ControllerButton.RT || controllerbutton == ControllerButton.LT || controllerbutton == ControllerButton.NoButtonController)
		{
			return true;
		}
		return false;
	}

	public static int HowManyPiecesHasThisConfig(SwitchControllerStatus switchcontrollerstatus)
	{
		if (switchcontrollerstatus.thisconfig == SwitchConfig.Handheld)
		{
			return 3;
		}
		if (switchcontrollerstatus.thisconfig == SwitchConfig.JoyconPair)
		{
			return 2;
		}
		return 1;
	}

	public static void ActivateNativeControllerSelection()
	{
	}

	public static int GetSelectedNPadID()
	{
		return 0;
	}

	public static void DisposeControllerSelection()
	{
	}

	public static bool GetIsConnected(int ControllerIndex)
	{
		return false;
	}

	public static SwitchControllerStatus GetOneController(int ControllerIndex)
	{
		return new SwitchControllerStatus();
	}

	public static List<SwitchControllerStatus> GetAllControllers()
	{
		return new List<SwitchControllerStatus>();
	}

	internal static SwitchControllerStatus AssignControllerStatus(int ControllerNum)
	{
		SwitchControllerStatus switchControllerStatus = new SwitchControllerStatus();
		switchControllerStatus.ControllerIndex = ControllerNum;
		switchControllerStatus.thisconfig = SwitchConfig.ProController;
		switchControllerStatus.IsConnected = GamePad.GetState((PlayerIndex)ControllerNum).IsConnected;
		return switchControllerStatus;
	}

	public static List<int> IsThisButtonHeld()
	{
		List<int> list = new List<int>();
		List<SwitchControllerStatus> allControllers = GetAllControllers();
		foreach (SwitchControllerStatus item in allControllers)
		{
			if (item.isAnyButtonPressed)
			{
				list.Add(item.ControllerIndex);
			}
		}
		return list;
	}

	public static void InitializeSwitchConsole(SwitchConfig supportedSwitchStyles, SwitchOrient supportedSwitchOrient, HandheldActivationType handheldActivateType)
	{
	}

	public static void InitializeCustomSwitch(bool useOwnApplet)
	{
		useOwnControllerApplet = useOwnApplet;
	}

	public static void ClearAppletResult()
	{
		appletResult = AppletResultType.None;
	}

	public static SwitchMode GetSwitchMode()
	{
		return SwitchMode.None;
	}

	public static void UpdateSwitchController()
	{
		_ = useOwnControllerApplet;
	}

	public static void MergeSingleJoyConsIntoOne()
	{
	}

	public static void UpdateForHandheldSwap()
	{
	}

	public static void SetDoNotOverwriteHandheld(bool DoNotOverwrite = true)
	{
	}

	public static bool IsShowingNativeControllerSelection()
	{
		return false;
	}

	public static void SwapSwitchControllers(int firstControllerIndex, int secondControllerIndex)
	{
	}

	public static void SeperateDualControllers()
	{
	}

	public static void ChangeSwitchConfigs()
	{
	}
}
