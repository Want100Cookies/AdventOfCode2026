namespace AdventOfCode2026;

public sealed class Day02 : Day
{
	private const string Waypoints = "roygbv";

	public override string Part1(string input)
	{
		int totalDistance = FindTotalDistance(input);

		return totalDistance.ToString();
	}

	public override string Part2(string input)
	{
		//since you start at r, the first waypoint is always r, so we can just sort the input by the order of the waypoints and then calculate the distance

		char[] copy = Waypoints.Skip(1).Append(Waypoints[0]).ToArray();

		char[] inputCharArray = input.ToCharArray();

		inputCharArray.Sort((left, right) => copy.IndexOf(right) - copy.IndexOf(left));

		return Part1(new string(inputCharArray));
	}

	private static int FindTotalDistance(string input)
	{
		int totalDistance = 0;
		int previousPosition = 0;
		int currentPosition = 0;

		foreach (char nextWaypoint in input)
		{
			do
			{
				currentPosition += 1;

				char currentWaypoint = Waypoints[currentPosition % Waypoints.Length];

				if (currentWaypoint == nextWaypoint)
				{
					totalDistance += currentPosition - previousPosition;
					previousPosition = currentPosition;
					break;
				}
			} while (true);
		}

		return totalDistance;
	}
}
