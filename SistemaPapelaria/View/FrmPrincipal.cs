using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmPrincipal : Form
    {
        private Usuario _usuarioLogado;
        private Label lblAlertaEstoque = new Label();
        private Label lblTotalProdutos = new Label();
        private Label lblTotalClientes = new Label();

        public FrmPrincipal(Usuario usuario)
        {
            _usuarioLogado = usuario;
            this.Text = $"Sistema Gerenciador de Papelaria - Usuário: {usuario.Nome} ({usuario.Cargo})";
            this.Size = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Barra Lateral de Menu
            Panel pnlMenu = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Color.FromArgb(28, 37, 54) };
            Label lblLogo = new Label { Text = "PAPELARIA\nGESTÃO", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleCenter };
            pnlMenu.Controls.Add(lblLogo);

            AdicionarBotaoMenu(pnlMenu, "📊  Atualizar Dashboard", (s, e) => AtualizarIndicadores());
            AdicionarBotaoMenu(pnlMenu, "📈  Relatório de Vendas", (s, e) => new FrmRelatorioVendas().ShowDialog());
            AdicionarBotaoMenu(pnlMenu, "📦  Controle de Estoque", (s, e) => { new FrmEstoque().ShowDialog(); AtualizarIndicadores(); });
            AdicionarBotaoMenu(pnlMenu, "👤  Usuários", (s, e) => new FrmUsuarios().ShowDialog());
            AdicionarBotaoMenu(pnlMenu, "🚚  Fornecedores", (s, e) => new FrmFornecedores().ShowDialog());
            AdicionarBotaoMenu(pnlMenu, "🏷️  Categorias", (s, e) => new FrmCategorias().ShowDialog());
            AdicionarBotaoMenu(pnlMenu, "👥  Clientes", (s, e) => { new FrmClientes().ShowDialog(); AtualizarIndicadores(); });
            AdicionarBotaoMenu(pnlMenu, "📚  Produtos", (s, e) => { new FrmProdutos().ShowDialog(); AtualizarIndicadores(); });
            AdicionarBotaoMenu(pnlMenu, "🛒  NOVA VENDA (PDV)", (s, e) => { new FrmVendas(_usuarioLogado).ShowDialog(); AtualizarIndicadores(); }, Color.FromArgb(22, 163, 74));

            // Área Principal (Dashboard)
            Panel pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(243, 244, 246), Padding = new Padding(25) };
            Label lblBemVindo = new Label { Text = $"Bem-vindo(a), {usuario.Nome}!", Font = new Font("Segoe UI", 18, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true };
            Label lblSub = new Label { Text = "Resumo operacional da papelaria em tempo real:", Font = new Font("Segoe UI", 10), ForeColor = Color.DimGray, Location = new Point(27, 55), AutoSize = true };

            Panel card1 = CriarCard("Produtos Cadastrados", lblTotalProdutos, Color.FromArgb(37, 99, 235), 25, 100);
            Panel card2 = CriarCard("Clientes Ativos", lblTotalClientes, Color.FromArgb(13, 148, 136), 245, 100);
            Panel card3 = CriarCard("Alerta Estoque Baixo", lblAlertaEstoque, Color.FromArgb(220, 38, 38), 465, 100);

            pnlMain.Controls.AddRange(new Control[] { lblBemVindo, lblSub, card1, card2, card3 });
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlMenu);

            AtualizarIndicadores();
        }

        private void AdicionarBotaoMenu(Panel pnl, string texto, EventHandler acao, Color? corFundo = null)
        {
            Button btn = new Button
            {
                Text = texto,
                Dock = DockStyle.Top,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = corFundo ?? Color.FromArgb(28, 37, 54),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += acao;
            pnl.Controls.Add(btn);
        }

        private Panel CriarCard(string titulo, Label lblValor, Color cor, int x, int y)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(200, 110), BackColor = cor };
            Label t = new Label { Text = titulo, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Location = new Point(12, 12), AutoSize = true };
            lblValor.ForeColor = Color.White;
            lblValor.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblValor.Location = new Point(12, 45);
            lblValor.AutoSize = true;
            p.Controls.AddRange(new Control[] { t, lblValor });
            return p;
        }

        private void AtualizarIndicadores()
        {
            var produtos = new ProdutoDAO().Listar();
            var clientes = new ClienteDAO().Listar();
            int baixoEstoque = produtos.Count(p => p.EstoqueAtual <= p.EstoqueMinimo);

            lblTotalProdutos.Text = produtos.Count.ToString();
            lblTotalClientes.Text = clientes.Count.ToString();
            lblAlertaEstoque.Text = baixoEstoque + " itens";
        }
    }
}