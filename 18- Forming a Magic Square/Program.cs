namespace Katas.FormingAMagicSquare;

public static class FormingAMagicSquareProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        var square = new List<List<int>>();
        for (int row = 0; row < 3; row++)
        {
            Console.Write($"Informe os três valores da linha {row + 1}: ");
            string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var values = new List<int>();
            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int value) || value < 1 || value > 9)
                {
                    Console.WriteLine("Informe três inteiros entre 1 e 9.");
                    return;
                }
                values.Add(value);
            }
            if (values.Count != 3)
            {
                Console.WriteLine("Informe três inteiros entre 1 e 9.");
                return;
            }
            square.Add(values);
        }

        Console.WriteLine(FormingMagicSquare(square));
    }

    /// <summary>
    /// Retorna o custo mínimo para converter a matriz em um quadrado mágico.
    /// Enunciado: https://www.hackerrank.com/challenges/magic-square-forming/problem
    /// </summary>
    public static int FormingMagicSquare(List<List<int>> s)
    {
        List<List<List<int>>> magicSquares =
        [
            [[8, 1, 6], [3, 5, 7], [4, 9, 2]],
            [[6, 1, 8], [7, 5, 3], [2, 9, 4]],
            [[4, 9, 2], [3, 5, 7], [8, 1, 6]],
            [[2, 9, 4], [7, 5, 3], [6, 1, 8]],
            [[8, 3, 4], [1, 5, 9], [6, 7, 2]],
            [[4, 3, 8], [9, 5, 1], [2, 7, 6]],
            [[6, 7, 2], [1, 5, 9], [8, 3, 4]],
            [[2, 7, 6], [9, 5, 1], [4, 3, 8]]
        ];

        int minCost = int.MaxValue;

        for (int k = 0; k < magicSquares.Count; k++)
        {
            int cost = 0;

            for (int i = 0; i < magicSquares[k].Count; i++)
            {
                for (int j = 0; j < magicSquares[k][i].Count; j++)
                {
                    cost += Math.Abs(s[i][j] - magicSquares[k][i][j]);
                }
            }

            if (cost < minCost)
                minCost = cost;
        }

        return minCost;
    }
}
