using System;
using System.Runtime.Serialization;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Digite a nota da primeira prova:");
        double notaPrimeiro = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a nota da segunda prova:");
        double notaSegundo = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a nota da terceira prova:");
        double notaTerceiro = double.Parse(Console.ReadLine());

        double media = (notaPrimeiro + notaSegundo + notaTerceiro) / 3;

        if (media >= 7 && media < 10)
        {
            Console.WriteLine("Aprovado");
        }
        else if (media == 5 && media < 6.9)
        {
            Console.WriteLine("Recuperaçao");
        }
        else
        {
            Console.WriteLine("Reprovado");
        }
    }
}
