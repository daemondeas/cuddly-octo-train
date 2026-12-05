using aoc2026_wrapper.parsers;
using aoc2026_wrapper.solutions;

Console.WriteLine("Day:");
var day = int.Parse(Console.ReadLine());
Console.WriteLine("Test/Real?");
var inputType = Console.Read();
var path = FilePath(day, (char)inputType);
var input = File.ReadAllText($"../../../../../{path}");

switch (day)
{
    case 1:
        var parser = new Day01Parser();
        var parsedInput = parser.Parse(input);
        Console.WriteLine(Day01Solver.FirstPuzzle(parsedInput));
        Console.WriteLine(Day01Solver.SecondPuzzle(parsedInput));
        break;
    case 2:
        var parser2 = new Day02Parser();
        var parsedInput2 = parser2.Parse(input);
        Console.WriteLine(Day02Solver.FirstPuzzle(parsedInput2));
        Console.WriteLine(Day02Solver.SecondPuzzle(parsedInput2));
        break;
    case 3:
        var parser3 = new Day03Parser();
        var ((x, y), forest) = parser3.Parse(input);
        Console.WriteLine(Day03Solver.FirstPuzzle(x, y, forest));
        Console.WriteLine(Day03Solver.SecondPuzzle(x, y, forest));
        break;
    case 4:
        var parser4 = new Day04Parser();
        var parsedInput4 = parser4.Parse(input);
        Console.WriteLine(Day04Solver.FirstPuzzle(parsedInput4));
        // Console.WriteLine(Day04Solver.SecondPuzzle(parsedInput2));
        break;
    case 5:
        var parser5 = new Day05Parser();
        var parsedInput5 = parser5.Parse(input);
        Console.WriteLine(Day05Solver.FirstPuzzle(parsedInput5));
        Console.WriteLine(Day05Solver.SecondPuzzle(parsedInput5));
        break;
    default:
        throw new ArgumentOutOfRangeException(nameof(day), day, null);
}

const string rDir = "real-inputs";
const string tDir = "test-inputs";
string FilePath(int date, char inpType) => (inpType == 'r' ? rDir : tDir) + $"/{date}";