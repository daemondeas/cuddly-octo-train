using aoc2026_wrapper.parsers;

namespace aoc2026_wrapper.solutions;

public static class Day02Solver
{
    public static int FirstPuzzle(IEnumerable<Colour> instructions)
    {
        var distance = 0;
        var current = Colour.Red;
        foreach (var instruction in instructions)
        {
            distance += Distance(current, instruction);
            current = instruction;
        }
        
        return distance;
    }

    public static int SecondPuzzle(IEnumerable<Colour> instructions)
    {
        var reSorted = new List<Colour>(instructions.Count());
        var current = Colour.Red;
        do
        {
            for (var i = 0; i < instructions.Count(c => c == current); i++)
            {
                reSorted.Add(current);
            }

            if (current == Colour.Red)
            {
                current = Colour.Violet;
            }
            else
            {
                current--;
            }
        } while (current != Colour.Red);
        
        return FirstPuzzle(reSorted);
    }

    private static int Distance(Colour a, Colour b)
    {
        if (a == b)
            return 6;
        if (a > b)
            return 6 + b - a;
        return b - a;
    }
}