namespace gerenciamento
{
    partial class FrmRelatorio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary> 
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnExcel = new Button();
            btnPDF = new Button();
            btnGrafico = new Button();
            fluxoDeCaixa = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)fluxoDeCaixa).BeginInit();
            SuspendLayout();
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(59, 259);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(75, 23);
            btnExcel.TabIndex = 0;
            btnExcel.Text = "Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(59, 304);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(75, 23);
            btnPDF.TabIndex = 1;
            btnPDF.Text = "PDF";
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click;
            // 
            // btnGrafico
            // 
            btnGrafico.Location = new Point(59, 342);
            btnGrafico.Name = "btnGrafico";
            btnGrafico.Size = new Size(75, 23);
            btnGrafico.TabIndex = 2;
            btnGrafico.Text = "Gráfico";
            btnGrafico.UseVisualStyleBackColor = true;
            btnGrafico.Click += btnGrafico_Click;
            // 
            // fluxoDeCaixa
            // 
            fluxoDeCaixa.Location = new Point(158, 10);
            fluxoDeCaixa.Name = "fluxoDeCaixa";
            fluxoDeCaixa.Size = new Size(612, 300);
            fluxoDeCaixa.TabIndex = 3;
            fluxoDeCaixa.Text = "Fluxo de Caixa";
            // 
            // FrmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(fluxoDeCaixa);
            Controls.Add(btnGrafico);
            Controls.Add(btnPDF);
            Controls.Add(btnExcel);
            Name = "FrmRelatorio";
            Text = "FrmRelatorio";
            Load += FrmRelatorio_Load;
            ((System.ComponentModel.ISupportInitialize)fluxoDeCaixa).EndInit();
            ResumeLayout(false);
        }


        #endregion

        private Button btnExcel;
        private Button btnPDF;
        private Button btnGrafico;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFluxoDeCaixa;
        private System.Windows.Forms.DataVisualization.Charting.Chart fluxoDeCaixa;
    }
}