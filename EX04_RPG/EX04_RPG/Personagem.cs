using System;

namespace EX04_RPG
{
    public class Personagem
    {
        private string _nome;
        private string _classe;
        private int _nivel;
        private int _vidaAtual;
        private int _vidaMaxima;

        public Personagem(string nome, string classe)
        {
            _nome = nome;
            _classe = classe;
            _nivel = 1;
            _vidaMaxima = classe == "Guerreiro" ? 150 : 80;
            _vidaAtual = _vidaMaxima;
        }

        public string Nome => _nome;
        public string Classe => _classe;
        public int Nivel => _nivel;
        public int VidaAtual => _vidaAtual;
        public int VidaMaxima => _vidaMaxima;
        public bool EstaMorto => _vidaAtual <= 0;

        public void ReceberDano(int pontos)
        {
            _vidaAtual -= pontos;
            if (_vidaAtual < 0) _vidaAtual = 0;
        }

        public void Curar(int pontos)
        {
            if (EstaMorto)
            {
                Console.WriteLine($"{_nome} está morto e não pode ser curado.");
                return;
            }
            _vidaAtual += pontos;
            if (_vidaAtual > _vidaMaxima) _vidaAtual = _vidaMaxima;
        }

        public void SubirNivel()
        {
            if (EstaMorto)
            {
                Console.WriteLine($"{_nome} está morto e não pode subir de nível.");
                return;
            }
            _nivel++;
            _vidaMaxima = (int)(_vidaMaxima * 1.10);
            _vidaAtual = _vidaMaxima;
        }

        public void Ressuscitar()
        {
            _vidaAtual = _vidaMaxima;
            Console.WriteLine($"{_nome} foi ressuscitado!");
        }

        public override string ToString()
        {
            return $"{_nome} ({_classe}) - Lvl {_nivel} - HP: {_vidaAtual}/{_vidaMaxima}";
        }
    }
}