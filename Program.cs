using System;
using System.Windows.Forms;

namespace CaixaSupermercado
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var estoque = new GerenciadorEstoque();

            estoque.Adicionar(new Produto("Maçã", 1.50m, 50));
            estoque.Adicionar(new Produto("Leite 1L", 4.20m, 30));
            estoque.Adicionar(new Produto("Pão Francês (un)", 0.50m, 200));
            estoque.Adicionar(new Produto("Limão", 2.00m, 500));

            Application.Run(new MainForm(estoque));
        }
    }
}
