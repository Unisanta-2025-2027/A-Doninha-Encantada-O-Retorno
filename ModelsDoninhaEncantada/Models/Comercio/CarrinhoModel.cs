public class ItemCarrinho
{
    public required ItemModel Item { get; set; }
    public int QuantidadeDesejada { get; set; }
    public decimal Subtotal => Item.Preco * QuantidadeDesejada;
}

public class CarrinhoModel
{
    private List<ItemCarrinho> _itens = new List<ItemCarrinho>();

    public IReadOnlyCollection<ItemCarrinho> Itens => _itens.AsReadOnly();

    public void AdicionarAoCarrinho(ItemModel item, int quantidade)
    {
        if (quantidade <= 0)
        {
            throw new ArgumentException("Quantidade inválida.");
        }

        var itemExistente = _itens.FirstOrDefault(i => i.Item.Id == item.Id);
        
        int quantidadeJaNoCarrinho = itemExistente != null ? itemExistente.QuantidadeDesejada : 0;
        int quantidadeTotalDesejada = quantidadeJaNoCarrinho + quantidade;

        if (item.Quantidade < quantidadeTotalDesejada)
        {
            throw new InvalidOperationException($"Estoque insuficiente. Você só possui {item.Quantidade} unidades de {item.Nome}.");
        }

        if (itemExistente != null)
        {
            itemExistente.QuantidadeDesejada += quantidade;
        }
        else
        {
            _itens.Add(new ItemCarrinho { Item = item, QuantidadeDesejada = quantidade });
        }
    }

    public void RemoverDoCarrinho(int idItem, int quantidadeParaRemover)
    {
        if (quantidadeParaRemover <= 0)
        {
            throw new ArgumentException("Quantidade para remover inválida");
        }

        var itemExistente = _itens.FirstOrDefault(i => i.Item.Id == idItem);

        if (itemExistente == null)
        {
            throw new Exception("O item não está mais no carrinho.");
        }
        ;

        if (itemExistente.QuantidadeDesejada <= quantidadeParaRemover)
        {
            _itens.Remove(itemExistente);
        }
        else
        {
            itemExistente.QuantidadeDesejada -= quantidadeParaRemover;
        }
    }

    public decimal CalcularTotal()
    {
        return _itens.Sum(i => i.Subtotal);
    }

    public void LimparCarrinho()
    {
        _itens.Clear();
    }
}