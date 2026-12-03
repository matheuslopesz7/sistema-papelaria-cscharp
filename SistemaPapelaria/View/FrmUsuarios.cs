using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmUsuarios : Form
    {
        private int idSelecionado = 0;
        private TextBox txtNome = new TextBox { Left = 20, Top = 35, Width = 240 };
        private TextBox txtLogin = new TextBox { Left = 280, Top = 35, Width = 140 };
        private TextBox txtSenha = new TextBox { Left = 440, Top = 35, Width = 140 };
        private ComboBox cmbCargo = new ComboBox { Left = 20, Top = 85, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 135, Width = 560, Height = 210, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmUsuarios()
        {
            this.Text = "Gerenciamento de Usuários";
            this.Size = new Size(620, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            cmbCargo.Items.AddRange(new string[] { "Gerente", "Vendedor", "Estoquista" });
            cmbCargo.SelectedIndex = 1;

            Button btnSalvar = new Button { Text = "Salvar", Left = 220, Top = 82, Width = 90, Height = 28, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExcluir = new Button { Text = "Excluir", Left = 320, Top = 82, Width = 90, Height = 28, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnLimpar = new Button { Text = "Limpar", Left = 420, Top = 82, Width = 90, Height = 28 };

            btnSalvar.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text)) { MessageBox.Show("Preencha todos os campos!"); return; }
                var u = new Usuario { IdUsuario = idSelecionado, Nome = txtNome.Text.Trim(), Login = txtLogin.Text.Trim(), Senha = txtSenha.Text.Trim(), Cargo = cmbCargo.Text };
                var dao = new UsuarioDAO();
                if (idSelecionado == 0 ? dao.Inserir(u) : dao.Atualizar(u)) { idSelecionado = 0; txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear(); dgv.DataSource = dao.Listar(); }
            };
            btnExcluir.Click += (s, e) => {
                if (idSelecionado > 0 && new UsuarioDAO().Excluir(idSelecionado)) { idSelecionado = 0; txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear(); dgv.DataSource = new UsuarioDAO().Listar(); }
            };
            btnLimpar.Click += (s, e) => { idSelecionado = 0; txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear(); };
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Usuario u) { idSelecionado = u.IdUsuario; txtNome.Text = u.Nome; txtLogin.Text = u.Login; txtSenha.Text = u.Senha; cmbCargo.Text = u.Cargo; }
            };

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Nome*:", Left = 20, Top = 15 }, txtNome,
                new Label { Text = "Login*:", Left = 280, Top = 15 }, txtLogin,
                new Label { Text = "Senha*:", Left = 440, Top = 15 }, txtSenha,
                new Label { Text = "Cargo:", Left = 20, Top = 65 }, cmbCargo,
                btnSalvar, btnExcluir, btnLimpar, dgv
            });
            dgv.DataSource = new UsuarioDAO().Listar();
        }
    }
}