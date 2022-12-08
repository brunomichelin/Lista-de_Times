using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    public class Jogador
    {
        private string nomeJogador;
        private int numeroCamisa;

        public string NomeJogador
        {
            get { return nomeJogador; }
            set { nomeJogador = value; }
        }

        public int NumeroCamisa
        {
            get { return numeroCamisa; }
            set { numeroCamisa = value; }
        }

        public Jogador(string nome, int numero)
        {
            NomeJogador = nome;
            NumeroCamisa = numero;
        }
    }
}
