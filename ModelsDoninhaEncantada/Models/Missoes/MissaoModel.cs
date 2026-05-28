using Enums;

public class MissaoModel
{
    private static int _contadorId = 0;
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public RankMissao Rank { get; private set; }
    public StatusMissao Status { get; private set; }

    public MissaoModel(string nome, RankMissao rank)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("A missão precisa de um nome válido.");
        }

        this.Id = ++_contadorId;
        this.Nome = nome;
        this.Rank = rank;
        this.Status = StatusMissao.Disponivel;
    }

    public void Iniciar()
    {
        if (Status != StatusMissao.Disponivel)
            throw new InvalidOperationException("Apenas missões disponíveis podem ser iniciadas.");

        Status = StatusMissao.EmAndamento;
    }

    public void Concluir()
    {
        if (Status != StatusMissao.EmAndamento)
            throw new InvalidOperationException("A missão precisa estar em andamento para ser concluída.");

        Status = StatusMissao.Concluida;
    }

    public void Cancelar()
    {
        if (Status == StatusMissao.Concluida)
            throw new InvalidOperationException("Uma missão já concluída não pode ser cancelada.");

        Status = StatusMissao.Cancelada;
    }   
}