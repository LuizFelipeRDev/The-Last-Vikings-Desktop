using System;
using System.Collections.Generic;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravelCalculator;

internal class Mbox
{
	public int NegCX2;

	public int Cost;

	public DateTime StartTime;

	public DateTime EndTime;

	public List<MBp> mbps;

	public bool MboxIsAvailable;

	public Mbox(Player player)
	{
		bool WasServerTime;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		int dayOfWeek = (int)dateTimeNow.DayOfWeek;
		StartTime = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day);
		if (dayOfWeek < 4 && dayOfWeek != 0)
		{
			return;
		}
		if (WasServerTime)
		{
			MboxIsAvailable = true;
		}
		int dayOfYear = dateTimeNow.DayOfYear;
		dayOfYear -= dayOfWeek;
		int num = 6;
		int num2 = dayOfYear % num;
		Cost = 1150;
		NegCX2 = -2300;
		mbps = new List<MBp>();
		player.checkInSystem.CheckOfflineEventID(num2);
		if (dayOfWeek == 0)
		{
			EndTime = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day);
			EndTime = EndTime.AddDays(1.0);
			num2--;
			if (num2 < 0)
			{
				num2 += num;
			}
		}
		else
		{
			EndTime = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day);
			EndTime = EndTime.AddDays(7 - dayOfWeek + 1);
		}
		switch (num2)
		{
		case 0:
			mbps.Add(new MBp(2, 61, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 62, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(3, 19, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 57, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 56, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(2, 60, 0, _IsHero: true, _Ex: true));
			break;
		case 1:
			mbps.Add(new MBp(2, 63, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 64, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 65, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 33, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 42, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 55, 0, _IsHero: true, _Ex: false));
			break;
		case 2:
			mbps.Add(new MBp(2, 74, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 72, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 73, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(3, 78, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 32, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(2, 34, 0, _IsHero: true, _Ex: false));
			break;
		case 3:
			mbps.Add(new MBp(2, 71, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 76, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 75, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(3, 79, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 80, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(2, 77, 0, _IsHero: true, _Ex: true));
			break;
		case 4:
			mbps.Add(new MBp(2, 81, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 82, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 83, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 85, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 86, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 87, 0, _IsHero: true, _Ex: true));
			break;
		default:
			mbps.Add(new MBp(2, 66, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(3, 67, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(2, 68, 0, _IsHero: true, _Ex: true));
			mbps.Add(new MBp(3, 28, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(3, 38, 0, _IsHero: true, _Ex: false));
			mbps.Add(new MBp(2, 69, 0, _IsHero: true, _Ex: true));
			break;
		}
	}
}
