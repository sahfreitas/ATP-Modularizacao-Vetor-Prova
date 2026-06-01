class Abundantes
{
    static bool EhAbundante(int n)
    {
        int soma = 0;

        for (int i = 1; i <= n / 2; i++)
        {
            if (n % i == 0)
            {
                soma += i;
            }
        }

        return soma > n;
    }

    public static void ExibirAbundantes()
    {
        int[] abundantes = new int[20];
        int contador = 0;
        int num = 1;

        while (contador < 20)
        {
            if (EhAbundante(num))
            {
                abundantes[contador] = num;
                contador++;
            }

            num++;
        }

        Console.WriteLine("Os 20 primeiros números abundantes são:");

        for (int i = 0; i < abundantes.Length; i++)
        {
            Console.Write(abundantes[i] + " ");
        }
    }
}