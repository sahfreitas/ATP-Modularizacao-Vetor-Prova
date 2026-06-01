class Converte
{
    static int TotalSegundos(int horas, int min, int seg)
    {
        return horas * 3600 + min * 60 + seg;
    }

    public static void ExecutarConversao()
    {
        Console.Write("Digite as horas: ");
        int horas = int.Parse(Console.ReadLine());

        Console.Write("Digite os minutos: ");
        int min = int.Parse(Console.ReadLine());

        Console.Write("Digite os segundos: ");
        int seg = int.Parse(Console.ReadLine());

        int total = TotalSegundos(horas, min, seg);

        Console.WriteLine($"Total em segundos: {total}");
    }
}