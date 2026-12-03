using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmProdutos : Form
    {
        private int idSelecionado = 0;
        private TextBox txtNome = new TextBox { Left = 20, Top = 35, Width = 250 };
        private TextBox txtDesc = new TextBox { Left = 290, Top = 35, Width = 250 };
        private ComboBox cmbCat = new ComboBox { Left = 560, Top = 35, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private TextBox txtPreco = new TextBox { Left = 20, Top = 85, Width = 110 };
        private NumericUpDown numEstAtual = new NumericUpDown { Left = 150, Top = 85, Width = 90, Maximum = 99999 };
        private NumericUpDown numEstMin = new NumericUpDown { Left = 260, Top = 85, Width = 90, Maximum = 99999, Value = 5 };

        private TextBox txtBusca = new TextBox { Left = 20, Top = 180, Width = 220 };
        private ComboBox cmbFiltroCat = new ComboBox { Left = 250, Top = 180, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
        private CheckBox chkBaixo = new CheckBox { Text = "Apenas Estoque Baixo", Left = 435, Top = 182, Width = 160 };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 215, Width = 720, Height = 230, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmProdutos()
        {
            this.Text = "Gerenciamento de Produtos";
            this.Size = new Size(780, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            var cats = new CategoriaDAO().Listar();
            cmbCat.DataSource = cats;
            cmbCat.DisplayMember = "Nome";
            cmbCat.ValueMember = "IdCategoria";

            var filtroCats = new CategoriaDAO().Listar();
            filtroCats.Insert(0, new Categoria { IdCategoria = 0, Nome = "Todas as Categorias" });
            cmbFiltroCat.DataSource = filtroCats;
            cmbFiltroCat.DisplayMember = "Nome";
            cmbFiltroCat.ValueMember = "IdCategoria";

            Button btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 125, Width = 100, Height = 32, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExcluir = new Button { Text = "Excluir", Left = 130, Top = 125, Width = 100, Height = 32, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnLimpar = new Button { Text = "Novo / Limpar", Left = 240, Top = 125, Width = 110, Height = 32 };
            Button btnFiltrar = new Button { Text = "Pesquisar / Filtrar", Left = 605, Top = 178, Width = 135, Height = 28 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => Limpar();
            btnFiltrar.Click += (s, e) => CarregarGrid();
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Nome*:", Left = 20, Top = 15 }, txtNome,
                new Label { Text = "Descrição:", Left = 290, Top = 15 }, txtDesc,
                new Label { Text = "Categoria*:", Left = 560, Top = 15 }, cmbCat,
                new Label { Text = "Preço Venda*:", Left = 20, Top = 65 }, txtPreco,
                new Label { Text = "Estoque Atual:", Left = 150, Top = 65 }, numEstAtual,
                new Label { Text = "Estoque Mín.:", Left = 260, Top = 65 }, numEstMin,
                btnSalvar, btnExcluir, btnLimpar,
                new Label { Text = "Pesquisar:", Left = 20, Top = 162 }, txtBusca, cmbFiltroCat, chkBaixo, btnFiltrar, dgv
            });

            CarregarGrid();
        }

        private void CarregarGrid()
        {
            int catId = cmbFiltroCat.SelectedValue is int id ? id : 0;
            dgv.DataSource = new ProdutoDAO().Listar(txtBusca.Text.Trim(), catId, chkBaixo.Checked);
            if (dgv.Columns["IdCategoria"] != null) dgv.Columns["IdCategoria"].Visible = false;
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || !decimal.TryParse(txtPreco.Text, out decimal preco) || cmbCat.SelectedValue == null)
            {
                MessageBox.Show("Preencha Nome, Preço válido e Categoria!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Produto p = new Produto
            {
                IdProduto = idSelecionado,
                Nome = txtNome.Text.Trim(),
                Descricao = txtDesc.Text.Trim(),
                PrecoVenda = preco,
                EstoqueAtual = (int)numEstAtual.Value,
                EstoqueMinimo = (int)numEstMin.Value,
                IdCategoria = (int)cmbCat.SelectedValue
            };

            var dao = new ProdutoDAO();
            bool ok = idSelecionado == 0 ? dao.Inserir(p) : dao.Atualizar(p);
            if (ok) { MessageBox.Show("Produto salvo com sucesso!"); Limpar(); CarregarGrid(); }
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado > 0 && MessageBox.Show("Excluir este produto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (new ProdutoDAO().Excluir(idSelecionado)) { Limpar(); CarregarGrid(); }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Produto p)
            {
                idSelecionado = p.IdProduto;
                txtNome.Text = p.Nome;
                txtDesc.Text = p.Descricao;
                txtPreco.Text = p.PrecoVenda.ToString("F2");
                numEstAtual.Value = p.EstoqueAtual;
                numEstMin.Value = p.EstoqueMinimo;
                cmbCat.SelectedValue = p.IdCategoria;
            }
        }

        private void Limpar()
        {
            idSelecionado = 0; txtNome.Clear(); txtDesc.Clear(); txtPreco.Clear();
            numEstAtual.Value = 0; numEstMin.Value = 5;
        }
    }
}