namespace SpringSocial;

public class Email_Sender
{
	public static void SendEmail(string Heading, string TextBody, string EmailAddress, object activity = null)
	{
		SEngine.Email_Sender.SendEmail(Heading, TextBody, EmailAddress, activity);
	}
}
