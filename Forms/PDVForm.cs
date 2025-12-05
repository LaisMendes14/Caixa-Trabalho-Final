using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CaixaSupermercado
{
    public class PDVForm : Form
    {
        private readonly GerenciadorEstoque _estoque;
        private TextBox txtBusca, txtQuantidade;
        private Button btnBuscar, btnAdicionar, btnRemover, btnFinalizar;
        private ListBox lstResultados;
        private ListBox lstCarrinho;
        private Label lblTotal;
        private Venda venda;

        public PDVForm(GerenciadorEstoque estoque)
        {
            _estoque = estoque ?? throw new ArgumentNullException(nameof(estoque));
            venda = new Venda();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "PDV - Registrar Venda";
            Size = new Size(900, 580);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblBusca = new Label
            {
                Text = "Buscar produto (nome ou id):",
                Location = new Point(20, 20),
                AutoSize = true
            };
            Controls.Add(lblBusca);

            txtBusca = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(420, 26)
            };
            Controls.Add(txtBusca);

            btnBuscar = CriarBotao("Buscar", 460, 48);
            btnBuscar.Click += BtnBuscar_Click;
            Controls.Add(btnBuscar);

            var lblQtd = new Label
            {
                Text = "Quantidade:",
                Location = new Point(20, 90),
                AutoSize = true
            };
            Controls.Add(lblQtd);

            txtQuantidade = new TextBox
            {
                Location = new Point(100, 86),
                Size = new Size(80, 26),
                Text = "1"
            };
            txtQuantidade.Enter += (s, e) => txtQuantidade.SelectAll();
            txtQuantidade.Click += (s, e) => txtQuantidade.SelectAll();
            txtQuantidade.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            Controls.Add(txtQuantidade);

            btnAdicionar = CriarBotao("Adicionar ao Carrinho", 200, 84);
            btnAdicionar.Click += BtnAdicionar_Click;
            Controls.Add(btnAdicionar);

            var lblResultados = new Label
            {
                Text = "Resultados da busca:",
                Location = new Point(20, 130),
                AutoSize = true
            };
            Controls.Add(lblResultados);

            lstResultados = new ListBox
            {
                Location = new Point(20, 160),
                Size = new Size(400, 260)
            };
            Controls.Add(lstResultados);

            var lblCarrinho = new Label
            {
                Text = "Carrinho:",
                Location = new Point(440, 130),
                AutoSize = true
            };
            Controls.Add(lblCarrinho);

            lstCarrinho = new ListBox
            {
                Location = new Point(440, 160),
                Size = new Size(420, 260)
            };
            Controls.Add(lstCarrinho);

            lblTotal = new Label
            {
                Text = "Total: R$ 0,00",
                Location = new Point(440, 430),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };
            Controls.Add(lblTotal);

            // Botão para remover item do carrinho
            btnRemover = CriarBotao("Remover do Carrinho", 440, 470);
            btnRemover.BackColor = Color.FromArgb(231, 76, 60);
            btnRemover.Click += BtnRemover_Click;
            Controls.Add(btnRemover);

            btnFinalizar = CriarBotao("Finalizar Venda", 700, 470);
            btnFinalizar.Click += BtnFinalizar_Click;
            Controls.Add(btnFinalizar);
        }

        private Button CriarBotao(string texto, int x, int y)
        {
            var b = new Button();
            b.Text = texto;
            b.Font = new Font("Segoe UI", 9);
            b.Size = new Size(160, 34);
            b.Location = new Point(x, y);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(39, 174, 96);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            return b;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            var texto = txtBusca.Text.Trim();
            var encontrados = _estoque.Buscar(texto).ToList();
            lstResultados.Items.Clear();

            if (!encontrados.Any())
            {
                MessageBox.Show("Nenhum produto encontrado.", "Busca", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var p in encontrados)
            {
                // Calcula estoque disponível (estoque real - quantidade já no carrinho)
                var qtdNoCarrinho = ObterQuantidadeNoCarrinho(p.Id);
                var disponivel = p.Estoque - qtdNoCarrinho;
                lstResultados.Items.Add($"[{p.Id}] {p.Nome} - R$ {p.Preco.ToString("F2", new CultureInfo("pt-BR"))} (Disponível: {disponivel})");
            }
        }

        private Produto ObterProdutoSelecionado()
        {
            if (lstResultados.SelectedItem != null)
            {
                var texto = lstResultados.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(texto))
                {
                    var ini = texto.IndexOf('[');
                    var fim = texto.IndexOf(']');
                    if (ini >= 0 && fim > ini)
                    {
                        var idStr = texto.Substring(ini + 1, fim - ini - 1);
                        if (int.TryParse(idStr, out var id))
                            return _estoque.ObterPorId(id);
                    }
                }
            }

            if (int.TryParse(txtBusca.Text, out var idBusca))
                return _estoque.ObterPorId(idBusca);

            return _estoque.Buscar(txtBusca.Text).FirstOrDefault();
        }

        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            var produto = ObterProdutoSelecionado();
            if (produto == null)
            {
                MessageBox.Show("Produto não encontrado. Busque e selecione um produto primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantidade.Text) ||
                !int.TryParse(txtQuantidade.Text, out var qtd) ||
                qtd <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida (inteiro > 0).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantidade.Focus();
                txtQuantidade.SelectAll();
                return;
            }

            // Verifica se o item já existe no carrinho
            var existente = venda.Itens.FirstOrDefault(i => i.Produto.Id == produto.Id);
            
            // Calcula a quantidade total que teremos após adicionar
            int qtdAtualNoCarrinho = existente?.Quantidade ?? 0;
            int novaQuantidadeTotal = qtdAtualNoCarrinho + qtd;

            // Verifica se a quantidade total não excede o estoque
            if (novaQuantidadeTotal > produto.Estoque)
            {
                MessageBox.Show(
                    $"Estoque insuficiente!\n\n" +
                    $"Estoque disponível: {produto.Estoque}\n" +
                    $"Já no carrinho: {qtdAtualNoCarrinho}\n" +
                    $"Tentando adicionar: {qtd}\n" +
                    $"Máximo que pode adicionar: {produto.Estoque - qtdAtualNoCarrinho}",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existente != null)
            {
                // SOMA a quantidade ao item existente (comportamento típico de PDV)
                existente.Quantidade = novaQuantidadeTotal;
            }
            else
            {
                // Novo item
                venda.Itens.Add(new ItemVenda(produto, qtd));
            }

            AtualizarCarrinhoUI();
            AtualizarResultadosBusca();
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (lstCarrinho.SelectedItem == null)
            {
                MessageBox.Show("Selecione um item no carrinho para remover.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var index = lstCarrinho.SelectedIndex;
            if (index >= 0 && index < venda.Itens.Count)
            {
                var item = venda.Itens[index];
                var resp = MessageBox.Show($"Remover '{item.Produto.Nome}' do carrinho?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp == DialogResult.Yes)
                {
                    venda.Itens.RemoveAt(index);
                    AtualizarCarrinhoUI();
                    AtualizarResultadosBusca();
                }
            }
        }

        private void AtualizarResultadosBusca()
        {
            // Atualiza a lista de resultados para mostrar estoque disponível correto
            if (!string.IsNullOrWhiteSpace(txtBusca.Text))
            {
                BtnBuscar_Click(this, EventArgs.Empty);
            }
        }
        
        /// <summary>
        /// Obtém a quantidade de um produto já no carrinho
        /// </summary>
        private int ObterQuantidadeNoCarrinho(int produtoId)
        {
            var item = venda.Itens.FirstOrDefault(i => i.Produto.Id == produtoId);
            return item?.Quantidade ?? 0;
        }

        private void AtualizarCarrinhoUI()
        {
            lstCarrinho.Items.Clear();
            foreach (var item in venda.Itens)
            {
                // SubTotal é calculado automaticamente: Produto.Preco * Quantidade
                lstCarrinho.Items.Add($"{item.Produto.Nome} x{item.Quantidade} - R$ {item.SubTotal.ToString("F2", new CultureInfo("pt-BR"))}");
            }
            // Total é calculado automaticamente: soma de todos os SubTotais
            lblTotal.Text = $"Total: R$ {venda.Total.ToString("F2", new CultureInfo("pt-BR"))}";
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (!venda.Itens.Any())
            {
                MessageBox.Show("Carrinho vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validação final de estoque antes de finalizar
            foreach (var item in venda.Itens)
            {
                var produtoAtual = _estoque.ObterPorId(item.Produto.Id);
                if (produtoAtual == null)
                {
                    MessageBox.Show($"Produto '{item.Produto.Nome}' não encontrado no estoque.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (produtoAtual.Estoque < item.Quantidade)
                {
                    MessageBox.Show($"Estoque insuficiente para '{item.Produto.Nome}'. Disponível: {produtoAtual.Estoque}, Solicitado: {item.Quantidade}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Baixa o estoque de todos os itens
            foreach (var item in venda.Itens)
            {
                var ok = _estoque.BaixarEstoque(item.Produto.Id, item.Quantidade);
                if (!ok)
                {
                    MessageBox.Show($"Falha ao dar baixa do produto {item.Produto.Nome}. Verifique estoque.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show($"Venda finalizada com sucesso!\n\nTotal: R$ {venda.Total.ToString("F2", new CultureInfo("pt-BR"))}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            venda.Limpar();
            lstCarrinho.Items.Clear();
            lstResultados.Items.Clear();
            lblTotal.Text = "Total: R$ 0,00";
            txtQuantidade.Text = "1";
            txtBusca.Text = string.Empty;
            txtBusca.Focus();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                txtBusca?.Dispose();
                txtQuantidade?.Dispose();
                btnBuscar?.Dispose();
                btnAdicionar?.Dispose();
                btnRemover?.Dispose();
                btnFinalizar?.Dispose();
                lstResultados?.Dispose();
                lstCarrinho?.Dispose();
                lblTotal?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}