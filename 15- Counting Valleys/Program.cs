namespace Katas.CountingValleys;

public static class CountingValleysProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de passos: ");
        if (!int.TryParse(Console.ReadLine(), out int steps) || steps < 1)
        {
            Console.WriteLine("Informe uma quantidade inteira positiva de passos.");
            return;
        }

        Console.Write("Informe o caminho (U para subir e D para descer): ");
        string? path = Console.ReadLine();
        if (path is null || path.Length != steps || path.Any(step => step != 'U' && step != 'D'))
        {
            Console.WriteLine("Informe um caminho com a quantidade de passos indicada, usando apenas U e D.");
            return;
        }

        Console.WriteLine($"Quantidade de vales: {CountingValleys(steps, path)}");
    }

    /// <summary>
    /// Retorna a quantidade de vales percorridos no caminho.
    /// Um vale começa ao descer do nível do mar e termina ao retornar a ele.
    /// Enunciado: https://www.hackerrank.com/challenges/counting-valleys/problem
    /// </summary>
    public static int CountingValleys(int steps, string path)
    {
        bool isUnderSeaLevel = false;
        int seaLevel = 0;
        int actualLevel = 0;
        int valleyCount = 0;

        for (int i = 0; i < steps; i++)
        {
            if (path[i] == 'U')
                actualLevel++;
            if (path[i] == 'D')
                actualLevel--;

            if (actualLevel < seaLevel && !isUnderSeaLevel)
            {
                valleyCount++;
                isUnderSeaLevel = true;
            }
            else if (actualLevel >= seaLevel)
            {
                isUnderSeaLevel = false;
            }
        }

        return valleyCount;
    }
}
