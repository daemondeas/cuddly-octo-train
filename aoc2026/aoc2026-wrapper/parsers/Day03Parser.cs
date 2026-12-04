namespace aoc2026_wrapper.parsers;

public class Day03Parser : ICalendarParser<((int, int), HashSet<(int, int)>)>
{
    public ((int, int), HashSet<(int, int)>) Parse(string input)
    {
        var forestMap = new HashSet<(int, int)>();
        var rows = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        for (var y = 0; y < rows.Length; y++)
        {
            for (var x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '#')
                {
                    forestMap.Add((x, y));
                }
            }
        }
        
        return ((rows[0].Length, rows.Length), forestMap);
    }
}