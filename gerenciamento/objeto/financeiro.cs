using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace gerenciamento.objeto
{
    public class financeiro
    {
        public int codigo_lancamento;
        public string descricao;
        public decimal valor;
        public string tipo;
        public string servico;
        public DateTime data_lancamento;
        public Boolean pgto;
        
        
        public bool cadastrar(financeiro financeiro, conexao conexao)
        {
            bool resultado = false;
            string sql= "INSERT INTO financeiro (descricao, valor, tipo, servico, data_lancamento, pgto) VALUES (@descricao, @valor, @tipo, @servico, @data_lancamento, @pgto)";
            string[] campos = { "@descricao", "@valor", "@tipo", "@servico", "@data_lancamento", "@pgto" };
            object[] valores = { financeiro.descricao, financeiro.valor, financeiro.tipo, financeiro.servico, financeiro.data_lancamento, financeiro.pgto };
            if( conexao.cadastrar(campos, valores, sql)>=1)
            {
                resultado = true;
            }

            return resultado;
        }
        public bool editar(financeiro financeiro, conexao conexao)
        {
            bool resultado = false;
            string sql = "Update financeiro set descricao=@descricao, valor=@valor, tipo=@tipo, servico@servico, data_lancamento=@data_lancamento, pgto=@pgto WHERE codigo_lancamento=@codigo_lancamento";
            string[] campos = { "@descricao", "@valor", "@tipo", "@servico", "@data_lancamento", "@pgto", "@codigo_lancamento" };
            object[] valores = { financeiro.descricao, financeiro.valor, financeiro.tipo, financeiro.servico, financeiro.data_lancamento, financeiro.pgto, financeiro.codigo_lancamento };
            if (conexao.cadastrar(campos, valores, sql) >= 1)
            {
                resultado = true;
            }

            return resultado;
        }

        public bool excluir(financeiro financeiro, conexao conexao)
        {
            bool resultado = false;
            string sql = "DELETE FROM financeiro WHERE codigo_lancamento=@codigo_lancamento";
            string[] campos = { "codigo_lancamento" };
            object[] valores = { financeiro.codigo_lancamento };
            if (conexao.cadastrar(campos, valores, sql) >= 1)
            {
                resultado = true;
            }
            return resultado;
        }
    }
}
