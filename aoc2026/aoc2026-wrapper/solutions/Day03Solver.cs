namespace aoc2026_wrapper.solutions;

public static class Day03Solver
{
    public static int FirstPuzzle(int maxX, int maxY, HashSet<(int, int)> forest)
    {
        var numberOfSquares = 0;
        for (var y = 0; y < maxY - 1; y++)
        {
            for (var x = 0; x < maxX - 1; x++)
            {
                if (forest.Contains((x, y)))
                {
                    numberOfSquares += SquaresFrom(x, y, forest, Math.Min(maxX - x, maxY - y), 0);
                }
            }
        }
        
        return numberOfSquares;
    }
    
    public static int SecondPuzzle(int maxX, int maxY, HashSet<(int, int)> forest)
    {
        var numberOfSquares = 0;
        for (var y = 0; y < maxY - 1; y++)
        {
            for (var x = 0; x < maxX - 1; x++)
            {
                if (forest.Contains((x, y)))
                {
                    numberOfSquares += RotatedSquaresFrom(x, y, forest, Math.Min(maxX - x, maxY - y), 0, 0);
                }
            }
        }
        
        return numberOfSquares;
    }

    private static int SquaresFrom(int x, int y, HashSet<(int, int)> forest, int length, int result)
        => length switch
        {
            0 => result,
            _ => SquaresFrom(
                x,
                y,
                forest,
                length - 1,
                IsSquare(x, y, length, forest) ? result + 1 : result)
        };

    private static bool IsSquare(int x, int y, int length, HashSet<(int, int)> forest)
    {
        return forest.Contains((x, y))
            && forest.Contains((x + length, y))
            && forest.Contains((x, y + length))
            && forest.Contains((x + length, y + length));
    }
    
    private static int RotatedSquaresFrom(int x, int y, HashSet<(int, int)> forest, int length, int rotation, int result)
        => length switch
        {
            0 => result,
            _ => RotatedSquaresFrom(
                x,
                y,
                forest,
                rotation > x ? length - 1 : length,
                rotation > x ? 0 : rotation + 1,
                IsRotatedSquare(x, y, length, rotation, forest) ? result + 1 : result)
        };

    private static bool IsRotatedSquare(int x, int y, int length, int rotation, HashSet<(int, int)> forest)
    {
        return forest.Contains((x, y))
               && forest.Contains((x + length, y + rotation))
               && forest.Contains((x - rotation, y + length))
               && forest.Contains((x + length - rotation, y + length + rotation));
    }
}