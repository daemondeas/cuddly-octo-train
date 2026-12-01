namespace aoc2026_wrapper.parsers;

public class Day01Parser : ICalendarParser<IEnumerable<int>>
{
    public IEnumerable<int> Parse(string input) => input.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
}