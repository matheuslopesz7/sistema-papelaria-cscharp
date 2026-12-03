using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmVendas : Form
    {
        private Usuario _vendedor;
        private ComboBox cmbCliente = new ComboBox { Left = 20, Top = 40, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbProduto = new ComboBox { Left = 20, Top = 95, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numQtd = new NumericUpDown { Left = 340, Top = 95, Width = 80, Minimum = 1, Maximum = 999, Value = 1 };
        private Button btnAdd = new Button { Text = "+ Adicionar Item", Left = 440, Top = 93, Width = 140, Height = 28, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        private DataGridView dgvItens = new DataGridView { Left = 20, Top = 140, Width = 740, Height = 240, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        private Label lblTotal = new Label { Text = "TOTAL: R$ 0,00", Left = 20, Top = 400, Width = 350, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };
        private Button btnFinalizar = new Button { Text = "✔ FINALIZAR VENDA", Left = 540, Top = 395, Width = 220, Height = 45, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat };

        private List<ItemVenda> carrinho = new List<ItemVenda>();
        private List<Produto> listaProdutos;

        public FrmVendas(Usuario vendedor)
        {
            _vendedor = vendedor;
            this.Text = "Registro de Venda (PDV)";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            cmbCliente.DataSource = new ClienteDAO().Listar();
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "IdCliente";

            listaProdutos = new ProdutoDAO().Listar();
            cmbProduto.DataSource = listaProdutos;
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "IdProduto";

            btnAdd.Click += BtnAdd_Click;
            btnFinalizar.Click += BtnFinalizar_Click;

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Cliente:", Left = 20, Top = 20 }, cmbCliente,
                new Label { Text = "Produto:", Left = 20, Top = 75 }, cmbProduto,
                new Label { Text = "Qtd:", Left = 340, Top = 75 }, numQtd,
                btnAdd, dgvItens, lblTotal, btnFinalizar
            });
            AtualizarGrid();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedItem is Produto prod)
            {
                int qtd = (int)numQtd.Value;
                if (qtd > prod.EstoqueAtual)
                {
                    MessageBox.Show($"Estoque insuficiente! Disponível: {prod.EstoqueAtual} unidades.", "Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existente = carrinho.FirstOrDefault(i => i.IdProduto == prod.IdProduto);
                if (existente != null)
                {
                    if (existente.Quantidade + qtd > prod.EstoqueAtual)
                    {
                        MessageBox.Show("Quantidade total excede o estoque disponível!", "Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existente.Quantidade += qtd;
                    existente.Subtotal = existente.Quantidade * existente.PrecoUnitario;
                }
                else
                {
                    carrinho.Add(new ItemVenda
                    {
                        IdProduto = prod.IdProduto,
                        NomeProduto = prod.Nome,
                        Quantidade = qtd,
                        PrecoUnitario = prod.PrecoVenda,
                        Subtotal = qtd * prod.PrecoVenda
                    });
                }
                AtualizarGrid();
            }
        }

        private void AtualizarGrid()
        {
            dgvItens.DataSource = null;
            dgvItens.DataSource = carrinho.Select(i => new { i.IdProduto, Produto = i.NomeProduto, Qtd = i.Quantidade, Unitario = i.PrecoUnitario.ToString("C2"), Subtotal = i.Subtotal.ToString("C2") }).ToList();
            decimal total = carrinho.Sum(i => i.Subtotal);
            lblTotal.Text = $"TOTAL: {total:C2}";
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (carrinho.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos 1 produto à venda!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Venda venda = new Venda
            {
                IdCliente = (int)cmbCliente.SelectedValue,
                IdUsuario = _vendedor.IdUsuario,
                ValorTotal = carrinho.Sum(i => i.Subtotal),
                Itens = carrinho
            };

            if (new VendaDAO().RegistrarVenda(venda))
            {
                MessageBox.Show("Venda registrada e estoque atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}