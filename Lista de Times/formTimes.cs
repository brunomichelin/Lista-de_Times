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
    public partial class formTimes : Form
    {
        ListaTimes listaTimes;

        public formTimes()
        {
            InitializeComponent();
        }

        private void formTimes_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void formTimes_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        public void CarregarDados()
        {
            listaTimes = new ListaTimes();
            
            for (int i = (cmbCadTimeJogador.Items.Count - 1); i > -1; i--)
                cmbCadTimeJogador.Items.RemoveAt(i);

            cmbCadTimeJogador.Items.Add("Escolha um Time...");
            cmbCadTimeJogador.SelectedIndex = 0;
            try
            {
                if (File.Exists("Times.txt"))
                {
                    string[] linhas = File.ReadAllLines("Times.txt", Encoding.UTF8);
                    //O(n²)
                    for (int i = 0; i < linhas.Length; i++)
                    {
                        string[] timeJogadores = linhas[i].Split('&');
                        string[] timeLinha = timeJogadores[0].Split('|');
                        string[] jogadoresLinha = timeJogadores[1].Split('|');

                        Time time = (new Time(timeLinha[0], timeLinha[1]));

                        ListaJogadores listaJog = new ListaJogadores();
                        for (int j = 0; j < jogadoresLinha.Length; j++)
                        {
                            string[] jogador = jogadoresLinha[j].Split('*');

                            listaJog.InserirNoFim(new Jogador(jogador[0],
                                int.Parse(jogador[1])));
                        }

                        time.ListaJogadores = listaJog;

                        cmbCadTimeJogador.Items.Add(time.NomeTime);

                        listaTimes.InserirNoFim(time);
                    }

                    MessageBox.Show("Carregou com sucesso");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro no carregamento:\n" + erro.Message);
            }
        }

        private void btnCadTime_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCadNomeTime.Text.Trim()))
                if (!string.IsNullOrEmpty(txtCadTreinadorTime.Text.Trim()))
                {
                    try
                    {
                        listaTimes.InserirNoFim(new Time(txtCadNomeTime.Text.Trim(),
                            txtCadTreinadorTime.Text.Trim()));

                        cmbCadTimeJogador.Items.Add(listaTimes.PesquisarValorFim().NomeTime);
                    }
                    catch (Exception erro)
                    {
                        MessageBox.Show(erro.Message);
                    }
                }
                else
                    MessageBox.Show("Não deixe o campo treinador em branco");
            else
                MessageBox.Show("Não deixe o campo nome do time em branco");
        }

        private void btnCadJogador_Click(object sender, EventArgs e)
        {
            int num;
            if (cmbCadTimeJogador.SelectedIndex > 0)
                if (!string.IsNullOrEmpty(txtCadNomeJogador.Text.Trim()))
                    if (int.TryParse(txtCadNumJogador.Text.Trim(), out num))
                    {
                        try
                        {
                            Time time = listaTimes.PesquisarNomeTime(cmbCadTimeJogador.SelectedItem.ToString());
                            time.ListaJogadores.InserirNoFim(
                                new Jogador(txtCadNomeJogador.Text.Trim(), num));
                        }
                        catch (Exception erro)
                        {
                            MessageBox.Show(erro.Message);
                        }
                    }
                    else
                        MessageBox.Show("Não deixe o campo número do jogador em branco");
                else
                    MessageBox.Show("Não deixe o campo nome do jogador em branco");
            else
                MessageBox.Show("Escolha um time para este jogador");
        }

        private void btnConsTimes_Click(object sender, EventArgs e)
        {
            formConsulta fCons = new formConsulta(ref listaTimes);
            Hide();
            fCons.ShowDialog();
            CarregarDados();
            Show();
        }

        private void btnSalvarTimes_Click(object sender, EventArgs e)
        {
            File.WriteAllText("Times.txt", listaTimes.Listar(), Encoding.UTF8);
        }
    }
}
