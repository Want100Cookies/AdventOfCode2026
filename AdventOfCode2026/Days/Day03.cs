namespace AdventOfCode2026;

public sealed class Day03 : Day
{
	private const int Tree = '#';

	public override string Part1(string input)
	{
		char[][] rows = ParseInput(input);

		int count = FindRectangles(rows);

		return count.ToString();
	}

	public override string Part2(string input)
	{
		char[][] rows = ParseInput(input);

		int count = FindRectangles(rows);

		Dictionary<(int x1, int y1, int x2, int y2), double> distances = new Dictionary<(int x1, int y1, int x2, int y2), double>();

		// Precompute distances between all pairs of trees
		for (int y1 = 0; y1 < rows.Length; y1++)
		{
			for (int x1 = 0; x1 < rows[y1].Length; x1++)
			{
				if (rows[y1][x1] != Tree)
				{
					continue;
				}

				for (int y2 = 0; y2 < rows.Length; y2++)
				{
					for (int x2 = 0; x2 < rows[y2].Length; x2++)
					{
						if (rows[y2][x2] != Tree || (x1 == x2 && y1 == y2))
						{
							continue;
						}

						var d = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

						distances.TryAdd((x1, y1, x2, y2), d);
					}
				}
			}
		}

		// Find all distances that are equal they can be the sides of a rectangle
		var z = distances.GroupBy(x => x.Value);

		// Then for each group of distances, find all pairs of points that have that distance and check if they can form a rectangle


		return count.ToString();
	}

	private static int FindRectangles(char[][] rows)
	{
		int count = 0;

		for (int y = 0; y < rows.Length; y++)
		{
			ReadOnlySpan<char> row = rows[y];

			int xToTryForLeft = 0;
			while (TryGetNextTreeInRow(xToTryForLeft, row, out int leftX))
			{
				int xToTryForRight = xToTryForLeft = leftX + 1;
				while (TryGetNextTreeInRow(xToTryForRight, row, out int rightX))
				{
					xToTryForRight = rightX + 1;

					var width = rightX - leftX;

					int bottomY = y + width;
					if (bottomY < rows.Length
						&& rows[bottomY][leftX] == Tree
						&& rows[bottomY][rightX] == Tree)
					{
						count++;
					}
				}
			}
		}

		return count;
	}

	private static char[][] ParseInput(string input)
	{
		char[][] rows = input.Split(Environment.NewLine).Select(row => row.ToCharArray()).ToArray();
		return rows;
	}

	private static bool TryGetNextTreeInRow(int startIndex, ReadOnlySpan<char> row, out int nextTreeIndex)
	{
		nextTreeIndex = -1;
		for (int i = startIndex; i < row.Length; i++)
		{
			if (row[i] == Tree)
			{
				nextTreeIndex = i;
				return true;
			}
		}
		return false;
	}

	private static void Print(char[][] rows)
	{
		foreach (char[] row in rows)
		{
			Console.WriteLine(row);
		}
	}
}
