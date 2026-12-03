using SistemaPapelaria.DAO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    public partial class FrmRelatorioVendas : Form
    {
        private DateTimePicker dtInicio = new DateTimePicker { Left = 20, Top = 35, Width = 140, Format = DateTimePickerFormat.Short };
        private DateTimePicker dtFim = new DateTimePicker { Left = 180, Top = 35, Width = 140, Format = DateTimePickerFormat.Short };
        private DataGridView dgv = new DataGridView { Left = 20, Top = 80, Width = 680, Height = 260, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        private Label lblFaturamento = new Label { Text = "Faturamento no Período: R$ 0,00", Left = 20, Top = 355, Width = 450, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };

        public FrmRelatorioVendas()
        {
            this.Text = "Histórico e Relatório de Vendas";
            this.Size = new Size(740, 430);
            this.StartPosition = FormStartPosition.CenterParent;

            dtInicio.Value = DateTime.Today.AddDays(-30);
            dtFim.Value = DateTime.Today;

            Button btnFiltrar = new Button { Text = "Gerar Relatório", Left = 340, Top = 33, Width = 140, Height = 26, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnFiltrar.Click += (s, e) => Carregar();

            this.Controls.AddRange(new Control[] {
                new Label { Text = "Data Inicial:", Left = 20, Top = 15 }, dtInicio,
                new Label { Text = "Data Final:", Left = 180, Top = 15 }, dtFim,
                btnFiltrar, dgv, lblFaturamento
            });
            Carregar();
        }

        private void Carregar()
        {
            DataTable dt = new VendaDAO().ListarHistoricoVendas(dtInicio.Value, dtFim.Value);
            dgv.DataSource = dt;
            decimal soma = 0;
            foreach (DataRow row in dt.Rows)
                soma += Convert.ToDecimal(row["Total"]);
            lblFaturamento.Text = $"Faturamento no Período ({dt.Rows.Count} vendas): {soma:C2}";
        }
    }
}