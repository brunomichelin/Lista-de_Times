using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    public class Time
    {
        private string nomeTime;
        private string treinador;
        ListaJogadores listaJogadores = new ListaJogadores();

        public string NomeTime
        {
            get { return nomeTime; }
            set { nomeTime = value; }
        }

        public string Treinador
        {
            get { return treinador; }
            set { treinador = value; }
        }

        public ListaJogadores ListaJogadores
        {
            get { return listaJogadores; }
            set { listaJogadores = value; }
        }

        public Time(string nome, string treinador)
        {
            NomeTime = nome;
            Treinador = treinador;
        }
    }
}
