using System;
using System.Collections.Generic;
using System.Linq;

namespace CaixaSupermercado
{
    public class GerenciadorEstoque
    {
        private readonly List<Produto> _produtos = new List<Produto>();

        public IEnumerable<Produto> Produtos => _produtos;

        public Produto Adicionar(Produto p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            _produtos.Add(p);
            return p;
        }

        public Produto Adicionar(string nome, decimal preco, int estoque)
        {
            var p = new Produto(nome, preco, estoque);
            return Adicionar(p);
        }

        public Produto ObterPorId(int id)
        {
            return _produtos.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Produto> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return _produtos;
            texto = texto.ToLowerInvariant();
            return _produtos.Where(p =>
                p.Nome.ToLowerInvariant().Contains(texto) ||
                p.Id.ToString() == texto);
        }

        public bool Atualizar(Produto novo)
        {
            var existente = ObterPorId(novo.Id);
            if (existente == null) return false;
            existente.Nome = novo.Nome;
            existente.Preco = novo.Preco;
            existente.Estoque = novo.Estoque;
            return true;
        }

        public bool Remover(int id)
        {
            var p = ObterPorId(id);
            if (p == null) return false;
            _produtos.Remove(p);
            return true;
        }

        public bool BaixarEstoque(int produtoId, int quantidade)
        {
            var p = ObterPorId(produtoId);
            if (p == null) return false;
            if (quantidade <= 0) return false;
            if (p.Estoque < quantidade) return false;
            p.Estoque -= quantidade;
            return true;
        }
    }
}
