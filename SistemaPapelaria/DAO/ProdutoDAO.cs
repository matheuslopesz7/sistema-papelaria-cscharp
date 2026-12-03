using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class ProdutoDAO
    {
        public bool Inserir(Produto p)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = @"INSERT INTO Produtos (nome, descricao, preco_venda, estoque_atual, estoque_minimo, id_categoria) 
                                   VALUES (@nome, @desc, @preco, @atual, @min, @cat)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", p.Nome);
                    cmd.Parameters.AddWithValue("@desc", p.Descricao);
                    cmd.Parameters.AddWithValue("@preco", p.PrecoVenda);
                    cmd.Parameters.AddWithValue("@atual", p.EstoqueAtual);
                    cmd.Parameters.AddWithValue("@min", p.EstoqueMinimo);
                    cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao inserir produto: " + ex.Message); return false; }
        }

        public bool Atualizar(Produto p)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = @"UPDATE Produtos SET nome=@nome, descricao=@desc, preco_venda=@preco, 
                                   estoque_atual=@atual, estoque_minimo=@min, id_categoria=@cat WHERE id_produto=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", p.Nome);
                    cmd.Parameters.AddWithValue("@desc", p.Descricao);
                    cmd.Parameters.AddWithValue("@preco", p.PrecoVenda);
                    cmd.Parameters.AddWithValue("@atual", p.EstoqueAtual);
                    cmd.Parameters.AddWithValue("@min", p.EstoqueMinimo);
                    cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
                    cmd.Parameters.AddWithValue("@id", p.IdProduto);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao atualizar produto: " + ex.Message); return false; }
        }

        public bool Excluir(int id)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "DELETE FROM Produtos WHERE id_produto=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir produto: " + ex.Message); return false; }
        }

        // Lista com filtro por nome, categoria ou apenas estoque baixo
        public List<Produto> Listar(string nome = "", int idCategoria = 0, bool apenasEstoqueBaixo = false)
        {
            var lista = new List<Produto>();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = @"SELECT p.*, c.nome AS nome_categoria 
                                   FROM Produtos p 
                                   INNER JOIN Categorias c ON p.id_categoria = c.id_categoria 
                                   WHERE p.nome LIKE @nome";

                    if (idCategoria > 0)
                        sql += " AND p.id_categoria = @cat";
                    if (apenasEstoqueBaixo)
                        sql += " AND p.estoque_atual <= p.estoque_minimo";

                    sql += " ORDER BY p.nome";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", "%" + nome + "%");
                    if (idCategoria > 0) cmd.Parameters.AddWithValue("@cat", idCategoria);

                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Produto
                            {
                                IdProduto = dr.GetInt32("id_produto"),
                                Nome = dr.GetString("nome"),
                                Descricao = dr.IsDBNull(dr.GetOrdinal("descricao")) ? "" : dr.GetString("descricao"),
                                PrecoVenda = dr.GetDecimal("preco_venda"),
                                EstoqueAtual = dr.GetInt32("estoque_atual"),
                                EstoqueMinimo = dr.GetInt32("estoque_minimo"),
                                IdCategoria = dr.GetInt32("id_categoria"),
                                NomeCategoria = dr.GetString("nome_categoria")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar produtos: " + ex.Message); }
            return lista;
        }

        // Movimentação manual de estoque (ENTRADA ou SAIDA) com Transação
        public bool MovimentarEstoque(int idProduto, string tipo, int quantidade, string observacao)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                MySqlTransaction transacao = conn.BeginTransaction();
                try
                {
                    string sqlMov = @"INSERT INTO Estoque (id_produto, tipo_movimentacao, quantidade, observacao) 
                                      VALUES (@id, @tipo, @qtd, @obs)";
                    MySqlCommand cmdMov = new MySqlCommand(sqlMov, conn, transacao);
                    cmdMov.Parameters.AddWithValue("@id", idProduto);
                    cmdMov.Parameters.AddWithValue("@tipo", tipo);
                    cmdMov.Parameters.AddWithValue("@qtd", quantidade);
                    cmdMov.Parameters.AddWithValue("@obs", observacao);
                    cmdMov.ExecuteNonQuery();

                    string sinal = tipo == "ENTRADA" ? "+" : "-";
                    string sqlProd = $"UPDATE Produtos SET estoque_atual = estoque_atual {sinal} @qtd WHERE id_produto = @id";
                    MySqlCommand cmdProd = new MySqlCommand(sqlProd, conn, transacao);
                    cmdProd.Parameters.AddWithValue("@qtd", quantidade);
                    cmdProd.Parameters.AddWithValue("@id", idProduto);
                    cmdProd.ExecuteNonQuery();

                    transacao.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    MessageBox.Show("Erro ao movimentar estoque: " + ex.Message);
                    return false;
                }
            }
        }

        public DataTable ListarMovimentacoes()
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = @"SELECT e.id_movimentacao AS ID, p.nome AS Produto, e.tipo_movimentacao AS Tipo, 
                                   e.quantidade AS Qtd, e.data_movimentacao AS Data, e.observacao AS Observacao 
                                   FROM Estoque e INNER JOIN Produtos p ON e.id_produto = p.id_produto 
                                   ORDER BY e.data_movimentacao DESC";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar movimentações: " + ex.Message); }
            return dt;
        }
    }
}