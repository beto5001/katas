namespace Katas.DrawingBook;

public static class DrawingBookProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de páginas: ");
        if (!int.TryParse(Console.ReadLine(), out int pageCount) || pageCount < 1)
        {
            Console.WriteLine("Informe uma quantidade inteira positiva de páginas.");
            return;
        }

        Console.Write("Informe a página desejada: ");
        if (!int.TryParse(Console.ReadLine(), out int targetPage) || targetPage < 1 || targetPage > pageCount)
        {
            Console.WriteLine("Informe uma página válida dentro do livro.");
            return;
        }

        Console.WriteLine($"Número mínimo de viradas: {PageCount(pageCount, targetPage)}");
    }

    /// <summary>
    /// Retorna o menor número de viradas para alcançar a página desejada,
    /// começando pelo início ou pelo fim do livro.
    /// Enunciado: https://www.hackerrank.com/challenges/drawing-book/problem
    /// </summary>
    public static int PageCount(int pageCount, int targetPage)
    {
        int viradasPeloInicio = targetPage / 2;
        int viradasPeloFim = pageCount / 2 - targetPage / 2;

        return Math.Min(viradasPeloInicio, viradasPeloFim);
    }
}
