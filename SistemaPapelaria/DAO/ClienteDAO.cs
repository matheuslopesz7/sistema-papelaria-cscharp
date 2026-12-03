using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class ClienteDAO
    {
        public bool Inserir(Cliente c)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "INSERT INTO Clientes (nome, cpf, telefone, email, endereco) VALUES (@nome, @cpf, @tel, @email, @end)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@cpf", c.Cpf);
                    cmd.Parameters.AddWithValue("@tel", c.Telefone);
                    cmd.Parameters.AddWithValue("@email", c.Email);
                    cmd.Parameters.AddWithValue("@end", c.Endereco);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao inserir cliente: " + ex.Message); return false; }
        }

        public bool Atualizar(Cliente c)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "UPDATE Clientes SET nome=@nome, cpf=@cpf, telefone=@tel, email=@email, endereco=@end WHERE id_cliente=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@cpf", c.Cpf);
                    cmd.Parameters.AddWithValue("@tel", c.Telefone);
                    cmd.Parameters.AddWithValue("@email", c.Email);
                    cmd.Parameters.AddWithValue("@end", c.Endereco);
                    cmd.Parameters.AddWithValue("@id", c.IdCliente);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao atualizar cliente: " + ex.Message); return false; }
        }

        public bool Excluir(int id)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "DELETE FROM Clientes WHERE id_cliente=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir cliente: " + ex.Message); return false; }
        }

        public List<Cliente> Listar(string filtro = "")
        {
            var lista = new List<Cliente>();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "SELECT * FROM Clientes WHERE nome LIKE @filtro OR cpf LIKE @filtro ORDER BY nome";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = dr.GetInt32("id_cliente"),
                                Nome = dr.GetString("nome"),
                                Cpf = dr.GetString("cpf"),
                                Telefone = dr.IsDBNull(dr.GetOrdinal("telefone")) ? "" : dr.GetString("telefone"),
                                Email = dr.IsDBNull(dr.GetOrdinal("email")) ? "" : dr.GetString("email"),
                                Endereco = dr.IsDBNull(dr.GetOrdinal("endereco")) ? "" : dr.GetString("endereco")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar clientes: " + ex.Message); }
            return lista;
        }
    }
}