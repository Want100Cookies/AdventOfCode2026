namespace AdventOfCode2026.Tests;

[TestFixture, TestOf(typeof(Day03))]
internal class Day03Tests
{
	[Test]
	[TestCase("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
	[TestCase(".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", "1")]
	[TestCase(".....\r\n.....\r\n.##..\r\n.##..\r\n.....", "1")]
	[TestCase("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "1")]
	[TestCase("#..#\r\n.##.\r\n.##.\r\n#..#", "2")]
	[TestCase("#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", "2")]
	[TestCase("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", "2")]
	[TestCase(".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", "2")]
	[TestCase("#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "5")]
	[TestCase("#####\r\n#####\r\n#####\r\n#####\r\n#####", "30")]
	public void WithSample_ExpectPartOne(string input, string output)
	{
		Assert.That(new Day03().Part1(input), Is.EqualTo(output));
	}

	[Test]
	[TestCase("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
	[TestCase(".#...\r\n....#\r\n.....\r\n#....\r\n...#.", "1")]
	[TestCase("..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "1")]
	[TestCase("....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....", "1")]
	[TestCase("#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "6")]
	[TestCase("..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", "6")]
	[TestCase("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "5")]
	[TestCase("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", "196")]
	public void WithSample_ExpectPartTwo(string input, string output)
	{
		Assert.That(new Day03().Part2(input), Is.EqualTo(output));
	}
}