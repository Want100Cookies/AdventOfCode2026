namespace AdventOfCode2026;

public sealed class Day04 : Day
{
	public override string Part1(string input)
	{
		return input.Split(Environment.NewLine)
			.Sum(NeededInstructionsToPrintBarcode)
			.ToString();
	}

	public override string Part2(string input)
	{
		return NeededInstructionsToPrintBarcode(input.Replace(Environment.NewLine, string.Empty)).ToString();
	}

	public static int NeededInstructionsToPrintBarcode(string barcode)
	{
		const char wildcard = '?';

		// brute force the number of instructions from 1 to the length of the barcode
		// until we find a compatible set of instructions that can print the barcode
		for (int instructionCount = 1; instructionCount <= barcode.Length; instructionCount++)
		{
			char[] instructionColors = new char[instructionCount];
			bool compatible = true;

			for (int position = 0; position < barcode.Length; position++)
			{
				char color = barcode[position];
				if (color == wildcard)
				{
					continue;
				}

				int instructionIndex = position % instructionCount;
				if (instructionColors[instructionIndex] == '\0')
				{
					instructionColors[instructionIndex] = color;
				}
				else if (instructionColors[instructionIndex] != color)
				{
					compatible = false;
					break;
				}
			}

			if (compatible)
			{
				return instructionCount;
			}
		}

		return 0;
	}
}
