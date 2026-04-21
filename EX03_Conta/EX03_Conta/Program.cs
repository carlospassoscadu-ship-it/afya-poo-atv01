using System;

namespace EX03_Conta
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente conta = new ContaCorrente(1001, "Carlos");
            Console.WriteLine(conta);

            conta.Depositar(200);
            Console.WriteLine($"Após depósito: {conta.Saldo} | Status: {conta.StatusConta}");

            conta.Sacar(600);
            Console.WriteLine($"Após saque: {conta.Saldo} | Status: {conta.StatusConta}");

            conta.Sacar(200);
            Console.WriteLine("Saque negado (sem saldo)");

            Console.WriteLine(conta);
            Console.ReadKey();
        }
    }
}