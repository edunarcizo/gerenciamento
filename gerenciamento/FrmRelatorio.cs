using gerenciamento.objeto;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Diagnostics;
using System.Windows.Forms.DataVisualization.Charting;

namespace gerenciamento
{
    public partial class FrmRelatorio : Form
    {
        DataTable dtMovimentacao = new DataTable();
        conexao con = new conexao();

        public FrmRelatorio()
        {
            InitializeComponent();
        }

        private void configurarChart()
        {
            fluxoDeCaixa.Titles.Clear();
            fluxoDeCaixa.Series.Clear();
            fluxoDeCaixa.ChartAreas.Clear();

            ChartArea chartArea = new ChartArea();
            fluxoDeCaixa.ChartAreas.Add(chartArea);

            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGreen;
            chartArea.AxisY.LabelStyle.Format = "C2";
            chartArea.AxisY.Title = "Valor (R$)";
            chartArea.AxisX.Title = "Período";

            Series serieEntrada = new Series("Entrada")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Green,
                IsValueShownAsLabel = true,
                LabelFormat = "C2"
            };
            fluxoDeCaixa.Series.Add(serieEntrada);

            Series serieSaida = new Series("Saída")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Red,
                IsValueShownAsLabel = true,
                LabelFormat = "C2"
            };
            fluxoDeCaixa.Series.Add(serieSaida);

            Series serieSaldo = new Series("Saldo")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Blue,
                IsValueShownAsLabel = true,
                LabelFormat = "C2"
            };
            fluxoDeCaixa.Series.Add(serieSaldo);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            string endereco = "RelatorioExcel.csv";
            string pastadestino = Path.Combine(Application.StartupPath, "Relatorio");
            if (!Directory.Exists(pastadestino))
            {
                Directory.CreateDirectory(pastadestino);
            }
            string caminhodestino = Path.Combine(pastadestino, endereco);
            using (StreamWriter writer = new StreamWriter(caminhodestino, false, Encoding.GetEncoding("iso-8859-15")))
            {
                MySqlConnection con = this.con.getConnection();
                writer.WriteLine("Relatório financeiro");
                writer.WriteLine("Data;Valor;Tipo");
                string entrada = @"SELECT data_lancamento, valor, tipo FROM financeiro";
                MySqlCommand cmd = new MySqlCommand(entrada, con);
                con.Open();
                using (IDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        writer.WriteLine($"{reader["data_lancamento"]};{reader["valor"]};{reader["tipo"]}");
                    }
                }
                con.Close();
                MessageBox.Show("Relatório gerado com sucesso", "Atenção");
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            string destinoPDF = Path.Combine(Application.StartupPath, "pdf");
            if (!Directory.Exists(destinoPDF))
            {
                Directory.CreateDirectory(destinoPDF);
            }
            string caminhoPDF = Path.Combine(destinoPDF, "RelatorioFinanceiro.pdf");
            Document doc = new Document(PageSize.A4);
            try
            {
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(caminhoPDF, FileMode.Create));
                doc.Open();

                Paragraph titulo = new Paragraph("Relatório financeiro")
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(titulo);
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph(" "));

                DataTable dt = con.obterdados("SELECT descricao, valor, tipo, data_lancamento, pgto, servico FROM financeiro");
                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 30f, 20f, 20f, 15f, 10f, 15f });
                table.AddCell(new PdfPCell(new Phrase("Descrição")));
                table.AddCell(new PdfPCell(new Phrase("Valor")));
                table.AddCell(new PdfPCell(new Phrase("Tipo")));
                table.AddCell(new PdfPCell(new Phrase("Data Lançamento")));
                table.AddCell(new PdfPCell(new Phrase("Pgto")));
                table.AddCell(new PdfPCell(new Phrase("Serviço")));

                foreach (DataRow row in dt.Rows)
                {
                    table.AddCell(new PdfPCell(new Phrase(row["descricao"].ToString())));
                    table.AddCell(new PdfPCell(new Phrase(row["valor"].ToString())));
                    table.AddCell(new PdfPCell(new Phrase(row["tipo"].ToString())));
                    table.AddCell(new PdfPCell(new Phrase(row["data_lancamento"].ToString())));
                    table.AddCell(new PdfPCell(new Phrase(row["pgto"].ToString())));
                    table.AddCell(new PdfPCell(new Phrase(row["servico"].ToString())));
                }

                doc.Add(table);
                doc.Close();
                MessageBox.Show("PDF gerado com sucesso");
                Process.Start(caminhoPDF);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar PDF: " + ex.Message);
            }
        }

        private void btnGrafico_Click(object sender, EventArgs e)
        {
            configurarChart();
            GerarRelatorio();
            fluxoDeCaixa.Visible = true;
        }

        private void FrmRelatorio_Load(object sender, EventArgs e)
        {
            fluxoDeCaixa.Visible = false;
        }

        private void GerarRelatorio()
        {
            dtMovimentacao = new DataTable();
            try
            {
                string query = @"SELECT data_lancamento, valor, tipo FROM financeiro";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, con.getConnection());
                adapter.Fill(dtMovimentacao);
                ProcessarDadosGraficos(dtMovimentacao);
                MessageBox.Show("Gráfico gerado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message);
            }
        }

        private void ProcessarDadosGraficos(DataTable dados)
        {
            foreach (var series in fluxoDeCaixa.Series)
            {
                series.Points.Clear();
            }

            var grupos = dados.AsEnumerable()
                .GroupBy(row => new
                {
                    Mes = row.Field<DateTime>("data_lancamento").Month,
                    Ano = row.Field<DateTime>("data_lancamento").Year
                })
                .OrderBy(g => g.Key.Ano)
                .ThenBy(g => g.Key.Mes);

            foreach (var grupo in grupos)
            {
                string label = $"{grupo.Key.Mes:D2}/{grupo.Key.Ano}";
                decimal entradas = grupo.Where(r => r.Field<string>("tipo").Trim().ToLower() == "entrada")
                                        .Sum(r => r.Field<decimal>("valor"));
                decimal saidas = grupo.Where(r => r.Field<string>("tipo").Trim().ToLower() == "saída" ||
                                                  r.Field<string>("tipo").Trim().ToLower() == "saida")
                                        .Sum(r => r.Field<decimal>("valor"));
                decimal saldo = entradas - saidas;

                fluxoDeCaixa.Series["Entrada"].Points.AddXY(label, entradas);
                fluxoDeCaixa.Series["Saída"].Points.AddXY(label, saidas);
                fluxoDeCaixa.Series["Saldo"].Points.AddXY(label, saldo);
            }

            fluxoDeCaixa.Titles.Clear();
            fluxoDeCaixa.Titles.Add("Fluxo de Caixa");
        }
    }
}
