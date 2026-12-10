namespace Katas.ElectronicsShop;

public static class ElectronicsShopProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe o orçamento e as quantidades de teclados e drives: ");
        if (!TryReadNumbers(Console.ReadLine(), 3, out int[] header) || header.Any(value => value < 1))
        {
            Console.WriteLine("Informe três inteiros positivos para orçamento e quantidades.");
            return;
        }

        Console.Write("Informe os preços dos teclados: ");
        if (!TryReadNumbers(Console.ReadLine(), header[1], out int[] keyboards) || keyboards.Any(price => price < 1))
        {
            Console.WriteLine("Informe a quantidade indicada de preços positivos para teclados.");
            return;
        }

        Console.Write("Informe os preços dos drives: ");
        if (!TryReadNumbers(Console.ReadLine(), header[2], out int[] drives) || drives.Any(price => price < 1))
        {
            Console.WriteLine("Informe a quantidade indicada de preços positivos para drives.");
            return;
        }
    }

    private static bool TryReadNumbers(string? line, int count, out int[] numbers)
    {
        string[] parts = (line ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        numbers = new int[parts.Length];
        if (parts.Length != count) return false;
        for (int i = 0; i < parts.Length; i++)
            if (!int.TryParse(parts[i], out numbers[i])) return false;
        return true;
    }

    /// <summary>
    /// Retorna o maior gasto com um teclado e um drive dentro do orçamento, ou -1.
    /// Enunciado: https://www.hackerrank.com/challenges/electronics-shop/problem
    /// </summary>
    public static int GetMoneySpent(int[] keyboards, int[] drives, int budget)
    {
        int maxSpent = -1;

        foreach (int keyboard in keyboards.OrderByDescending(k => k))
        {
            foreach (int drive in drives.OrderBy(d => d))
            {
                int totalCost = drive + keyboard;

                if (totalCost <= budget && totalCost > maxSpent)
                    maxSpent = totalCost;
            }
        }

        return maxSpent;
    }
}
