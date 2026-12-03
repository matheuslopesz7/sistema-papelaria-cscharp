using MySql.Data.MySqlClient;

namespace SistemaPapelaria.Connection
{
    public class Conexao
    {
        private static string stringConexao = "server=localhost;database=papelaria_db;uid=papelaria;pwd=1234;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(stringConexao);
        }
    }
}