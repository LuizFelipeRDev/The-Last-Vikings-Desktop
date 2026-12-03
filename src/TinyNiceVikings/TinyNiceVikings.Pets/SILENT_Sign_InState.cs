namespace TinyNiceVikings.Pets;

internal enum SILENT_Sign_InState
{
	None,
	WaitingForGPGS_GC,
	GPGS_GC_Cancelled,
	GPGSSuccess_PixonaAlreadyExists,
	SigningInToPixona,
	PixonaSuccess,
	PixonaFail,
	UnknownTimeOut
}
