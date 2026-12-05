namespace aoc2026_wrapper.parsers;

public class Day04Parser : ICalendarParser<IEnumerable<IEnumerable<BarcodeColour>>>
{
    public IEnumerable<IEnumerable<BarcodeColour>> Parse(string input) =>
        input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => r.ToCharArray().Select(ParseColour));

    private BarcodeColour ParseColour(char input) =>
        input switch
        {
            'r' => BarcodeColour.Red,
            'o' => BarcodeColour.Orange,
            'y' => BarcodeColour.Yellow,
            'g' => BarcodeColour.Green,
            'b' => BarcodeColour.Blue,
            'v' => BarcodeColour.Violet,
            '?' => BarcodeColour.Unknown,
        };
}

public enum BarcodeColour
{
    Red,
    Green,
    Blue,
    Yellow,
    Orange,
    Violet,
    Unknown,
}