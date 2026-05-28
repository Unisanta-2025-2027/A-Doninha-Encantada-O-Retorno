using Enums;

namespace Gerenciadores
{
    public class MuralMissoes
    {
        private Dictionary<int, MissaoModel> _missoes = new Dictionary<int, MissaoModel>();

        public void PublicarMissao(string nome, RankMissao rank)
        {
            var novaMissao = new MissaoModel(nome, rank);
            _missoes.Add(novaMissao.Id, novaMissao);
        }

        public IReadOnlyCollection<MissaoModel> ObterTodasMissoes()
        {
            return _missoes.Values.ToList().AsReadOnly();
        }

        public IReadOnlyCollection<MissaoModel> FiltrarPorRank(RankMissao rank)
        {
            return _missoes.Values.Where(m => m.Rank == rank).ToList().AsReadOnly();
        }

        public MissaoModel BuscarMissao(int id)
        {
            if (!_missoes.TryGetValue(id, out var missao))
            {
                throw new KeyNotFoundException("O Contrato com este ID não foi encontrado no mural.");
            }
            return missao;
        }

        public void AceitarContrato(int idMissao)
        {
            var missao = BuscarMissao(idMissao);
            missao.Iniciar();
        }

        public void FinalizarContrato(int idMissao)
        {
            var missao = BuscarMissao(idMissao);
            missao.Concluir();
        }

        public void RemoverMissao(int idMissao)
        {
            if (!_missoes.ContainsKey(idMissao))
            {
                throw new KeyNotFoundException("O Contrato não existe.");
            }
            _missoes.Remove(idMissao);
        }
    }
}