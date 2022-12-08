using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_de_Times
{
    public partial class formConsulta : Form
    {
        ListaTimes listaTimes = new ListaTimes();
        int indiceLinha = -1;

        public formConsulta(ref ListaTimes listaDeTimes)
        {
            listaTimes = listaDeTimes;
            InitializeComponent();
        }

        private void formConsulta_Load(object sender, EventArgs e)
        {
            CarregarTela();
        }

        public void CarregarTela()
        {
            try
            {
                dgvTimes.RowCount = ((listaTimes.Quantidade > 0) ? listaTimes.Quantidade : 1);

                if (listaTimes.Quantidade == 0)
                {
                    dgvJogadores.RowCount = 1;

                    dgvJogadores.Rows[0].Cells[0].Value =
                        dgvJogadores.Rows[0].Cells[1].Value =
                        dgvTimes.Rows[0].Cells[0].Value =
                        dgvTimes.Rows[0].Cells[1].Value = "";
                }

                for (int i = 0; i < listaTimes.Quantidade; i++)
                {
                    Time time = listaTimes.PesquisarValor(i);
                    dgvTimes.Rows[i].Cells[0].Value = time.NomeTime;
                    dgvTimes.Rows[i].Cells[1].Value = time.Treinador;
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void dgvTimes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Time time = listaTimes.PesquisarValor(indiceLinha = e.RowIndex);

                for (int i = 0; i < time.ListaJogadores.Quantidade; i++)
                {
                    Jogador jogador = time.ListaJogadores.PesquisarJogadorPosicao(i);
                    dgvJogadores.Rows[i].Cells[0].Value = jogador.NomeJogador;
                    dgvJogadores.Rows[i].Cells[0].Value = jogador.NumeroCamisa;
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void dgvTimes_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Time time = listaTimes.PesquisarValor(indiceLinha = e.RowIndex);
                dgvJogadores.RowCount = ((time.ListaJogadores.Quantidade > 0) ? time.ListaJogadores.Quantidade : 1);

                for (int i = 0; i < time.ListaJogadores.Quantidade; i++)
                {
                    Jogador jogador = time.ListaJogadores.PesquisarJogadorPosicao(i);
                    dgvJogadores.Rows[i].Cells[0].Value = jogador.NomeJogador;
                    dgvJogadores.Rows[i].Cells[1].Value = jogador.NumeroCamisa;
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void btnApagarTimeSelecionado_Click(object sender, EventArgs e)
        {
            try
            {
                listaTimes.RemoverDaPosicao(indiceLinha);
                CarregarTela();
                File.WriteAllText("Times.txt", listaTimes.Listar(), Encoding.UTF8);
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void btnPesqTime_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtPesqTime.Text.Trim()))
                {
                    indiceLinha = listaTimes.PesquisarPosicaoValor(txtPesqTime.Text.Trim());
                    dgvTimes.CurrentCell = dgvTimes.Rows[indiceLinha].Cells[0];
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }
    }
}
