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
		List<(int X, int Y)> trees = [];

		for (int y = 0; y < rows.Length; y++)
		{
			for (int x = 0; x < rows[y].Length; x++)
			{
				if (rows[y][x] == Tree)
				{
					trees.Add((x, y));
				}
			}
		}

		Dictionary<(long MidpointX, long MidpointY, long LengthSquared), List<(long DeltaX, long DeltaY)>> diagonalsByCenter = [];

		for (int i = 0; i < trees.Count; i++)
		{
			for (int j = i + 1; j < trees.Count; j++)
			{
				(long DeltaX, long DeltaY) = ((long) trees[j].X - trees[i].X, (long) trees[j].Y - trees[i].Y);
				(long MidpointX, long MidpointY, long LengthSquared) key = (
					(long) trees[i].X + trees[j].X,
					(long) trees[i].Y + trees[j].Y,
					DeltaX * DeltaX + DeltaY * DeltaY);

				if (!diagonalsByCenter.TryGetValue(key, out List<(long DeltaX, long DeltaY)>? diagonals))
				{
					diagonalsByCenter[key] = diagonals = [];
				}

				diagonals.Add((DeltaX, DeltaY));
			}
		}

		long count = 0;
		foreach (List<(long DeltaX, long DeltaY)> diagonals in diagonalsByCenter.Values)
		{
			for (int i = 0; i < diagonals.Count; i++)
			{
				for (int j = i + 1; j < diagonals.Count; j++)
				{
					if (diagonals[i].DeltaX * diagonals[j].DeltaX + diagonals[i].DeltaY * diagonals[j].DeltaY == 0)
					{
						count++;
					}
				}
			}
		}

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

					int width = rightX - leftX;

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
