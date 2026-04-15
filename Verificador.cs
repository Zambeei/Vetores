using System;

class Program
{
    static void Main()
    {
        int [] caixa = new int[5];
        int cont =0;

        Console.Write(" --- ESTOQUE ---");

        Console.WriteLine("\n Digite a quantidade de produtos na 1° caixa");
        caixa[0] = int.Parse(Console.ReadLine());

        Console.WriteLine("\n Digite a quantidade de produtos na 2° caixa");
        caixa[1] = int.Parse(Console.ReadLine());

        Console.WriteLine(" \nDigite a quantidade de produtos na 3° caixa");
        caixa[2] = int.Parse(Console.ReadLine());

        Console.WriteLine("\n Digite a quantidade de produtos na 4° caixa");
        caixa[3] = int.Parse(Console.ReadLine());

        Console.WriteLine(" \nDigite a quantidade de produtos na 5° caixa");
        caixa[4] = int.Parse(Console.ReadLine());

        Console.WriteLine("---VERIFICANDO---");

        while( cont <caixa.Length )
        {
            if (caixa[cont] <10)
            {
                Console.Write($" \nCaixa{cont + 1}: Reposição Necessária! ");
            }
            else
            {
                Console.Write($" \nCaixa{cont + 1}: Estoque OK "); 
            }
            cont++;
        }
    }
}
