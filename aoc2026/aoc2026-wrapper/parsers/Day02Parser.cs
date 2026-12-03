namespace aoc2026_wrapper.parsers;

public class Day02Parser : ICalendarParser<IEnumerable<Colour>>
{
    public IEnumerable<Colour> Parse(string input) =>
        input.ToCharArray().Where(IsValidColour).Select(ParseColour);

    private static Colour ParseColour(char input) =>
        input switch
        {
            'r' => Colour.Red,
            'o' => Colour.Orange,
            'y' => Colour.Yellow,
            'g' => Colour.Green,
            'b' => Colour.Blue,
            'v' => Colour.Violet,
        };
    
    private static bool IsValidColour(char input) =>
        "roygbv".ToCharArray().Contains(input);
}

public enum Colour
{
    Red = 0,
    Orange = 1,
    Yellow = 2,
    Green = 3,
    Blue = 4,
    Violet = 5
}