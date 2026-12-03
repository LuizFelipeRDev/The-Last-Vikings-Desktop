using System;

namespace Spring.Comms.Core.GameEvents;

[Flags]
public enum EventPlatforms
{
	Android = 1,
	IOS = 2,
	PC = 4,
	SWITCH = 8,
	PS4 = 0x10,
	XBOX = 0x20
}
