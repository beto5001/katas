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
    }

    /// <summary>
    /// Retorna o custo mínimo para converter a matriz em um quadrado mágico.
    /// Enunciado: https://www.hackerrank.com/challenges/magic-square-forming/problem
    /// </summary>
    public static int FormingMagicSquare(List<List<int>> s)
    {
        throw new NotImplementedException();
    }
}
