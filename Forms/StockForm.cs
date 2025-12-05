using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CaixaSupermercado
{
    public class StockForm : Form
    {
        private readonly GerenciadorEstoque _estoque;
        private DataGridView dgv;

        public StockForm(GerenciadorEstoque estoque)
        {
            _estoque = estoque ?? throw new ArgumentNullException(nameof(estoque));
            InitializeComponent();
            CarregarGrid();
        }

        private void InitializeComponent()
        {
            Text = "Visualizar Estoque";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            dgv = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(740, 420),
                ReadOnly = true,
                AutoGenerateColumns = false
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nome", DataPropertyName = "Nome", Width = 360 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Preço (R$)", DataPropertyName = "Preco", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estoque", DataPropertyName = "Estoque", Width = 120 });
            Controls.Add(dgv);
        }

        private void CarregarGrid()
        {
            var list = _estoque.Produtos
                .Select(p => new { p.Id, p.Nome, Preco = p.Preco.ToString("F2", new CultureInfo("pt-BR")), p.Estoque })
                .ToList();
            dgv.DataSource = list;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dgv?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
