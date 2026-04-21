using System;

namespace EX04_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personagem guerreiro = new Personagem("Carlos", "Guerreiro");
            Console.WriteLine(guerreiro);

            guerreiro.ReceberDano(50);
            Console.WriteLine($"Após dano: {guerreiro}");

            guerreiro.Curar(30);
            Console.WriteLine($"Após cura: {guerreiro}");

            guerreiro.SubirNivel();
            Console.WriteLine($"Após subir nível: {guerreiro}");

            guerreiro.ReceberDano(999);
            Console.WriteLine($"Após dano fatal: {guerreiro}");

            guerreiro.Curar(50);
            guerreiro.SubirNivel();

            guerreiro.Ressuscitar();
            Console.WriteLine($"Após ressuscitar: {guerreiro}");

            Console.ReadKey();
        }
    }
}