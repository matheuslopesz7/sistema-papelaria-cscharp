using SistemaPapelaria.DAO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmEstoque : Form
    {
        private ComboBox cmbProd = new ComboBox { Left = 20, Top = 35, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbTipo = new ComboBox { Left = 320, Top = 35, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numQtd = new NumericUpDown { Left = 460, Top = 35, Width = 90, Minimum = 1, Maximum = 99999, Value = 1 };
        private TextBox txtObs = new TextBox { Left = 20, Top = 85, Width = 400 };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 135, Width = 640, Height = 240, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmEstoque()
        {
            this.Text = "Controle e Movimentação de Estoque";
            this.Size = new Size(700, 430);
            this.StartPosition = FormStartPosition.CenterParent;

            cmbProd.DataSource = new ProdutoDAO().Listar();
            cmbProd.DisplayMember = "Nome";
            cmbProd.ValueMember = "IdProduto";

            cmbTipo.Items.AddRange(new string[] { "ENTRADA", "SAIDA" });
            cmbTipo.SelectedIndex = 0;

            Button btnRegistrar = new Button { Text = "Registrar Movimentação", Left = 440, Top = 82, Width = 220, Height = 30, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRegistrar.Click += (s, e) => {
                if (cmbProd.SelectedValue == null) return;
                var dao = new ProdutoDAO();
                if (dao.MovimentarEstoque((int)cmbProd.SelectedValue, cmbTipo.Text, (int)numQtd.Value, txtObs.Text.Trim()))
                {
                    MessageBox.Show("Estoque atualizado!"); txtObs.Clear(); dgv.DataSource = dao.ListarMovimentacoes();
                }
            };

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Produto:", Left = 20, Top = 15 }, cmbProd,
                new Label { Text = "Tipo:", Left = 320, Top = 15 }, cmbTipo,
                new Label { Text = "Quantidade:", Left = 460, Top = 15 }, numQtd,
                new Label { Text = "Observação:", Left = 20, Top = 65 }, txtObs,
                btnRegistrar, dgv
            });
            dgv.DataSource = new ProdutoDAO().ListarMovimentacoes();
        }
    }
}