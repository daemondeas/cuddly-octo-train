namespace aoc2026_wrapper.solutions;

public static class Day01Solver
{
    public static int FirstPuzzle(IEnumerable<int> input) =>
        input.GroupBy(i => i).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key).Aggregate((x, y) => x * y);
    
    public static int SecondPuzzle(IEnumerable<int> input) =>
        input.GroupBy(i => i).OrderBy(g => g.Count()).Take(3).Select(g => g.Key).Aggregate((x, y) => x * y);
}