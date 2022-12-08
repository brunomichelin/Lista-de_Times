using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    class NodoJogador
    {
        private Jogador jogador;
        private NodoJogador proximo;

        internal Jogador Jogador
        {
            get { return jogador; }
            set { jogador = value; }
        }

        internal NodoJogador Proximo
        {
            get { return proximo; }
            set { proximo = value; }
        }
    }
}
