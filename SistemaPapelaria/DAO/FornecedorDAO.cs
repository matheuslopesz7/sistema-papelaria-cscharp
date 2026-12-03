using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class FornecedorDAO
    {
        public bool Inserir(Fornecedor f)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "INSERT INTO Fornecedores (razao_social, cnpj, telefone, email) VALUES (@razao, @cnpj, @tel, @email)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
                    cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
                    cmd.Parameters.AddWithValue("@tel", f.Telefone);
                    cmd.Parameters.AddWithValue("@email", f.Email);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao inserir fornecedor: " + ex.Message); return false; }
        }

        public bool Atualizar(Fornecedor f)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "UPDATE Fornecedores SET razao_social=@razao, cnpj=@cnpj, telefone=@tel, email=@email WHERE id_fornecedor=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
                    cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
                    cmd.Parameters.AddWithValue("@tel", f.Telefone);
                    cmd.Parameters.AddWithValue("@email", f.Email);
                    cmd.Parameters.AddWithValue("@id", f.IdFornecedor);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao atualizar fornecedor: " + ex.Message); return false; }
        }

        public bool Excluir(int id)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "DELETE FROM Fornecedores WHERE id_fornecedor=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir fornecedor: " + ex.Message); return false; }
        }

        public List<Fornecedor> Listar()
        {
            var lista = new List<Fornecedor>();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "SELECT * FROM Fornecedores ORDER BY razao_social";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Fornecedor
                            {
                                IdFornecedor = dr.GetInt32("id_fornecedor"),
                                RazaoSocial = dr.GetString("razao_social"),
                                Cnpj = dr.GetString("cnpj"),
                                Telefone = dr.IsDBNull(dr.GetOrdinal("telefone")) ? "" : dr.GetString("telefone"),
                                Email = dr.IsDBNull(dr.GetOrdinal("email")) ? "" : dr.GetString("email")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar fornecedores: " + ex.Message); }
            return lista;
        }
    }
}