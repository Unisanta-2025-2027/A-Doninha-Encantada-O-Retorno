using System;
using System.Collections.Generic;
using Enums;
using static Util;

namespace Estoques
{
    public class Estoque
    {
        private Dictionary<int, ItemModel> itens = new Dictionary<int, ItemModel>();

        public void AdicionarArma(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, float dano)
        {
            if (tipo is not (TipoItem.Espada or TipoItem.Machado or TipoItem.Martelo or TipoItem.Arco))
            {
                throw new ArgumentException("O tipo inserido não pertence a categoria de armas.");
            }

            ArmaModel arma = new ArmaModel(nome, tipo, raridade, preco, quantidade, dano);
            itens.Add(arma.Id, arma);
        }

        public void AdicionarArmadura(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, int defesa)
        {
            if (tipo is not (TipoItem.Peitoral or TipoItem.Perneira or TipoItem.Capacete or TipoItem.Bota))
            {
                throw new ArgumentException("O tipo inserido não pertence à categoria de armaduras.");
            }

            ArmaduraModel armadura = new ArmaduraModel(nome, tipo, raridade, preco, quantidade, defesa);
            itens.Add(armadura.Id, armadura);
        }

        public void AdicionarPocao(string nome, TipoItem tipo, RaridadeItem raridade, decimal preco, int quantidade, StatusTipo statusAfetado, int quantidadeCura)
        {
            if (tipo is not TipoItem.Pocao)
            {
                throw new ArgumentException("O tipo inserido deve ser do tipo Pocao.");
            }

            PocaoModel pocao = new PocaoModel(nome, tipo, raridade, preco, quantidade, statusAfetado, quantidadeCura);
            itens.Add(pocao.Id, pocao);
        }

        public IReadOnlyCollection<ItemModel> ObterTodosItens()
        {
            return itens.Values.ToList().AsReadOnly();
        }

        public ItemModel BuscarItem(int id)
        {
            if (!itens.TryGetValue(id, out var item))
            {
                throw new KeyNotFoundException("O ID inserido não está cadastrado.");
            }
            return item;
        }

        public void AlterarPrecoItem(int id, decimal preco)
        {
            ItemModel item = BuscarItem(id);
            item.AlterarPreco(preco);
        }

        public void AdicionarQuantidadeItem(int id, int quantidade)
        {
            ItemModel item = BuscarItem(id);
            item.AdicionarQuantidade(quantidade);
        }

        public void RemoverQuantidadeItem(int id, int quantidade)
        {
            ItemModel item = BuscarItem(id);
            item.RemoverQuantidade(quantidade);
        }
    }
}