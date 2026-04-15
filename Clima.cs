using System;

class Program
{
    static void Main()
    {
        float [] clima = new float[3];
        Console.WriteLine("---CADASTRO DE TEMPERATURA---");

        
        Console.WriteLine(" Digite a temperatura das cidade:  ");
        clima[0]= float.Parse(Console.ReadLine());
// Usamos o float.Parse para converter a string digitada

        if (clima[0] <20)
        {
            Console.Write($" Cidade 1: Está frio. {clima[0]}°. ");
        }
        else if (clima[0] <=25)
        {
            Console.WriteLine($"Cidade 1: Está agradável. {clima[0]}°. ");
        }
        else
        {
            Console.Write($" Cidade 1: Está quente. {clima[0]}°. ");
        }

Console.WriteLine(" \nDigite a temperatura da cidade 2: ");
        clima[1]= Convert.ToInt32(Console.ReadLine());

        if (clima[1] <20)
        {
            Console.Write($" Cidade 2: Está frio. {clima[1]}°. ");
        }
        else if (clima[1] <=25)
        {
            Console.WriteLine($"Cidade 2: Está agradável. {clima[1]}°. ");
        }
        else
        {
            Console.Write($" Cidade 2: Está quente. {clima[1]}°. ");
        }

Console.WriteLine(" \nDigite a temperatura da cidade 3: ");
        clima[2]= Convert.ToInt32(Console.ReadLine());

        if (clima[2] <20)
        {
            Console.Write($" Cidade 3: Está frio. {clima[2]}°. ");
        }
        else if (clima[2] <=25)
        {
            Console.WriteLine($"Cidade 3: Está agradável. {clima[2]}°. ");
        }
        else
        {
            Console.Write($" Cidade 3: Está quente. {clima[2]}°. ");
        }

        Console.Write($" \nAs temperaturas são: \nCidade 1 está {clima[0]}° cidade 2 está {clima[1]}° Cidade 3 está {clima[2]}° ");
    }
}
