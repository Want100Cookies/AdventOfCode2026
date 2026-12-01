namespace AdventOfCode2026;

internal sealed class Day01 : Day
{
	public override string Part1(string input)
	{
		Dictionary<int, int> numbers = GroupByCount(input);

		var maxThree = numbers.OrderByDescending(kv => kv.Value).Take(3);

		return maxThree.Aggregate(1, (acc, kv) => acc * kv.Key).ToString();
	}

	public override string Part2(string input)
	{
		Dictionary<int, int> numbers = GroupByCount(input);

		var minThree = numbers.OrderBy(kv => kv.Value).Take(3);

		return minThree.Aggregate(1, (acc, kv) => acc * kv.Key).ToString();
	}

	private static Dictionary<int, int> GroupByCount(string input)
	{
		Dictionary<int, int> numbers = new Dictionary<int, int>();

		foreach (string s in input.Split('\n'))
		{
			int i = int.Parse(s);

			if (numbers.TryGetValue(i, out int count))
			{
				numbers[i] = count + 1;
			}
			else
			{
				numbers[i] = 1;
			}
		}

		return numbers;
	}
}
