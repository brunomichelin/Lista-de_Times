namespace Lista_de_Times
{
    partial class formTimes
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
            this.grbCadTimes = new System.Windows.Forms.GroupBox();
            this.btnCadTime = new System.Windows.Forms.Button();
            this.txtCadTreinadorTime = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCadNomeTime = new System.Windows.Forms.TextBox();
            this.grbCadJogadores = new System.Windows.Forms.GroupBox();
            this.btnCadJogador = new System.Windows.Forms.Button();
            this.cmbCadTimeJogador = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCadNumJogador = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCadNomeJogador = new System.Windows.Forms.TextBox();
            this.btnConsTimes = new System.Windows.Forms.Button();
            this.btnSalvarTimes = new System.Windows.Forms.Button();
            this.grbCadTimes.SuspendLayout();
            this.grbCadJogadores.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbCadTimes
            // 
            this.grbCadTimes.Controls.Add(this.btnCadTime);
            this.grbCadTimes.Controls.Add(this.txtCadTreinadorTime);
            this.grbCadTimes.Controls.Add(this.label2);
            this.grbCadTimes.Controls.Add(this.label1);
            this.grbCadTimes.Controls.Add(this.txtCadNomeTime);
            this.grbCadTimes.Location = new System.Drawing.Point(12, 12);
            this.grbCadTimes.Name = "grbCadTimes";
            this.grbCadTimes.Size = new System.Drawing.Size(217, 100);
            this.grbCadTimes.TabIndex = 0;
            this.grbCadTimes.TabStop = false;
            this.grbCadTimes.Text = "Cadastro de Time";
            // 
            // btnCadTime
            // 
            this.btnCadTime.Location = new System.Drawing.Point(67, 71);
            this.btnCadTime.Name = "btnCadTime";
            this.btnCadTime.Size = new System.Drawing.Size(144, 23);
            this.btnCadTime.TabIndex = 4;
            this.btnCadTime.Text = "Cadastrar Time";
            this.btnCadTime.UseVisualStyleBackColor = true;
            this.btnCadTime.Click += new System.EventHandler(this.btnCadTime_Click);
            // 
            // txtCadTreinadorTime
            // 
            this.txtCadTreinadorTime.Location = new System.Drawing.Point(67, 45);
            this.txtCadTreinadorTime.Name = "txtCadTreinadorTime";
            this.txtCadTreinadorTime.Size = new System.Drawing.Size(144, 20);
            this.txtCadTreinadorTime.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Treinador:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome:";
            // 
            // txtCadNomeTime
            // 
            this.txtCadNomeTime.Location = new System.Drawing.Point(67, 19);
            this.txtCadNomeTime.Name = "txtCadNomeTime";
            this.txtCadNomeTime.Size = new System.Drawing.Size(144, 20);
            this.txtCadNomeTime.TabIndex = 1;
            // 
            // grbCadJogadores
            // 
            this.grbCadJogadores.Controls.Add(this.btnCadJogador);
            this.grbCadJogadores.Controls.Add(this.cmbCadTimeJogador);
            this.grbCadJogadores.Controls.Add(this.label5);
            this.grbCadJogadores.Controls.Add(this.txtCadNumJogador);
            this.grbCadJogadores.Controls.Add(this.label4);
            this.grbCadJogadores.Controls.Add(this.label3);
            this.grbCadJogadores.Controls.Add(this.txtCadNomeJogador);
            this.grbCadJogadores.Location = new System.Drawing.Point(12, 118);
            this.grbCadJogadores.Name = "grbCadJogadores";
            this.grbCadJogadores.Size = new System.Drawing.Size(217, 127);
            this.grbCadJogadores.TabIndex = 1;
            this.grbCadJogadores.TabStop = false;
            this.grbCadJogadores.Text = "Cadastro de Jogador";
            // 
            // btnCadJogador
            // 
            this.btnCadJogador.Location = new System.Drawing.Point(59, 98);
            this.btnCadJogador.Name = "btnCadJogador";
            this.btnCadJogador.Size = new System.Drawing.Size(152, 23);
            this.btnCadJogador.TabIndex = 6;
            this.btnCadJogador.Text = "Cadastrar Jogador";
            this.btnCadJogador.UseVisualStyleBackColor = true;
            this.btnCadJogador.Click += new System.EventHandler(this.btnCadJogador_Click);
            // 
            // cmbCadTimeJogador
            // 
            this.cmbCadTimeJogador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCadTimeJogador.FormattingEnabled = true;
            this.cmbCadTimeJogador.Location = new System.Drawing.Point(59, 19);
            this.cmbCadTimeJogador.Name = "cmbCadTimeJogador";
            this.cmbCadTimeJogador.Size = new System.Drawing.Size(152, 21);
            this.cmbCadTimeJogador.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Time:";
            // 
            // txtCadNumJogador
            // 
            this.txtCadNumJogador.Location = new System.Drawing.Point(59, 72);
            this.txtCadNumJogador.Name = "txtCadNumJogador";
            this.txtCadNumJogador.Size = new System.Drawing.Size(152, 20);
            this.txtCadNumJogador.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Nome:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Número:";
            // 
            // txtCadNomeJogador
            // 
            this.txtCadNomeJogador.Location = new System.Drawing.Point(59, 46);
            this.txtCadNomeJogador.Name = "txtCadNomeJogador";
            this.txtCadNomeJogador.Size = new System.Drawing.Size(152, 20);
            this.txtCadNomeJogador.TabIndex = 3;
            // 
            // btnConsTimes
            // 
            this.btnConsTimes.Location = new System.Drawing.Point(12, 280);
            this.btnConsTimes.Name = "btnConsTimes";
            this.btnConsTimes.Size = new System.Drawing.Size(217, 23);
            this.btnConsTimes.TabIndex = 3;
            this.btnConsTimes.Text = "Consultar Times";
            this.btnConsTimes.UseVisualStyleBackColor = true;
            this.btnConsTimes.Click += new System.EventHandler(this.btnConsTimes_Click);
            // 
            // btnSalvarTimes
            // 
            this.btnSalvarTimes.Location = new System.Drawing.Point(12, 251);
            this.btnSalvarTimes.Name = "btnSalvarTimes";
            this.btnSalvarTimes.Size = new System.Drawing.Size(217, 23);
            this.btnSalvarTimes.TabIndex = 2;
            this.btnSalvarTimes.Text = "Salvar Times";
            this.btnSalvarTimes.UseVisualStyleBackColor = true;
            this.btnSalvarTimes.Click += new System.EventHandler(this.btnSalvarTimes_Click);
            // 
            // formTimes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(241, 315);
            this.Controls.Add(this.btnSalvarTimes);
            this.Controls.Add(this.btnConsTimes);
            this.Controls.Add(this.grbCadJogadores);
            this.Controls.Add(this.grbCadTimes);
            this.MaximizeBox = false;
            this.Name = "formTimes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Times";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.formTimes_FormClosed);
            this.Load += new System.EventHandler(this.formTimes_Load);
            this.grbCadTimes.ResumeLayout(false);
            this.grbCadTimes.PerformLayout();
            this.grbCadJogadores.ResumeLayout(false);
            this.grbCadJogadores.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbCadTimes;
        private System.Windows.Forms.TextBox txtCadTreinadorTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCadNomeTime;
        private System.Windows.Forms.Button btnCadTime;
        private System.Windows.Forms.GroupBox grbCadJogadores;
        private System.Windows.Forms.ComboBox cmbCadTimeJogador;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCadNumJogador;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCadNomeJogador;
        private System.Windows.Forms.Button btnCadJogador;
        private System.Windows.Forms.Button btnConsTimes;
        private System.Windows.Forms.Button btnSalvarTimes;
    }
}