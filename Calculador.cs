using System;

class Program
{
    static void Main()
    {

        float[] gastos = new float [5];
        int posicao = 0;  //Nosso contador de índice
        float total = 0;

        while (posicao <5)
        {
            Console.Write($" Digite o valor do dia {posicao}: ");
            gastos[posicao]= float.Parse(Console.ReadLine());
            total = total + gastos[posicao];

            //Avançar para a proxima posição
            posicao++;
        }
        Console.WriteLine($" Total gasto na semana: {total}");
    }
}