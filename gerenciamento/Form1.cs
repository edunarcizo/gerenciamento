using System;
using gerenciamento.objeto;
using MySql.Data.MySqlClient;
namespace gerenciamento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if ((!string.IsNullOrEmpty(txtCodigo.Text)) || (!string.IsNullOrEmpty(txtDescricao.Text)) || (!string.IsNullOrEmpty(txtValor.Text)) || (!string.IsNullOrEmpty(cboServico.Text)) || (!string.IsNullOrEmpty(cboTipo.Text)))
            {
                conexao con = new conexao();
                con.getConnection();
                financeiro fin = new financeiro();
                fin.data_lancamento = Data_Lancamento.Value;
                fin.descricao = txtDescricao.Text;
                fin.servico = cboServico.Text;
                fin.tipo = cboTipo.Text;
                fin.valor = Convert.ToDecimal(txtValor.Text);
                fin.pgto = chkPagamento.Checked;
                if (fin.cadastrar(fin, con) == true)
                {
                    MessageBox.Show("Cadastrado com sucesso!");
                    AtualizarGrid();
                    LimparCampos();
                }
            }
            else
            {
                MessageBox.Show("Informações insuficientes.");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conexao con = new conexao();
            con.getConnection();
            dataGridView1.DataSource = con.obterdados("select * from financeiro");
            cboServico.Items.Add("salário");
            cboServico.Items.Add("despesas");
            cboTipo.Items.Add("entrada");
            cboTipo.Items.Add("saída");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            conexao conexao = new conexao();
            conexao.getConnection();
            financeiro financeiro = new financeiro();
            financeiro.codigo_lancamento = Convert.ToInt32(txtCodigo.Text);
            financeiro.servico = cboServico.Text;
            financeiro.tipo = cboTipo.Text;
            financeiro.valor = decimal.Parse(txtValor.Text);
            financeiro.pgto = chkPagamento.Checked;
            financeiro.descricao = txtDescricao.Text;
            financeiro.data_lancamento = Data_Lancamento.Value;
            if (financeiro.editar(financeiro, conexao) == true)
            {
                MessageBox.Show("Editado com sucesso");
                AtualizarGrid();
                LimparCampos();
            }
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtValor.Clear();
            txtDescricao.Clear();
            cboServico.SelectedIndex = -1;
            cboTipo.SelectedIndex = -1;
            chkPagamento.Checked = false;
        }

        private void AtualizarGrid()
        {
            try
            {
                conexao con = new conexao();
                con.getConnection();
                dataGridView1.DataSource = con.obterdados("select * from financeiro");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar grid: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int codigo = 0;
            codigo = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            txtCodigo.Text = codigo.ToString();
            txtDescricao.Text = dataGridView1.Rows[e.RowIndex].Cells["descricao"].Value.ToString();
            int valor = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["valor"].Value);
            txtValor.Text = valor.ToString();
            cboTipo.Text = dataGridView1.Rows[e.RowIndex].Cells["tipo"].Value.ToString();
            cboServico.Text = dataGridView1.Rows[e.RowIndex].Cells["servico"].Value.ToString();
            bool pago = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells["pgto"].Value.ToString());
            if (pago == true)
            {
                chkPagamento.Checked = true;
            }
            else { chkPagamento.Checked = false; }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text != "")
            {
                conexao conexao = new conexao();
                conexao.getConnection();
                financeiro financeiro = new financeiro();
                financeiro.codigo_lancamento = Convert.ToInt32(txtCodigo.Text);
                if (financeiro.excluir(financeiro, conexao) == true)
                {
                    MessageBox.Show("Excluído com sucesso");
                    AtualizarGrid();
                    LimparCampos();
                }
            }
            else
            {
                MessageBox.Show("Informe o código do lançamento para excluir.");
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            conexao con = new conexao();
            con.getConnection();
            if (!string.IsNullOrEmpty(txtPesquisar.Text))
            {
                dataGridView1.DataSource = con.obterdados("select * from financeiro");

            }
            else
            {
                dataGridView1.DataSource = con.obterdados("select * from financeiro where descricao like '%" + txtPesquisar.Text + "&'");
            }
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            FrmRelatorio frmRelatorio = new FrmRelatorio();
            frmRelatorio.ShowDialog();
        }
    }
}
