using ItemModels;
using Enums;

public class ArmaModel : ItemModel
{
    public float Dano { get; private set; }
    public ArmaModel(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, float dano)
    : base(nome, tipo, raridade, preco, quantidade)
    {
        if (dano < 0)
        {
            throw new ArgumentOutOfRangeException("O dano da arma não deve ser negativo.");
        }
        
        this.Dano = dano;
    }
}