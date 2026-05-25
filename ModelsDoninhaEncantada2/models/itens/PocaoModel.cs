using ItemModels;
using Enums;

public class PocaoModel : ItemModel
{
    public int QuantidadeCura { get; private set; }
    public StatusTipo StatusAfetado { get; private set; } // Vida e Mana

    public PocaoModel(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, StatusTipo statusAfetado, int quantidadeCura)
        : base(nome, tipo, raridade, preco, quantidade)
    {
        if (quantidadeCura <= 0)
        {
            throw new ArgumentOutOfRangeException("A quantidade de cura deve ser maior que zero.");
        }

        this.QuantidadeCura = quantidadeCura;
        this.StatusAfetado = statusAfetado;
    }
}