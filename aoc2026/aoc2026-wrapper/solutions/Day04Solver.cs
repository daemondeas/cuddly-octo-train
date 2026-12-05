using aoc2026_wrapper.parsers;

namespace aoc2026_wrapper.solutions;

public static class Day04Solver
{
    public static int FirstPuzzle(IEnumerable<IEnumerable<BarcodeColour>> barcodes) =>
        barcodes.Sum(ShortestInstructionLength);
    
    private static int ShortestInstructionLength(IEnumerable<BarcodeColour> barcode)
    {
        for (var i = 1; i < barcode.Count(); i++)
        {
            var instructions = GenerateInstructionsOfLength(i);
            foreach (var instruction in instructions)
            {
                if (InstructionMatchesBarcode(barcode, instruction))
                {
                    return i;
                }
            }
        }
        
        return barcode.Count();
    }

    private static bool InstructionMatchesBarcode(IEnumerable<BarcodeColour> barcode,
        IEnumerable<BarcodeColour> instruction)
    {
        for (var i = 0; i < barcode.Count(); i++)
        {
            if (barcode.ElementAt(i) != BarcodeColour.Unknown &&
                barcode.ElementAt(i) != instruction.ElementAt(i % instruction.Count()))
            {
                return false;
            }
        }
        
        return true;
    }

    private static BarcodeColour[][] GenerateInstructionsOfLength(int length)
    {
        var result = new BarcodeColour[Pow6(length)][];
        for (var i = 0; i < length; i++)
        {
            for (var j = 0; j < Pow6(length); j++)
            {
                if (i == 0)
                {
                    result[j] = new BarcodeColour[length];
                }
                
                result[j][i] = IntToColour(j / Pow6(length - 1 - i) % 6);
            }
        }
        
        return result;
    }

    private static BarcodeColour IntToColour(int number) =>
        number switch
        {
            0 => BarcodeColour.Red,
            1 => BarcodeColour.Orange,
            2 => BarcodeColour.Yellow,
            3 => BarcodeColour.Green,
            4 => BarcodeColour.Blue,
            5 => BarcodeColour.Violet,
        };

    private static int Pow6(int exp) =>
        exp switch
        {
            0 => 1,
            _ => 6 * Pow6(exp - 1),
        };
}