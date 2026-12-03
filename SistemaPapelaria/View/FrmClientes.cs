using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmClientes : Form
    {
        private int idSelecionado = 0;
        private TextBox txtNome = new TextBox { Left = 20, Top = 35, Width = 280 };
        private TextBox txtCpf = new TextBox { Left = 320, Top = 35, Width = 150 };
        private TextBox txtTel = new TextBox { Left = 490, Top = 35, Width = 150 };
        private TextBox txtEmail = new TextBox { Left = 20, Top = 85, Width = 280 };
        private TextBox txtEnd = new TextBox { Left = 320, Top = 85, Width = 320 };
        private TextBox txtBusca = new TextBox { Left = 20, Top = 175, Width = 300 };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 210, Width = 620, Height = 210, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmClientes()
        {
            this.Text = "Gerenciamento de Clientes";
            this.Size = new Size(680, 480);
            this.StartPosition = FormStartPosition.CenterParent;

            Button btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 125, Width = 100, Height = 30, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExcluir = new Button { Text = "Excluir", Left = 130, Top = 125, Width = 100, Height = 30, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnLimpar = new Button { Text = "Limpar", Left = 240, Top = 125, Width = 100, Height = 30 };
            Button btnBuscar = new Button { Text = "Pesquisar", Left = 330, Top = 173, Width = 100, Height = 26 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => Limpar();
            btnBuscar.Click += (s, e) => dgv.DataSource = new ClienteDAO().Listar(txtBusca.Text.Trim());
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Nome*:", Left = 20, Top = 15 }, txtNome,
                new Label { Text = "CPF*:", Left = 320, Top = 15 }, txtCpf,
                new Label { Text = "Telefone:", Left = 490, Top = 15 }, txtTel,
                new Label { Text = "E-mail:", Left = 20, Top = 65 }, txtEmail,
                new Label { Text = "Endereço:", Left = 320, Top = 65 }, txtEnd,
                btnSalvar, btnExcluir, btnLimpar,
                new Label { Text = "Buscar por Nome ou CPF:", Left = 20, Top = 158, Width = 200 }, txtBusca, btnBuscar, dgv
            });

            dgv.DataSource = new ClienteDAO().Listar();
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Nome e CPF são obrigatórios!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Cliente c = new Cliente { IdCliente = idSelecionado, Nome = txtNome.Text.Trim(), Cpf = txtCpf.Text.Trim(), Telefone = txtTel.Text.Trim(), Email = txtEmail.Text.Trim(), Endereco = txtEnd.Text.Trim() };
            var dao = new ClienteDAO();
            if (idSelecionado == 0 ? dao.Inserir(c) : dao.Atualizar(c))
            {
                MessageBox.Show("Cliente salvo!"); Limpar(); dgv.DataSource = dao.Listar();
            }
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado > 0 && MessageBox.Show("Excluir cliente?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var dao = new ClienteDAO();
                if (dao.Excluir(idSelecionado)) { Limpar(); dgv.DataSource = dao.Listar(); }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Cliente c)
            {
                idSelecionado = c.IdCliente; txtNome.Text = c.Nome; txtCpf.Text = c.Cpf;
                txtTel.Text = c.Telefone; txtEmail.Text = c.Email; txtEnd.Text = c.Endereco;
            }
        }

        private void Limpar() { idSelecionado = 0; txtNome.Clear(); txtCpf.Clear(); txtTel.Clear(); txtEmail.Clear(); txtEnd.Clear(); }
    }
}