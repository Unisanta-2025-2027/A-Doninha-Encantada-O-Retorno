public class MissaoModel
{
    private static int _contadorId = 0;
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Nivel { get; private set; } // Vamos considerar os seguintes niveis: S, A, B, C e D

    public MissaoModel(string nome, string nivel)
    {
        this.Id = ++_contadorId;
        this.Nome = nome;
        this.Nivel = nivel;
    }
}