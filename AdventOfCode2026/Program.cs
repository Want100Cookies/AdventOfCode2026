using AdventOfCode2026;

Day[] days =
[
    new Day01(), new Day02(), new Day03(), new Day04(), new Day05(),
    new Day06(), new Day07(), new Day08(), new Day09(), new Day10(),
    new Day11(), new Day12(), new Day13(), new Day14(), new Day15(),
    new Day16(), new Day17(), new Day18(), new Day19(), new Day20(),
    new Day21(), new Day22(), new Day23(), new Day24(), new Day25()
];

if (args.Length is < 1 or > 2 || !int.TryParse(args[0], out int day) || day < 1 || day > days.Length)
{
    Console.Error.WriteLine("Usage: dotnet run --project AdventOfCode2026 -- <day 1-25> [input file]");
    return 1;
}

string inputPath = args.Length == 2 ? args[1] : Path.Combine("Inputs", $"Day{day:00}.txt");
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Input file not found: {inputPath}");
    return 1;
}

string input = File.ReadAllText(inputPath);
Console.WriteLine($"Part 1: {days[day - 1].Part1(input)}");
Console.WriteLine($"Part 2: {days[day - 1].Part2(input)}");
return 0;
