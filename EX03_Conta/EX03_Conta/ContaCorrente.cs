using System;

namespace EX03_Conta
{
    public class ContaCorrente
    {
        private readonly int _numeroConta;
        private string _titular;
        private double _saldo;
        private double _limite;

        public ContaCorrente(int numeroConta, string titular)
        {
            _numeroConta = numeroConta;
            _titular = titular;
            _saldo = 0;
            _limite = 500;
        }

        public int NumeroConta => _numeroConta;
        public string Titular
        {
            get => _titular;
            set => _titular = value;
        }
        public double Saldo => _saldo;
        public double Limite => _limite;

        public double SaldoTotal => _saldo + _limite;
        public string StatusConta => _saldo < 0 ? "Negativo" : "Positivo";

        public void Depositar(double valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor de depósito inválido.");
                return;
            }
            _saldo += valor;
        }

        public bool Sacar(double valor)
        {
            if (valor <= 0 || valor > SaldoTotal)
            {
                Console.WriteLine("Saque não permitido.");
                return false;
            }
            _saldo -= valor;
            return true;
        }

        public override string ToString()
        {
            return $"Conta: {_numeroConta} | Titular: {_titular} | Saldo: {_saldo:C} | Limite: {_limite:C}";
        }
    }
}