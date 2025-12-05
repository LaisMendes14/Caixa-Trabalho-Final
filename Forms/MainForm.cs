using System;
using System.Drawing;
using System.Windows.Forms;

namespace CaixaSupermercado
{
    public class MainForm : Form
    {
        private readonly GerenciadorEstoque _estoque;
        private Button btnProdutos;
        private Button btnEstoque;
        private Button btnPDV;

        public MainForm(GerenciadorEstoque estoque)
        {
            _estoque = estoque ?? throw new ArgumentNullException(nameof(estoque));
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Caixa Supermercado - Menu";
            Size = new Size(500, 320);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Sistema de Caixa",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(lblTitle);

            btnPDV = CriarBotao("PDV - Registrar Venda", 30, 80);
            btnPDV.Click += (s, e) => { new PDVForm(_estoque).ShowDialog(); };
            Controls.Add(btnPDV);

            btnProdutos = CriarBotao("Cadastro / Gestão de Produtos", 30, 140);
            btnProdutos.Click += (s, e) => { new ProductForm(_estoque).ShowDialog(); };
            Controls.Add(btnProdutos);

            btnEstoque = CriarBotao("Visualizar Estoque", 30, 200);
            btnEstoque.Click += (s, e) => { new StockForm(_estoque).ShowDialog(); };
            Controls.Add(btnEstoque);
        }

        private Button CriarBotao(string texto, int x, int y)
        {
            var b = new Button();
            b.Text = texto;
            b.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            b.Size = new Size(380, 44);
            b.Location = new Point(x, y);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(46, 204, 113);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Padding = new Padding(6);
            b.Margin = new Padding(6);
            return b;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                btnProdutos?.Dispose();
                btnEstoque?.Dispose();
                btnPDV?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
