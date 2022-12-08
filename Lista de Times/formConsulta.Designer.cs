namespace Lista_de_Times
{
    partial class formConsulta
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
            this.dgvTimes = new System.Windows.Forms.DataGridView();
            this.ColumnNomeTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTreinador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvJogadores = new System.Windows.Forms.DataGridView();
            this.ColumnNomeJogador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnNumCamisa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnApagarTimeSelecionado = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPesqTime = new System.Windows.Forms.TextBox();
            this.btnPesqTime = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJogadores)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTimes
            // 
            this.dgvTimes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTimes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnNomeTime,
            this.ColumnTreinador});
            this.dgvTimes.Location = new System.Drawing.Point(12, 12);
            this.dgvTimes.Name = "dgvTimes";
            this.dgvTimes.Size = new System.Drawing.Size(443, 138);
            this.dgvTimes.TabIndex = 0;
            this.dgvTimes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTimes_CellContentClick);
            this.dgvTimes.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTimes_RowEnter);
            // 
            // ColumnNomeTime
            // 
            this.ColumnNomeTime.HeaderText = "Time";
            this.ColumnNomeTime.Name = "ColumnNomeTime";
            this.ColumnNomeTime.Width = 200;
            // 
            // ColumnTreinador
            // 
            this.ColumnTreinador.HeaderText = "Treinador";
            this.ColumnTreinador.Name = "ColumnTreinador";
            this.ColumnTreinador.Width = 200;
            // 
            // dgvJogadores
            // 
            this.dgvJogadores.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvJogadores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJogadores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnNomeJogador,
            this.ColumnNumCamisa});
            this.dgvJogadores.Location = new System.Drawing.Point(12, 156);
            this.dgvJogadores.Name = "dgvJogadores";
            this.dgvJogadores.Size = new System.Drawing.Size(443, 138);
            this.dgvJogadores.TabIndex = 1;
            // 
            // ColumnNomeJogador
            // 
            this.ColumnNomeJogador.HeaderText = "Nome do Jogador";
            this.ColumnNomeJogador.Name = "ColumnNomeJogador";
            this.ColumnNomeJogador.Width = 300;
            // 
            // ColumnNumCamisa
            // 
            this.ColumnNumCamisa.HeaderText = "Número da Camisa";
            this.ColumnNumCamisa.Name = "ColumnNumCamisa";
            // 
            // btnApagarTimeSelecionado
            // 
            this.btnApagarTimeSelecionado.Location = new System.Drawing.Point(12, 300);
            this.btnApagarTimeSelecionado.Name = "btnApagarTimeSelecionado";
            this.btnApagarTimeSelecionado.Size = new System.Drawing.Size(161, 23);
            this.btnApagarTimeSelecionado.TabIndex = 2;
            this.btnApagarTimeSelecionado.Text = "Apagar Time Selecionado";
            this.btnApagarTimeSelecionado.UseVisualStyleBackColor = true;
            this.btnApagarTimeSelecionado.Click += new System.EventHandler(this.btnApagarTimeSelecionado_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(179, 303);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Time:";
            // 
            // txtPesqTime
            // 
            this.txtPesqTime.Location = new System.Drawing.Point(218, 300);
            this.txtPesqTime.Name = "txtPesqTime";
            this.txtPesqTime.Size = new System.Drawing.Size(100, 20);
            this.txtPesqTime.TabIndex = 4;
            // 
            // btnPesqTime
            // 
            this.btnPesqTime.Location = new System.Drawing.Point(324, 300);
            this.btnPesqTime.Name = "btnPesqTime";
            this.btnPesqTime.Size = new System.Drawing.Size(131, 23);
            this.btnPesqTime.TabIndex = 5;
            this.btnPesqTime.Text = "Pesquisar Time";
            this.btnPesqTime.UseVisualStyleBackColor = true;
            this.btnPesqTime.Click += new System.EventHandler(this.btnPesqTime_Click);
            // 
            // formConsulta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(467, 335);
            this.Controls.Add(this.btnPesqTime);
            this.Controls.Add(this.txtPesqTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnApagarTimeSelecionado);
            this.Controls.Add(this.dgvJogadores);
            this.Controls.Add(this.dgvTimes);
            this.Name = "formConsulta";
            this.Text = "Consulta de Times";
            this.Load += new System.EventHandler(this.formConsulta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJogadores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTimes;
        private System.Windows.Forms.DataGridView dgvJogadores;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNomeTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTreinador;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNomeJogador;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNumCamisa;
        private System.Windows.Forms.Button btnApagarTimeSelecionado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPesqTime;
        private System.Windows.Forms.Button btnPesqTime;
    }
}