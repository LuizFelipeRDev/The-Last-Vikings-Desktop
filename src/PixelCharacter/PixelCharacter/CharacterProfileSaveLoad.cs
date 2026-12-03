using System;
using System.Collections.Generic;
using SEngine;

namespace PixelCharacter;

internal class CharacterProfileSaveLoad
{
	public static string profileSaveName = "profileData";

	public static void LoadProfileData(ref CharacterProfile _profileData, Reader saveReader)
	{
		CharacterProfile characterProfile = new CharacterProfile();
		Logger.Print("LOAD PROFILE DATA CALLED");
		int _out = 0;
		if (saveReader.ReadInt(profileSaveName, ref _out) == Reader.ERROR_CODE.SUCCESS)
		{
			if (_out > 0)
			{
				try
				{
					for (int i = 0; i < _out; i++)
					{
						string _out2 = "";
						int _out3 = 0;
						saveReader.ReadString(profileSaveName, ref _out2);
						saveReader.ReadInt(profileSaveName, ref _out3);
						characterProfile.AddToCurrentOutfit(_out2, _out3);
					}
					_profileData = characterProfile;
				}
				catch
				{
					throw new Exception("loading profile error");
				}
				_profileData = characterProfile;
				return;
			}
			throw new Exception("loading profile error");
		}
		throw new Exception("loading profile error");
	}

	public static void SaveProfileData(CharacterProfile _profile, Writer saveWriter)
	{
		Console.WriteLine("SAVE PROFILE DATA CALLED");
		saveWriter.WriteInt(profileSaveName, _profile.currentOutfit.Count);
		foreach (KeyValuePair<string, int> item in _profile.currentOutfit)
		{
			saveWriter.WriteString(profileSaveName, item.Key);
			saveWriter.WriteInt(profileSaveName, item.Value);
		}
	}
}
