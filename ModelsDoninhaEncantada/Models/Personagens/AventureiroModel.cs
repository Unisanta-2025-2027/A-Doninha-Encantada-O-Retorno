public class AventureiroModel
{
    private static int _contadorId = 0;
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Classe { get; private set; }
    public int Nivel { get; private set; }
    public int Vida { get; private set; }
    public int Mana { get; private set; }

    public AventureiroModel(string nome, string classe, int nivel, int vida, int mana)
    {
        this.Id = ++_contadorId;
        this.Nome = nome;
        this.Classe = classe;
        this.Nivel = nivel;
        this.Vida = vida;
        this.Mana = mana;
    }
}