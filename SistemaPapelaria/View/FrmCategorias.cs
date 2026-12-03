using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmCategorias : Form
    {
        private int idSelecionado = 0;
        private TextBox txtNome = new TextBox { Left = 20, Top = 35, Width = 220 };
        private TextBox txtDesc = new TextBox { Left = 260, Top = 35, Width = 300 };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 120, Width = 540, Height = 220, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmCategorias()
        {
            this.Text = "Gerenciamento de Categorias";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            Button btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 75, Width = 90, Height = 30, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExcluir = new Button { Text = "Excluir", Left = 120, Top = 75, Width = 90, Height = 30, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnLimpar = new Button { Text = "Limpar", Left = 220, Top = 75, Width = 90, Height = 30 };

            btnSalvar.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome!"); return; }
                var c = new Categoria { IdCategoria = idSelecionado, Nome = txtNome.Text.Trim(), Descricao = txtDesc.Text.Trim() };
                var dao = new CategoriaDAO();
                if (idSelecionado == 0 ? dao.Inserir(c) : dao.Atualizar(c)) { idSelecionado = 0; txtNome.Clear(); txtDesc.Clear(); dgv.DataSource = dao.Listar(); }
            };
            btnExcluir.Click += (s, e) => {
                if (idSelecionado > 0 && new CategoriaDAO().Excluir(idSelecionado)) { idSelecionado = 0; txtNome.Clear(); txtDesc.Clear(); dgv.DataSource = new CategoriaDAO().Listar(); }
            };
            btnLimpar.Click += (s, e) => { idSelecionado = 0; txtNome.Clear(); txtDesc.Clear(); };
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Categoria c) { idSelecionado = c.IdCategoria; txtNome.Text = c.Nome; txtDesc.Text = c.Descricao; }
            };

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Nome*:", Left = 20, Top = 15 }, txtNome,
                new Label { Text = "Descrição:", Left = 260, Top = 15 }, txtDesc,
                btnSalvar, btnExcluir, btnLimpar, dgv
            });
            dgv.DataSource = new CategoriaDAO().Listar();
        }
    }
}