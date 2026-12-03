using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaPapelaria.DAO
{
    public class UsuarioDAO
    {
        public Usuario EfetuarLogin(string login, string senha)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "SELECT * FROM Usuarios WHERE login = @login AND senha = @senha";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Usuario
                            {
                                IdUsuario = dr.GetInt32("id_usuario"),
                                Nome = dr.GetString("nome"),
                                Login = dr.GetString("login"),
                                Cargo = dr.GetString("cargo")
                            };
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro no login: " + ex.Message); }
            return null;
        }

        public bool Inserir(Usuario u)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "INSERT INTO Usuarios (nome, login, senha, cargo) VALUES (@nome, @login, @senha, @cargo)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", u.Nome);
                    cmd.Parameters.AddWithValue("@login", u.Login);
                    cmd.Parameters.AddWithValue("@senha", u.Senha);
                    cmd.Parameters.AddWithValue("@cargo", u.Cargo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao inserir usuário: " + ex.Message); return false; }
        }

        public bool Atualizar(Usuario u)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "UPDATE Usuarios SET nome=@nome, login=@login, senha=@senha, cargo=@cargo WHERE id_usuario=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", u.Nome);
                    cmd.Parameters.AddWithValue("@login", u.Login);
                    cmd.Parameters.AddWithValue("@senha", u.Senha);
                    cmd.Parameters.AddWithValue("@cargo", u.Cargo);
                    cmd.Parameters.AddWithValue("@id", u.IdUsuario);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao atualizar usuário: " + ex.Message); return false; }
        }

        public bool Excluir(int id)
        {
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "DELETE FROM Usuarios WHERE id_usuario=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir usuário: " + ex.Message); return false; }
        }

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            try
            {
                using (var conn = Conexao.GetConnection())
                {
                    string sql = "SELECT * FROM Usuarios ORDER BY nome";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = dr.GetInt32("id_usuario"),
                                Nome = dr.GetString("nome"),
                                Login = dr.GetString("login"),
                                Senha = dr.GetString("senha"),
                                Cargo = dr.GetString("cargo")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao listar usuários: " + ex.Message); }
            return lista;
        }
    }
}