using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmFornecedores : Form
    {
        private int idSelecionado = 0;
        private TextBox txtRazao = new TextBox { Left = 20, Top = 35, Width = 280 };
        private TextBox txtCnpj = new TextBox { Left = 320, Top = 35, Width = 180 };
        private TextBox txtTel = new TextBox { Left = 20, Top = 85, Width = 180 };
        private TextBox txtEmail = new TextBox { Left = 220, Top = 85, Width = 280 };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 170, Width = 600, Height = 210, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmFornecedores()
        {
            this.Text = "Gerenciamento de Fornecedores";
            this.Size = new Size(660, 440);
            this.StartPosition = FormStartPosition.CenterParent;

            Button btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 125, Width = 90, Height = 30, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExcluir = new Button { Text = "Excluir", Left = 120, Top = 125, Width = 90, Height = 30, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnLimpar = new Button { Text = "Limpar", Left = 220, Top = 125, Width = 90, Height = 30 };

            btnSalvar.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtRazao.Text) || string.IsNullOrWhiteSpace(txtCnpj.Text)) { MessageBox.Show("Razão Social e CNPJ são obrigatórios!"); return; }
                var f = new Fornecedor { IdFornecedor = idSelecionado, RazaoSocial = txtRazao.Text.Trim(), Cnpj = txtCnpj.Text.Trim(), Telefone = txtTel.Text.Trim(), Email = txtEmail.Text.Trim() };
                var dao = new FornecedorDAO();
                if (idSelecionado == 0 ? dao.Inserir(f) : dao.Atualizar(f)) { Limpar(); dgv.DataSource = dao.Listar(); }
            };
            btnExcluir.Click += (s, e) => {
                if (idSelecionado > 0 && new FornecedorDAO().Excluir(idSelecionado)) { Limpar(); dgv.DataSource = new FornecedorDAO().Listar(); }
            };
            btnLimpar.Click += (s, e) => Limpar();
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Fornecedor f) { idSelecionado = f.IdFornecedor; txtRazao.Text = f.RazaoSocial; txtCnpj.Text = f.Cnpj; txtTel.Text = f.Telefone; txtEmail.Text = f.Email; }
            };

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Razão Social*:", Left = 20, Top = 15 }, txtRazao,
                new Label { Text = "CNPJ*:", Left = 320, Top = 15 }, txtCnpj,
                new Label { Text = "Telefone:", Left = 20, Top = 65 }, txtTel,
                new Label { Text = "E-mail:", Left = 220, Top = 65 }, txtEmail,
                btnSalvar, btnExcluir, btnLimpar, dgv
            });
            dgv.DataSource = new FornecedorDAO().Listar();
        }
        private void Limpar() { idSelecionado = 0; txtRazao.Clear(); txtCnpj.Clear(); txtTel.Clear(); txtEmail.Clear(); }
    }
}