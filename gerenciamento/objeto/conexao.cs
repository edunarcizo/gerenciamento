using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gerenciamento.objeto
{
    public class conexao
    {
        static private string servidor = "localhost";
        static private string banco = "gerenciamento";
        static private string usuario = "root";
        static private string senha = "";
        public MySqlConnection conexaoProjeto = null;
        static private string conexaobd = $"server={servidor};database={banco};user={usuario};password={senha};";

        public MySqlConnection getConnection()
        {
            conexaoProjeto = new MySqlConnection(conexaobd);
            return conexaoProjeto;
        }
        public DataTable obterdados(string sql)
        {
            MySqlConnection conn = getConnection();
            conn.Open();
            MySqlCommand comando = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            conn.Close();
            return dt;
        }
        public int cadastrar(string[] campos, object[] valores, string sql)
        {
            int registro;
            try
            {
                conexaoProjeto.Open();
                MySqlCommand comando = new MySqlCommand(sql, conexaoProjeto);
                for (int i = 0; i < valores.Length; i++)
                {
                    comando.Parameters.AddWithValue(campos[i], valores[i]);
                }
                registro = comando.ExecuteNonQuery();
                conexaoProjeto.Close();
                return registro;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar: " + ex.Message);
            }
        }
    }
}
