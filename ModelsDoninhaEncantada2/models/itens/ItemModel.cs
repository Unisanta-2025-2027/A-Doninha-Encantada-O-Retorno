using Enums;

namespace ItemModels
{
    public abstract class ItemModel
    {
        private static int _contadorId = 0;
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public TipoItem Tipo { get; protected set; }
        public RaridadeItem Raridade { get; private set; }
        public decimal Preco { get; private set; }
        public int Quantidade { get; private set; }

        public ItemModel(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do item não deve ser vazio.");
            }
            if (preco < 0)
            {
                throw new ArgumentOutOfRangeException("O preço inicial não deve ser negativo.");
            }
            if (quantidade < 0)
            {
                throw new ArgumentOutOfRangeException("A quantidade inicial não deve ser negativa.");
            }

            this.Id = ++_contadorId;
            this.Nome = nome;
            this.Tipo = tipo;
            this.Raridade = raridade;
            this.Preco = preco;
            this.Quantidade = quantidade;
        }

        public void AlterarPreco(decimal novoPreco)
        {
            if (novoPreco < 0)
            {
                throw new ArgumentOutOfRangeException("O Preço deve ser positivo");
            }
            Preco = novoPreco;
        }

        public void AdicionarQuantidade(int quantidade)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("A quantidade adicionada deve ser positiva");
            }
            Quantidade += quantidade;
        }

        public void RemoverQuantidade(int quantidade)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("A quantidade removida deve ser positiva");
            }
            if (Quantidade < quantidade)
            {
                throw new ArgumentException($"A quantidade a ser removida não deve ser maior que quantidade atual. Quantidade Atual: {Quantidade}.");
            }
            Quantidade -= quantidade;
        }
    }
}