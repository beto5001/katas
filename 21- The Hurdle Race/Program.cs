namespace Katas.TheHurdleRace;

public static class TheHurdleRaceProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de barreiras e a altura do salto: ");
        string[] firstLine = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (firstLine.Length != 2 || !int.TryParse(firstLine[0], out int count) || count < 1 ||
            !int.TryParse(firstLine[1], out int k) || k < 1)
        {
            Console.WriteLine("Informe uma quantidade e uma altura de salto válidas.");
            return;
        }

        Console.Write("Informe as alturas das barreiras: ");
        string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        List<int> height = new();
        if (parts.Length != count)
        {
            Console.WriteLine("Informe a quantidade correta de alturas válidas.");
            return;
        }

        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int value) || value < 1)
            {
                Console.WriteLine("Informe a quantidade correta de alturas válidas.");
                return;
            }
            height.Add(value);
        }

        try
        {
            Console.WriteLine(HurdleRace(k, height));
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("Implemente a função HurdleRace para resolver o desafio.");
        }
    }

    /// <summary>
    /// Retorna a quantidade mínima de doses para ultrapassar todas as barreiras.
    /// Enunciado: https://www.hackerrank.com/challenges/the-hurdle-race/problem
    /// </summary>
    public static int HurdleRace(int k, List<int> height)
    {
        throw new NotImplementedException();
    }
}
