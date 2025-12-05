using System;
using System.Collections.Generic;
using System.Linq;

namespace CaixaSupermercado
{
    public class Venda
    {
        public DateTime Data { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
        
        /// <summary>
        /// Calcula o total da venda somando todos os subtotais dos itens
        /// Fórmula: Total = Σ (Preço × Quantidade) de cada item
        /// </summary>
        public decimal Total => Itens.Sum(i => i.SubTotal);

        public Venda()
        {
            Data = DateTime.Now;
        }

        public void Limpar()
        {
            Itens.Clear();
            Data = DateTime.Now;
        }

        /// <summary>
        /// Remove um item da venda pelo ID do produto
        /// </summary>
        public bool RemoverItem(int produtoId)
        {
            var item = Itens.FirstOrDefault(i => i.Produto.Id == produtoId);
            if (item != null)
            {
                Itens.Remove(item);
                return true;
            }
            return false;
        }
    }
}
