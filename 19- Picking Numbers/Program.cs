namespace Katas.PickingNumbers;

public static class PickingNumbersProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de números: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count < 2 || count > 100)
        {
            Console.WriteLine("Informe uma quantidade entre 2 e 100.");
            return;
        }

        Console.Write("Informe os números separados por espaços: ");
        string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var numbers = new List<int>();
        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int value) || value < 1 || value > 99)
            {
                Console.WriteLine("Informe a quantidade indicada de inteiros entre 1 e 99.");
                return;
            }
            numbers.Add(value);
        }

        if (numbers.Count != count)
        {
            Console.WriteLine("Informe a quantidade indicada de inteiros entre 1 e 99.");
            return;
        }

        // Chame PickingNumbers e exiba o resultado após implementar a função.
    }

    /// <summary>
    /// Retorna o tamanho da maior seleção em que a diferença absoluta entre quaisquer dois valores é no máximo 1.
    /// Enunciado: https://www.hackerrank.com/challenges/picking-numbers/problem
    /// </summary>
    public static int PickingNumbers(List<int> a)
    {
        throw new NotImplementedException();
    }
}
