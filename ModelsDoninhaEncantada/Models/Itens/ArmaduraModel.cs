using ItemModels;
using Enums;

public class ArmaduraModel : ItemModel
{
    public int Defesa { get; private set; }

    public ArmaduraModel(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, int defesa) 
        : base(nome, tipo, raridade, preco, quantidade)
    {
        if (defesa < 0)
        {
            throw new ArgumentOutOfRangeException("A defesa da armadura não deve ser negativa.");
        }
        
        this.Defesa = defesa;
    }
}