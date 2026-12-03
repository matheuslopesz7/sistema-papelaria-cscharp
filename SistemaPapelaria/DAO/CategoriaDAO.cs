using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class CategoriaDAO
    {
        public bool Inserir(Categoria c)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "INSERT INTO Categorias (nome, descricao) VALUES (@nome, @desc)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@desc", c.Descricao);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao inserir categoria: " + ex.Message); return false; }
        }

        public bool Atualizar(Categoria c)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "UPDATE Categorias SET nome=@nome, descricao=@desc WHERE id_categoria=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@desc", c.Descricao);
                    cmd.Parameters.AddWithValue("@id", c.IdCategoria);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao atualizar categoria: " + ex.Message); return false; }
        }

        public bool Excluir(int id)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "DELETE FROM Categorias WHERE id_categoria=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir categoria: " + ex.Message); return false; }
        }

        public List<Categoria> Listar()
        {
            var lista = new List<Categoria>();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "SELECT * FROM Categorias ORDER BY nome";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Categoria
                            {
                                IdCategoria = dr.GetInt32("id_categoria"),
                                Nome = dr.GetString("nome"),
                                Descricao = dr.IsDBNull(dr.GetOrdinal("descricao")) ? "" : dr.GetString("descricao")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar categorias: " + ex.Message); }
            return lista;
        }
    }
}