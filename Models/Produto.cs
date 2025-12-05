using System;

namespace CaixaSupermercado
{
    public class Produto
    {
        private static int _nextId = 1;
        private static readonly object _lock = new object();

        public int Id { get; private set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public Produto(string nome, decimal preco, int estoque)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto não pode ser vazio.", nameof(nome));
            if (preco < 0)
                throw new ArgumentException("Preço não pode ser negativo.", nameof(preco));
            if (estoque < 0)
                throw new ArgumentException("Estoque não pode ser negativo.", nameof(estoque));

            lock (_lock)
            {
                Id = _nextId++;
            }
            Nome = nome.Trim();
            Preco = preco;
            Estoque = estoque;
        }

        public Produto(int id, string nome, decimal preco, int estoque)
        {
            if (id <= 0)
                throw new ArgumentException("ID deve ser maior que zero.", nameof(id));
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto não pode ser vazio.", nameof(nome));
            if (preco < 0)
                throw new ArgumentException("Preço não pode ser negativo.", nameof(preco));
            if (estoque < 0)
                throw new ArgumentException("Estoque não pode ser negativo.", nameof(estoque));

            Id = id;
            Nome = nome.Trim();
            Preco = preco;
            Estoque = estoque;

            // Atualiza o próximo ID para evitar duplicatas
            lock (_lock)
            {
                if (id >= _nextId)
                    _nextId = id + 1;
            }
        }

        public override string ToString()
        {
            return $"[{Id}] {Nome} - R$ {Preco:F2} (qty: {Estoque})";
        }
    }
}
