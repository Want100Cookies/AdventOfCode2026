namespace AdventOfCode2026.Tests;

[TestFixture, TestOf(typeof(Day04))]
internal class Day04Tests
{
	[Test]
	[TestCase("rgbrgbrgbr", 3)]
	[TestCase("?rv", 2)]
	[TestCase("o??v???y", 5)]
	[TestCase("??bg?v??", 4)]
	[TestCase("??b?????", 1)]
	[TestCase("???", 1)]
	public void WithSample_ExpectPartOne(string input, int output)
	{
		Assert.That(Day04.NeededInstructionsToPrintBarcode(input), Is.EqualTo(output));
	}


}