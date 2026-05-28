using Enums;

namespace Gerenciadores
{
    public class MuralAventureiros
    {
        
        private Dictionary<int, AventureiroModel> _aventureiros = new Dictionary<int, AventureiroModel>();

        public IReadOnlyCollection<AventureiroModel> ObterTodosAventureiros()
        {
            return _aventureiros.Values.ToList().AsReadOnly();
        }

        public void RecrutarAventureiro(string nome, RacaAventureiro raca, ClasseAventureiro classe, int nivel, int vida, int mana)
        {
            var novoAventureiro = new AventureiroModel(nome, raca, classe, nivel, vida, mana);
            _aventureiros.Add(novoAventureiro.Id, novoAventureiro);
        }

        public void DispensarAventureiro(int id)
        {
            if (!_aventureiros.ContainsKey(id))
            {
                throw new KeyNotFoundException("Não é possível dispensar um aventureiro que não está na guilda.");
            }
            
            _aventureiros.Remove(id);
        }

        public AventureiroModel BuscarAventureiro(int id)
        {
            if (!_aventureiros.TryGetValue(id, out var aventureiro))
            {
                throw new KeyNotFoundException("O aventureiro com este ID não foi encontrado na guilda.");
            }
            return aventureiro;
        }

        public void SubirNivelAventureiro(int id)
        {
            AventureiroModel aventureiro = BuscarAventureiro(id);
            aventureiro.SubirDeNivel();
        }

        public void AtualizarStatusAventureiro(int id, int novaVida, int novaMana)
        {
            AventureiroModel aventureiro = BuscarAventureiro(id);
            aventureiro.AtualizarAtributos(novaVida, novaMana);
        }

        public void AlterarNomeAventureiro(int id, string nome)
        {
            AventureiroModel aventureiro = BuscarAventureiro(id);
            aventureiro.AtualizarNome(nome);
        }
    }
}