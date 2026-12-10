namespace Katas.CatsAndAMouse;

public static class CatsAndAMouseProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de consultas: ");
        if (!int.TryParse(Console.ReadLine(), out int queries) || queries < 1)
        {
            Console.WriteLine("Informe uma quantidade positiva de consultas.");
            return;
        }

        for (int i = 0; i < queries; i++)
        {
            Console.Write("Informe as posições do gato A, gato B e rato: ");
            string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3 || !int.TryParse(parts[0], out _) ||
                !int.TryParse(parts[1], out _) || !int.TryParse(parts[2], out _))
            {
                Console.WriteLine("Informe três posições inteiras.");
                return;
            }
        }
    }

    /// <summary>
    /// Retorna "Cat A", "Cat B" ou "Mouse C" conforme quem chega primeiro ao rato.
    /// Enunciado: https://www.hackerrank.com/challenges/cats-and-a-mouse/problem
    /// </summary>
    public static string CatAndMouse(int x, int y, int z)
    {
        throw new NotImplementedException();
    }
}
