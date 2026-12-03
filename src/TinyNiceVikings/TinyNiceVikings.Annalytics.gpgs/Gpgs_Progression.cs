namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Progression
{
	internal static void PlayerFinishedBattleRaidOnPort(int Wave, int TownIndex, bool IsSeaBattle)
	{
		switch (Wave)
		{
		case 0:
			if (IsSeaBattle)
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQygE", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQywE", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzAE", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzQE", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzgE", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1AE", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1QE", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1gE", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1wE", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2AE", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3gE", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3wE", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ4AE", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ4QE", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ4gE", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6AE", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6QE", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6gE", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6wE", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7AE", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8gE", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8wE", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ9AE", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ9QE", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ9gE", 1);
					break;
				}
			}
			else
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzwE", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0AE", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0QE", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0gE", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0wE", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2QE", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2gE", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2wE", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3AE", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3QE", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ4wE", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ5AE", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ5QE", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ5gE", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ5wE", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7QE", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7gE", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7wE", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8AE", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8QE", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ9wE", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-AE", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-QE", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-gE", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-wE", 1);
					break;
				}
			}
			break;
		case 1:
			if (IsSeaBattle)
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_AE", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_QE", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_gE", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_wE", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgAI", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhgI", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhwI", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiAI", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiQI", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQigI", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkAI", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkQI", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkgI", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkwI", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlAI", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmgI", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmwI", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnAI", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnQI", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQngI", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpAI", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpQI", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpgI", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpwI", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqAI", 1);
					break;
				}
			}
			else
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgQI", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQggI", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgwI", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhAI", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhQI", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiwI", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjAI", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjQI", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjgI", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjwI", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlQI", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlgI", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlwI", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmAI", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmQI", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnwI", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoAI", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoQI", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQogI", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQowI", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqQI", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqgI", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqwI", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrAI", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrQI", 1);
					break;
				}
			}
			break;
		case 2:
			if (IsSeaBattle)
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrgI", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrwI", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsAI", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsQI", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsgI", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuAI", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuQI", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQugI", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuwI", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvAI", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwgI", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwwI", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxAI", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxQI", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxgI", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzAI", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzQI", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzgI", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQzwI", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0AI", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1gI", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1wI", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2AI", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2QI", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2gI", 1);
					break;
				}
			}
			else
			{
				switch (TownIndex)
				{
				case 0:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQswI", 1);
					break;
				case 1:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtAI", 1);
					break;
				case 2:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtQI", 1);
					break;
				case 3:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtgI", 1);
					break;
				case 4:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtwI", 1);
					break;
				case 5:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvQI", 1);
					break;
				case 6:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvgI", 1);
					break;
				case 7:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvwI", 1);
					break;
				case 8:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwAI", 1);
					break;
				case 9:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwQI", 1);
					break;
				case 10:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxwI", 1);
					break;
				case 11:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQyAI", 1);
					break;
				case 12:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQyQI", 1);
					break;
				case 13:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQygI", 1);
					break;
				case 14:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQywI", 1);
					break;
				case 15:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0QI", 1);
					break;
				case 16:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0gI", 1);
					break;
				case 17:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ0wI", 1);
					break;
				case 18:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1AI", 1);
					break;
				case 19:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ1QI", 1);
					break;
				case 20:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ2wI", 1);
					break;
				case 21:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3AI", 1);
					break;
				case 22:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3QI", 1);
					break;
				case 23:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3gI", 1);
					break;
				case 24:
					GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ3wI", 1);
					break;
				}
			}
			break;
		}
	}
}
