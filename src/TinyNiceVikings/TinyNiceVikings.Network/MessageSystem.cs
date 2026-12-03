using System;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network;

internal class MessageSystem
{
	public delegate void DEL_SeverRespondedToRequest(MessageResponse messageresponse);

	private DateTime TimeOfLastCheck;

	private bool HasCheckedForMessage;

	private bool IsChecking;

	private ServerRequestErrorType errortype;

	private DateTime TimeOfNextCheck;

	public MessageSystem()
	{
		errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
	}

	public void UpdateMessageSystem(Player player)
	{
		if (!HasCheckedForMessage && !IsChecking)
		{
			DoCheck(player);
		}
		if (!IsChecking && TimeOfNextCheck > TimeOfLastCheck)
		{
			DoCheck(player);
		}
	}

	private void DoCheck(Player player)
	{
		TimeOfLastCheck = DateTime.UtcNow;
		IsChecking = true;
		Social_ID_Pair bestSocialID = player.socialData.GetBestSocialID();
		MessageRequest request = new MessageRequest(Game1.VersionNumber, bestSocialID.Social_UID, bestSocialID.socialsignintype);
		EGGONE_MOVETHISTOWHEREEVERITNEEDSTOBE(request, SeverRespondedToRequest);
	}

	public void EGGONE_MOVETHISTOWHEREEVERITNEEDSTOBE(MessageRequest request, DEL_SeverRespondedToRequest indelegate)
	{
	}

	public void SeverRespondedToRequest(MessageResponse messageresponse)
	{
		IsChecking = false;
		HasCheckedForMessage = true;
		if (messageresponse.errortype != ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			errortype = messageresponse.errortype;
			if (errortype == ServerRequestErrorType.NoInternet)
			{
				TimeOfNextCheck = TimeOfLastCheck.AddMinutes(1.0);
			}
			else
			{
				TimeOfNextCheck = TimeOfLastCheck.AddMinutes(NetworkDataVariables.MinutesToWaitIfServerTimedOut);
			}
		}
		else
		{
			TimeOfNextCheck = TimeOfLastCheck.AddMinutes(60.0);
		}
	}
}
