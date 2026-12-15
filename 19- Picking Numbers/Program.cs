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

        int result = PickingNumbers(numbers);

        Console.WriteLine("O tamanho da maior seleção é: {0}", result);
    }

    /// <summary>
    /// Retorna o tamanho da maior seleção em que a diferença absoluta entre quaisquer dois valores é no máximo 1.
    /// Enunciado: https://www.hackerrank.com/challenges/picking-numbers/problem
    /// </summary>
    public static int PickingNumbers(List<int> a)
    {
        int maxCount = 0;
        Dictionary<int, int> frequencia = [];

        foreach (int numero in a)
        {
            if (frequencia.TryGetValue(numero, out int value1))
                frequencia[numero] = ++value1;
            else
                frequencia[numero] = 1;
        }

        foreach (KeyValuePair<int, int> chaveValor in frequencia)
        {
            int count = chaveValor.Value + frequencia.GetValueOrDefault(chaveValor.Key + 1);
            maxCount = Math.Max(maxCount, count);
        }

        return maxCount; 
    }
}
