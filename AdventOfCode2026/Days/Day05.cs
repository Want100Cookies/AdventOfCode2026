namespace AdventOfCode2026;

public sealed class Day05 : Day
{

	public override string Part1(string input)
	{
		string[] buttons = input.Split(" ");

		Dictionary<string, Func<int, int>> buttonFunctions = ButtonsToFunctions(buttons);

		// Find all possible combinations of 3 instructions

		HashSet<int> outcomes = [];

		double possibleClicks = Math.Pow(buttons.Length, 3);

		for (int i = 0; i < possibleClicks; i++)
		{
			string button1 = buttons[i % buttonFunctions.Count];
			Func<int, int> buttonFunction1 = buttonFunctions[button1];

			for (int j = 0; j < buttons.Length; j++)
			{
				string button2 = buttons[j % buttonFunctions.Count];
				Func<int, int> buttonFunction2 = buttonFunctions[button2];

				for (int k = 0; k < buttons.Length; k++)
				{
					string button3 = buttons[k % buttonFunctions.Count];
					Func<int, int> buttonFunction3 = buttonFunctions[button3];

					int result = 0;

					result = buttonFunction1(result);
					result = buttonFunction2(result);
					result = buttonFunction3(result);

					outcomes.Add(result);
				}
			}
		}

		return outcomes.Sum().ToString();
	}

	public override string Part2(string input)
	{
		string[] buttons = input.Split(" ");
		Dictionary<string, Func<int, int>> buttonFunctions = ButtonsToFunctions(buttons);
		HashSet<int> outcomes = [0];
		Queue<int> pending = new Queue<int>([0]);

		while (pending.TryDequeue(out int current))
		{
			foreach (Func<int, int> buttonFunction in buttonFunctions.Values)
			{
				int result = buttonFunction(current);
				int digitCount = result.ToString().TrimStart('-').Length;

				if (digitCount <= 4 && outcomes.Add(result))
				{
					pending.Enqueue(result);
				}
			}
		}

		return outcomes.Sum().ToString();
	}

	private static Dictionary<string, Func<int, int>> ButtonsToFunctions(string[] buttons)
	{
		return buttons.ToDictionary<string, string, Func<int, int>>(
			button => button,
			button =>
			{
				switch (button)
				{
					case "[oct]":
						return i => int.Parse(Convert.ToString(i, 8));
					case "[bksp]":
						return i => i / 10;
				}

				switch (button[1])
				{
					case '*':
						return i => i * int.Parse(button[2..^1]);
					case '/':
						return i => i / int.Parse(button[2..^1]);
				}

				int indexOfArrow = button.IndexOf("->");

				if (indexOfArrow == -1)
				{
					return i => i * 10 + int.Parse(button[1..^1]);
				}

				int left = int.Parse(button[1..indexOfArrow]);
				int right = int.Parse(button[(indexOfArrow + 2)..^1]);

				return i => int.Parse(i.ToString().Replace(left.ToString(), right.ToString()));
			});
	}
}
