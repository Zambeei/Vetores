using System;
using System.Runtime.InteropServices.Marshalling;

class Program
{
    static void Main()
    {
        string[] aluno = new string[3];

        //colocando dados nas gavetas (indices)
        aluno[0] = "Deh";
        aluno[1] = "Deéh";
        aluno[2] = "Kaká";

        //Exibir apenas um aluno especifico usando indice
        Console.WriteLine(" O primeiro aluno da lista é: " +aluno[2]);
    }

}