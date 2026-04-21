namespace EX02_Cofre
{
    public class Cofre
    {
        private string _dono;
        private string _senha;
        private bool _estaAberto;
        private int _tentativasErradas;
        private bool _bloqueado;

        public Cofre(string dono, string senha)
        {
            _dono = dono;
            _senha = senha;
            _estaAberto = false;
            _tentativasErradas = 0;
            _bloqueado = false;
        }

        public bool EstaAberto => _estaAberto;
        public string Dono => _dono;
        public int TentativasErradas => _tentativasErradas;

        public string Abrir(string senhaInformada)
        {
            if (_bloqueado)
                return "Cofre bloqueado! Muitas tentativas erradas.";

            if (senhaInformada == _senha)
            {
                _estaAberto = true;
                _tentativasErradas = 0;
                return "Cofre aberto com sucesso!";
            }
            else
            {
                _tentativasErradas++;
                if (_tentativasErradas >= 3)
                {
                    _bloqueado = true;
                    return "Senha errada. Cofre BLOQUEADO!";
                }
                return $"Senha errada. Tentativas: {_tentativasErradas}/3";
            }
        }

        public void Fechar()
        {
            _estaAberto = false;
        }

        public string AlterarSenha(string senhaAntiga, string novaSenha)
        {
            if (!_estaAberto)
                return "O cofre precisa estar aberto para alterar a senha.";
            if (senhaAntiga != _senha)
                return "Senha antiga incorreta.";

            _senha = novaSenha;
            return "Senha alterada com sucesso!";
        }

        public string Reset()
        {
            _tentativasErradas = 0;
            _bloqueado = false;
            return "Cofre desbloqueado.";
        }

        public override string ToString()
        {
            string estado = _estaAberto ? "Aberto" : "Fechado";
            return $"Cofre de {_dono} - {estado} - Tentativas erradas: {_tentativasErradas}";
        }
    }
}