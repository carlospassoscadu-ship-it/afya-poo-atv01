using System;

namespace EX02_Cofre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cofre cofre = new Cofre("Carlos", "1234");
            Console.WriteLine(cofre);

            Console.WriteLine(cofre.Abrir("0000"));
            Console.WriteLine(cofre.Abrir("0000"));
            Console.WriteLine(cofre.Abrir("0000"));
            Console.WriteLine(cofre.Abrir("1234"));

            cofre.Reset();
            Console.WriteLine(cofre.Abrir("1234"));
            Console.WriteLine(cofre.AlterarSenha("1234", "9999"));
            Console.WriteLine(cofre);

            Console.ReadKey();
        }
    }
}