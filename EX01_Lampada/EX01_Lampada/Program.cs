using System;

namespace EX01_Lampada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lampada lamp = new Lampada("Philips", "LED");
            Console.WriteLine(lamp);

            lamp.Alternar();
            lamp.AjustarBrilho(70);
            Console.WriteLine(lamp);

            lamp.Alternar();
            Console.WriteLine(lamp);

            Console.ReadKey();
        }
    }
}