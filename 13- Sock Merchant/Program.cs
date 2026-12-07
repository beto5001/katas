namespace Katas.SockMerchant;

public static class SockMerchantProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de meias: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count < 1)
        {
            Console.WriteLine("Informe uma quantidade inteira positiva.");
            return;
        }

        Console.Write("Informe as cores das meias: ");
        string[] input = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var colors = new List<int>();
        foreach (string item in input)
        {
            if (!int.TryParse(item, out int color))
            {
                Console.WriteLine("Informe uma cor inteira para cada meia.");
                return;
            }
            colors.Add(color);
        }

        if (colors.Count != count)
        {
            Console.WriteLine("Informe uma cor inteira para cada meia.");
            return;
        }

        Console.WriteLine(SockMerchant(count, colors));
    }

    /// <summary>
    /// Retorna a quantidade de pares de meias da mesma cor.
    /// Enunciado: https://www.hackerrank.com/challenges/sock-merchant/problem
    /// </summary>
    public static int SockMerchant(int count, List<int> colors)
    {
        List<int> colorsDistinct = [.. colors.Distinct()];
        int pairCounter = 0; 

        foreach (int color in colorsDistinct)
        {
            int aparicoes = colors.Where(c => c == color).Count();
            pairCounter += aparicoes / 2;
        }

        return pairCounter;
    }
}
