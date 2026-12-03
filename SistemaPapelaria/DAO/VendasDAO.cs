using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Data;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class VendaDAO
    {
        public bool RegistrarVenda(Venda venda)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                MySqlTransaction transacao = conn.BeginTransaction();
                try
                {
                    // 1. Insere a venda e recupera o ID gerado
                    string sqlVenda = @"INSERT INTO Vendas (valor_total, id_cliente, id_usuario) 
                                        VALUES (@total, @cliente, @usuario); 
                                        SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdVenda = new MySqlCommand(sqlVenda, conn, transacao);
                    cmdVenda.Parameters.AddWithValue("@total", venda.ValorTotal);
                    cmdVenda.Parameters.AddWithValue("@cliente", venda.IdCliente);
                    cmdVenda.Parameters.AddWithValue("@usuario", venda.IdUsuario);

                    int idVendaGerado = Convert.ToInt32(cmdVenda.ExecuteScalar());

                    // 2. Para cada item: grava em ItensVenda, baixa estoque e registra movimentação
                    foreach (var item in venda.Itens)
                    {
                        string sqlItem = @"INSERT INTO ItensVenda (id_venda, id_produto, quantidade, preco_unitario, subtotal) 
                                           VALUES (@venda, @prod, @qtd, @preco, @sub)";
                        MySqlCommand cmdItem = new MySqlCommand(sqlItem, conn, transacao);
                        cmdItem.Parameters.AddWithValue("@venda", idVendaGerado);
                        cmdItem.Parameters.AddWithValue("@prod", item.IdProduto);
                        cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                        cmdItem.Parameters.AddWithValue("@sub", item.Subtotal);
                        cmdItem.ExecuteNonQuery();

                        string sqlBaixa = "UPDATE Produtos SET estoque_atual = estoque_atual - @qtd WHERE id_produto = @prod";
                        MySqlCommand cmdBaixa = new MySqlCommand(sqlBaixa, conn, transacao);
                        cmdBaixa.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdBaixa.Parameters.AddWithValue("@prod", item.IdProduto);
                        cmdBaixa.ExecuteNonQuery();

                        string sqlEst = @"INSERT INTO Estoque (id_produto, tipo_movimentacao, quantidade, observacao) 
                                          VALUES (@prod, 'SAIDA', @qtd, @obs)";
                        MySqlCommand cmdEst = new MySqlCommand(sqlEst, conn, transacao);
                        cmdEst.Parameters.AddWithValue("@prod", item.IdProduto);
                        cmdEst.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdEst.Parameters.AddWithValue("@obs", "Venda #" + idVendaGerado);
                        cmdEst.ExecuteNonQuery();
                    }

                    transacao.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    MessageBox.Show("Erro ao finalizar venda (operação desfeita): " + ex.Message);
                    return false;
                }
            }
        }

        public DataTable ListarHistoricoVendas(DateTime inicio, DateTime fim)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = @"SELECT v.id_venda AS Pedido, v.data_venda AS Data, c.nome AS Cliente, 
                                   u.nome AS Vendedor, v.valor_total AS Total 
                                   FROM Vendas v 
                                   INNER JOIN Clientes c ON v.id_cliente = c.id_cliente 
                                   INNER JOIN Usuarios u ON v.id_usuario = u.id_usuario 
                                   WHERE DATE(v.data_venda) BETWEEN @inicio AND @fim 
                                   ORDER BY v.data_venda DESC";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@inicio", inicio.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@fim", fim.ToString("yyyy-MM-dd"));
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao carregar histórico de vendas: " + ex.Message); }
            return dt;
        }
    }
}