using Enums;

public class AventureiroModel
{
    private static int _contadorId = 0;
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public RacaAventureiro Raca { get; private set; }
    public ClasseAventureiro Classe { get; private set; }
    public int Nivel { get; private set; }
    public int Vida { get; private set; }
    public int Mana { get; private set; }
    public string Iniciais
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Nome)) return "";
            return Nome.Length >= 2 ? Nome.Substring(0, 2).ToUpper() : Nome.ToUpper();
        }
    }

    public AventureiroModel(string nome, RacaAventureiro raca, ClasseAventureiro classe, int nivel, int vida, int mana)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do aventureiro não pode ser vazio.");
        }
        if (nivel <= 0)
        {
            throw new ArgumentOutOfRangeException("O nível do aventureiro deve ser maior que zero.");
        }
        if (vida <= 0)
        {
            throw new ArgumentOutOfRangeException("Um aventureiro precisa ter vida maior que zero para ser recrutado.");
        }
        if (mana < 0)
        {
            throw new ArgumentOutOfRangeException("A mana não pode ser negativa.");
        }

        this.Id = ++_contadorId;
        this.Nome = nome;
        this.Raca = raca;
        this.Classe = classe;
        this.Nivel = nivel;
        this.Vida = vida;
        this.Mana = mana;
    }

    public void SubirDeNivel()
    {
        Nivel++;
    }

    public void AtualizarAtributos(int novaVida, int novaMana)
    {
        if (novaVida <= 0) throw new ArgumentOutOfRangeException("A vida deve ser maior que zero.");
        if (novaMana < 0) throw new ArgumentOutOfRangeException("A mana não pode ser negativa.");
        
        Vida = novaVida;
        Mana = novaMana;
    }

    public void AtualizarNome(string novoNome)
    {
        if (novoNome == null || novoNome == "") throw new ArgumentOutOfRangeException("A mana não pode ser negativa.");

        Nome = novoNome;
    }
}