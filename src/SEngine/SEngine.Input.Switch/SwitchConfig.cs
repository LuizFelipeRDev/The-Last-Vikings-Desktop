using System;

namespace SEngine.Input.Switch;

[Flags]
public enum SwitchConfig
{
	ProController = 1,
	Handheld = 2,
	JoyconPair = 4,
	JoyconLeft = 8,
	JoyconRight = 0x10
}
