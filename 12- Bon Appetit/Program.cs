namespace Katas.BonAppetit;

public static class BonAppetitProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de itens e o índice do item que Anna não comeu: ");
        string[] header = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (header.Length != 2 || !int.TryParse(header[0], out int count) || count < 1 ||
            !int.TryParse(header[1], out int excludedIndex) || excludedIndex < 0 || excludedIndex >= count)
        {
            Console.WriteLine("Informe uma quantidade positiva e um índice válido.");
            return;
        }

        Console.Write("Informe os preços dos itens: ");
        string[] prices = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var bill = new List<int>();
        foreach (string price in prices)
        {
            if (!int.TryParse(price, out int value) || value < 0)
            {
                Console.WriteLine("Informe preços inteiros não negativos para todos os itens.");
                return;
            }
            bill.Add(value);
        }
        if (bill.Count != count)
        {
            Console.WriteLine("Informe preços inteiros não negativos para todos os itens.");
            return;
        }

        Console.Write("Informe o valor pago por Anna: ");
        if (!int.TryParse(Console.ReadLine(), out int charged) || charged < 0)
        {
            Console.WriteLine("Informe um valor inteiro não negativo.");
            return;
        }

        BonAppetit(bill, excludedIndex, charged);
    }

    /// <summary>
    /// Imprime Bon Appetit se a divisão estiver correta; caso contrário, imprime o reembolso devido a Anna.
    /// Anna não comeu o item no índice excludedIndex. Os demais itens são divididos igualmente.
    /// Enunciado: https://www.hackerrank.com/challenges/bon-appetit/problem
    /// </summary>
    public static void BonAppetit(List<int> bill, int excludedIndex, int charged)
    {
        int fairlyCharged = (bill.Sum() - bill[excludedIndex]) / 2;

        if (charged == fairlyCharged)
        {
            Console.WriteLine("Bon Appetit");
        }
        else
        {
            Console.WriteLine(charged - fairlyCharged);
        }
    }
}
