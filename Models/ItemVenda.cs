using System;

namespace CaixaSupermercado
{
    public class ItemVenda
    {
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }
        
        /// <summary>
        /// Calcula o subtotal do item: Preço Unitário × Quantidade
        /// </summary>
        public decimal SubTotal => Produto.Preco * Quantidade;

        public ItemVenda(Produto produto, int quantidade)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));

            Produto = produto;
            Quantidade = quantidade;
        }
    }
}
