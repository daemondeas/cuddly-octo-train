using aoc2026_wrapper.parsers;

namespace aoc2026_wrapper.solutions;

public static class Day05Solver
{
    public static int FirstPuzzle(Instruction[] instructions) =>
        ApplyAllPossible(0, instructions, 3).Sum();
    
    public static int SecondPuzzle(Instruction[] instructions) =>
        ApplyAllPossiblesWrapper(0, instructions).Sum();
    
    private static HashSet<int> ApplyAllPossible(int num, Instruction[] instructions, int remaining)
    {
        var result = new HashSet<int> { num };
        if (remaining > 0)
        {
            foreach (var i in instructions)
            {
                var val = ApplyInstruction(num, i);
                var possibilities = ApplyAllPossible(val, instructions, remaining - 1);
                result.UnionWith(possibilities);
            }
        }
        
        return result;
    }

    private static HashSet<int> ApplyAllPossiblesWrapper(int num, Instruction[] instructions)
    {
        var result = new HashSet<int>();
        ApplyAllPossibles(num, instructions, result);
        return result;
    }
    
    private static void ApplyAllPossibles(int num, Instruction[] instructions, HashSet<int> current)
    {
        // ReSharper disable once CanSimplifySetAddingWithSingleCall
        if (current.Contains(num)) return;
        current.Add(num);
        foreach (var i in instructions)
        {
            var val = ApplyInstruction(num, i);
            if (val > 9999) continue;
            ApplyAllPossibles(val, instructions, current);
        }
    }
    
    private static int ApplyInstruction(int num, Instruction instruction) =>
        instruction switch
        {
            Append a => num * 10 + a.a,
            Multiply m => num * m.a,
            Divide d => num / d.a,
            Replace r => int.Parse(num.ToString().Replace(r.a.ToString(), r.b.ToString())),
            Octal => int.Parse(Convert.ToString(num, 8)),
            Backspace => num / 10
        };
}