using AdventOfCode2026;

Day[] days =
[
    new Day01(), new Day02(), new Day03(), new Day04(), new Day05(),
    new Day06(), new Day07(), new Day08(), new Day09(), new Day10(),
    new Day11(), new Day12()
];

if (args.Length is < 1 or > 3 || !int.TryParse(args[0], out int day) || day < 1 || day > days.Length)
{
    Console.Error.WriteLine("Usage: dotnet run --project AdventOfCode2026 -- <day 1-12> [part 1 input file] [part 2 input file]");
    return 1;
}

string inputPath = args.Length >= 2 ? args[1] : Path.Combine("Inputs", $"Day{day:00}.txt");
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Input file not found: {inputPath}");
    return 1;
}

string? part2Path = args.Length == 3 ? args[2] : args.Length == 1 ? Path.Combine("Inputs", $"Day{day:00}.Part2.txt") : null;
if (args.Length == 3 && !File.Exists(part2Path))
{
    Console.Error.WriteLine($"Input file not found: {part2Path}");
    return 1;
}

string input = File.ReadAllText(inputPath);
string part2Input = part2Path is not null && File.Exists(part2Path) ? File.ReadAllText(part2Path) : input;
Console.WriteLine($"Part 1: {days[day - 1].Part1(input)}");
Console.WriteLine($"Part 2: {days[day - 1].Part2(part2Input)}");
return 0;
