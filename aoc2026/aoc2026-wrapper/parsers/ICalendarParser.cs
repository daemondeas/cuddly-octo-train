namespace aoc2026_wrapper.parsers;

public interface ICalendarParser<out T>
{
    T Parse(string input);
}