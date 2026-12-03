using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmLogin : Form
    {
        private TextBox txtLogin = new TextBox { Left = 40, Top = 85, Width = 260, Font = new Font("Segoe UI", 10) };
        private TextBox txtSenha = new TextBox { Left = 40, Top = 145, Width = 260, PasswordChar = '●', Font = new Font("Segoe UI", 10) };
        private Button btnEntrar = new Button { Text = "Entrar no Sistema", Left = 40, Top = 195, Width = 260, Height = 38, BackColor = Color.FromArgb(30, 100, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        public FrmLogin()
        {
            InitializeComponent();
            this.Controls.Clear();
            this.Text = "Login - Sistema Papelaria";
            this.Size = new Size(360, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.TopMost = true;

            Label lblTitulo = new Label { Text = "PAPELARIA CONTROL", Left = 40, Top = 20, Width = 260, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(30, 100, 200), TextAlign = ContentAlignment.MiddleCenter };
            Label lblUser = new Label { Text = "Usuário (ex: admin):", Left = 40, Top = 63, Width = 200 };
            Label lblPass = new Label { Text = "Senha (ex: 1234):", Left = 40, Top = 123, Width = 200 };

            btnEntrar.Click += BtnEntrar_Click;
            this.AcceptButton = btnEntrar;

            this.Controls.AddRange(new Control[] { lblTitulo, lblUser, txtLogin, lblPass, txtSenha, btnEntrar });
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha usuário e senha!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UsuarioDAO dao = new UsuarioDAO();
            Usuario logado = dao.EfetuarLogin(txtLogin.Text.Trim(), txtSenha.Text.Trim());

            if (logado != null)
            {
                this.TopMost = false;
                this.Hide();
                FrmPrincipal principal = new FrmPrincipal(logado);
                principal.FormClosed += (s, args) => this.Close();
                principal.Show();
            }
            else
            {
                MessageBox.Show("Usuário ou senha inválidos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}