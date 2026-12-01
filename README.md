# AdventOfCode2026
My solutions for advent of code 2026

## Getting started

Install the .NET 10 SDK. From the repository root, save your Part 1 puzzle input
as `Inputs/Day01.txt` (substitute the two-digit day number as needed), then run:

```sh
dotnet run --project AdventOfCode2026 -- 1
```

By default, both parts use `Inputs/Day01.txt`. If Part 2 has different input,
save it as `Inputs/Day01.Part2.txt`; the runner uses it automatically when
present. You can also supply input paths explicitly, for example to try a
sample or two different files:

```sh
dotnet run --project AdventOfCode2026 -- 1 /path/to/sample.txt
dotnet run --project AdventOfCode2026 -- 1 /path/to/part1.txt /path/to/part2.txt
```

With one explicit path, both parts use that file; with two paths, each part
uses its own. If the second path is specified but missing, the runner reports
an error rather than falling back.

Put each day's answers in `AdventOfCode2026/Days/DayXX.cs`, replacing the
`Not solved yet` return values in `Part1` and `Part2`. Both methods receive
their respective input file contents as a string. The runner prints both
answers. Keep the `Inputs/` directory in the repository, but not personal
puzzle input files: `Inputs/*.txt` is ignored by Git because Advent of Code
inputs should not be redistributed publicly.
