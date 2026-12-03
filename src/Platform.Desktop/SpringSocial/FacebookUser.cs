using Spring.Comms;

namespace SpringSocial.Facebook;

public class FacebookUser
{
	public string accessToken;

	public string id;

	public string email;

	public string firstName;

	public string middleName;

	public string lastName;

	public string name;

	public FacebookUser()
	{
		accessToken = "";
		id = "";
		email = "";
		firstName = "";
		middleName = "";
		lastName = "";
		name = "";
	}

	public FacebookUser(string _accessToken, string _id, string _email, string _userName, string _firstName, string _middleName, string _lastName, string _name)
	{
		accessToken = _accessToken;
		id = _id;
		email = _email;
		firstName = _firstName;
		middleName = _middleName;
		lastName = _lastName;
		name = _name;
	}
}

public enum RequestMode
{
	FRIENDS,
	USERINFO,
	NONE
}
