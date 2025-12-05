using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CaixaSupermercado
{
    public class ProductForm : Form
    {
        private readonly GerenciadorEstoque _estoque;
        private DataGridView dgv;
        private TextBox txtNome, txtPreco, txtEstoque, txtSearch;
        private Button btnAdicionar, btnAtualizar, btnRemover, btnBuscar;

        public ProductForm(GerenciadorEstoque estoque)
        {
            _estoque = estoque ?? throw new ArgumentNullException(nameof(estoque));
            InitializeComponent();
            CarregarGrid();
        }

        private void InitializeComponent()
        {
            Text = "Cadastro / Gestão de Produtos";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            dgv = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(740, 300),
                ReadOnly = true,
                AutoGenerateColumns = false
            };
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nome", DataPropertyName = "Nome", Width = 360 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Preço (R$)", DataPropertyName = "Preco", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estoque", DataPropertyName = "Estoque", Width = 120 });
            Controls.Add(dgv);

            var lblNome = new Label { Text = "Nome:", Location = new Point(20, 20), AutoSize = true };
            txtNome = new TextBox { Location = new Point(80, 16), Size = new Size(300, 26) };
            Controls.Add(lblNome); Controls.Add(txtNome);

            var lblPreco = new Label { Text = "Preço:", Location = new Point(400, 20), AutoSize = true };
            txtPreco = new TextBox { Location = new Point(460, 16), Size = new Size(120, 26) };
            Controls.Add(lblPreco); Controls.Add(txtPreco);

            var lblEst = new Label { Text = "Estoque:", Location = new Point(600, 20), AutoSize = true };
            txtEstoque = new TextBox { Location = new Point(660, 16), Size = new Size(100, 26) };
            Controls.Add(lblEst); Controls.Add(txtEstoque);

            btnAdicionar = CriarBotao("Adicionar", 20, 60);
            btnAdicionar.Click += BtnAdicionar_Click;
            Controls.Add(btnAdicionar);

            btnAtualizar = CriarBotao("Atualizar Selecionado", 140, 60);
            btnAtualizar.Click += BtnAtualizar_Click;
            Controls.Add(btnAtualizar);

            btnRemover = CriarBotao("Remover Selecionado", 340, 60);
            btnRemover.Click += BtnRemover_Click;
            Controls.Add(btnRemover);

            txtSearch = new TextBox { Location = new Point(20, 110), Size = new Size(520, 26) };
            Controls.Add(txtSearch);

            btnBuscar = CriarBotao("Buscar", 560, 105);
            btnBuscar.Size = new Size(200, 34);
            btnBuscar.Click += (s, e) => CarregarGrid(txtSearch.Text);
            Controls.Add(btnBuscar);

            dgv.DoubleClick += (s, e) => CarregarSelecionadoNoFormulario();
        }

        private Button CriarBotao(string texto, int x, int y)
        {
            var b = new Button();
            b.Text = texto;
            b.Font = new Font("Segoe UI", 9);
            b.Size = new Size(180, 34);
            b.Location = new Point(x, y);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(39, 174, 96);
            b.ForeColor = Color.White;
            return b;
        }

        /// <summary>
        /// Tenta fazer parse do preço considerando cultura brasileira e invariante
        /// </summary>
        private bool TentarParsePreco(string texto, out decimal preco)
        {
            preco = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;

            // Tenta com cultura brasileira (vírgula como decimal)
            if (decimal.TryParse(texto, NumberStyles.Number, new CultureInfo("pt-BR"), out preco))
                return true;

            // Tenta com cultura invariante (ponto como decimal)
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out preco))
                return true;

            return false;
        }

        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            // Validar nome
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Nome do produto não pode ser vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            // Validar preço
            if (!TentarParsePreco(txtPreco.Text, out var preco))
            {
                MessageBox.Show("Preço inválido. Use formato numérico (ex: 10,50 ou 10.50).", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                txtPreco.SelectAll();
                return;
            }

            if (preco < 0)
            {
                MessageBox.Show("Preço não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                txtPreco.SelectAll();
                return;
            }

            // Validar estoque
            if (!int.TryParse(txtEstoque.Text, out var est))
            {
                MessageBox.Show("Estoque inválido. Use um número inteiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstoque.Focus();
                txtEstoque.SelectAll();
                return;
            }

            if (est < 0)
            {
                MessageBox.Show("Estoque não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstoque.Focus();
                txtEstoque.SelectAll();
                return;
            }

            try
            {
                _estoque.Adicionar(txtNome.Text.Trim(), preco, est);
                LimparCampos();
                CarregarGrid();
                MessageBox.Show("Produto adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um produto na tabela primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = (int)dgv.SelectedRows[0].Cells[0].Value;

            // Validar nome
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Nome do produto não pode ser vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            // Validar preço
            if (!TentarParsePreco(txtPreco.Text, out var preco))
            {
                MessageBox.Show("Preço inválido. Use formato numérico (ex: 10,50 ou 10.50).", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                txtPreco.SelectAll();
                return;
            }

            if (preco < 0)
            {
                MessageBox.Show("Preço não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                txtPreco.SelectAll();
                return;
            }

            // Validar estoque
            if (!int.TryParse(txtEstoque.Text, out var est))
            {
                MessageBox.Show("Estoque inválido. Use um número inteiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstoque.Focus();
                txtEstoque.SelectAll();
                return;
            }

            if (est < 0)
            {
                MessageBox.Show("Estoque não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstoque.Focus();
                txtEstoque.SelectAll();
                return;
            }

            try
            {
                var novo = new Produto(id, txtNome.Text.Trim(), preco, est);
                var ok = _estoque.Atualizar(novo);
                if (!ok)
                {
                    MessageBox.Show("Atualização falhou. Produto não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um produto na tabela primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = (int)dgv.SelectedRows[0].Cells[0].Value;
            var resp = MessageBox.Show("Remover produto selecionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                _estoque.Remover(id);
                LimparCampos();
                CarregarGrid();
            }
        }

        private void CarregarGrid(string filtro = null)
        {
            var list = _estoque.Buscar(filtro)
                .Select(p => new { p.Id, p.Nome, Preco = p.Preco.ToString("F2", new CultureInfo("pt-BR")), p.Estoque })
                .ToList();
            dgv.DataSource = list;
        }

        private void CarregarSelecionadoNoFormulario()
        {
            if (dgv.SelectedRows.Count == 0) return;
            var id = (int)dgv.SelectedRows[0].Cells[0].Value;
            var p = _estoque.ObterPorId(id);
            if (p == null) return;
            txtNome.Text = p.Nome;
            txtPreco.Text = p.Preco.ToString("F2", new CultureInfo("pt-BR"));
            txtEstoque.Text = p.Estoque.ToString();
        }

        private void LimparCampos()
        {
            txtNome.Text = txtPreco.Text = txtEstoque.Text = string.Empty;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dgv?.Dispose();
                txtNome?.Dispose();
                txtPreco?.Dispose();
                txtEstoque?.Dispose();
                txtSearch?.Dispose();
                btnAdicionar?.Dispose();
                btnAtualizar?.Dispose();
                btnRemover?.Dispose();
                btnBuscar?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
