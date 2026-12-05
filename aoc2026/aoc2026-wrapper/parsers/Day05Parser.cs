namespace aoc2026_wrapper.parsers;

public class Day05Parser : ICalendarParser<Instruction[]>
{
    public Instruction[] Parse(string input) =>
        [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s.TrimEnd()).Select(ParseInstruction)];
    
    private static Instruction ParseInstruction(string input)
    {
        if (input == "[bksp]")
            return new Backspace();
        if (input == "[oct]")
            return new Octal();
        if (input.StartsWith("[*"))
            return new Multiply(int.Parse(input[2..^1]));
        if (input.StartsWith("[/"))
            return new Divide(int.Parse(input[2..^1]));
        if (input.Contains("->"))
            return new Replace(int.Parse(input[1..input.IndexOf('-')]), int.Parse(input[(input.IndexOf('>')+1)..^1]));
        return new Append(int.Parse(input[1..^1]));
    }
}

public record class Append(int a);
public record class Multiply(int a);
public record class Divide(int a);
public record class Replace(int a, int b);
public record class Octal;
public record class Backspace;

public union Instruction (Append, Multiply, Divide, Replace, Octal, Backspace);