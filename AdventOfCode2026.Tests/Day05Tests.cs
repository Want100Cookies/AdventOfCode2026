namespace AdventOfCode2026.Tests;

[TestFixture, TestOf(typeof(Day05))]
internal class Day05Tests
{
	private const string Sample = "[9] [*9] [/2] [1->9] [oct] [bksp]";

	[Test]
	public void WithSample_ExpectPartOne()
	{
		Assert.That(new Day05().Part1(Sample), Is.EqualTo("4268"));
	}

	[Test]
	public void WithSample_ExpectPartTwo()
	{
		Assert.That(new Day05().Part2(Sample), Is.EqualTo("35332647"));
	}
}