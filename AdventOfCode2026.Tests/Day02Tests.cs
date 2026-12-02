namespace AdventOfCode2026.Tests
{
	[TestOf(nameof(Day02))]
	public class Day02Tests
	{
		[Test]
		[TestCase("roygbv", "11")]
		[TestCase("vbgyor", "30")]
		[TestCase("vvvvvv", "35")]
		public void WithSample_ExpectCorrectPart1Output(string input, string output)
		{
			Assert.That(new Day02().Part1(input), Is.EqualTo(output));
		}

		[Test]
		[TestCase("vrvbvg", "33")]
		[TestCase("groovyyoyo", "55")]
		[TestCase("roygbvroygbvroygbv", "103")]
		public void WithSample_ExpectCorrectPart2Output(string input, string output)
		{
			Assert.That(new Day02().Part2(input), Is.EqualTo(output));
		}
	}
}
