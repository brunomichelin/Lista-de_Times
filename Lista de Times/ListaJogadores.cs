using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    public class ListaJogadores
    {
        private NodoJogador inicio = null;
        private NodoJogador fim = null;
        private int quantidade = 0;

        public int Quantidade
        {
            get { return quantidade; }
            private set
            {
                if (Quantidade < 11)
                    quantidade = value;
                else
                    throw new Exception("Só pode colocar 11 jogadores");
            }
        }

        private void InserirNaPosicao(NodoJogador anterior, Jogador jogador)
        {
            Quantidade++;

            NodoJogador novoNodo = new NodoJogador();
            novoNodo.Jogador = jogador;
            if (anterior == null) //Verá se ele irá inserir no começo da lista
                if (Quantidade == 0) //verá se a lista está vazia
                    fim = inicio = novoNodo; //insere o primeiro elemento da lista
                else
                { //se não faz o novo elemento apontar para o inicio passado e o novo inicio é o novo elemento
                    novoNodo.Proximo = inicio; //Apontar para o inicio passado da lista
                    inicio = novoNodo; //Novo Inicio da lista o proximo dela é o inicio passado
                }
            else
            {
                novoNodo.Proximo = anterior.Proximo; //Irá pegar o novo elemento e o proximo dele é o proximo do elemento passado
                anterior.Proximo = novoNodo; //E o elemento passado, o próximo dele será o novo elemento criado
                if (novoNodo.Proximo == null)
                    fim = novoNodo;
            }
        }

        public void InserirNoInicio(Jogador jogador)
        {
            InserirNaPosicao(null, jogador);
        }

        public void InserirNoFim(Jogador jogador)
        {
            if (Quantidade == 0)
                InserirNoInicio(jogador);
            else
                InserirNaPosicao(fim, jogador);
        }

        public void InserirNaPosicao(Jogador jogador, int posicao)
        {
            if (posicao > Quantidade || posicao < 0)
                throw new Exception("Não foi possível inserir");


            if (posicao == 0) //Verificará se a lista está vazia
                InserirNoInicio(jogador); //Insere o primeiro elemento da lista
            else
            {
                NodoJogador nodoAux = inicio; //Posição zero é o inicio e é por isso que o for começa do 1
                for (int i = 1; i < posicao; i++) //Pesquisa qual é o elemento anterior a posição que quer inserir o novo elemento
                    nodoAux = nodoAux.Proximo;
                InserirNaPosicao(nodoAux, jogador);
            }
        }

        public Jogador RemoverInicio()
        {
            return RemoverDaPosicao(0);
        }

        public Jogador RemoverFim()
        {
            if (Quantidade == 0)
                throw new Exception("Não é possível remover");

            int posicao = 0;
            NodoJogador aux = inicio;
            while (aux.Proximo != null)
            {
                aux = aux.Proximo;
                posicao++;
            }
            return RemoverDaPosicao(posicao);
        }

        public Jogador RemoverDaPosicao(int posicao)
        {
            if (posicao >= Quantidade || posicao < 0 || Quantidade == 0)
                throw new Exception("Não é possível remover");

            Jogador removido = inicio.Jogador;

            if (posicao == 0)
                inicio = inicio.Proximo;
            else
            {   //descobre qual é o nodo anterior que será excluido
                NodoJogador aux = inicio;
                for (int i = 1; i < posicao; i++)
                    aux = aux.Proximo;

                removido = aux.Proximo.Jogador;
                aux.Proximo = aux.Proximo.Proximo;

                if (posicao == Quantidade - 1)
                    fim = aux;
            }

            Quantidade--;
            return removido;
        }

        public string ListarJogadores()
        {
            string conteudo = "";

            if (Quantidade == 0)
                return conteudo;

            NodoJogador aux = inicio;
            while (aux != null)
            {
                conteudo += aux.Jogador.NomeJogador + "*" +
                    aux.Jogador.NumeroCamisa + ((aux.Proximo != null) ? "|" : "");
                aux = aux.Proximo;
            }

            return conteudo.Trim();
        }

        public Jogador PesquisarNomeJogador(string nomeJogador)
        {
            NodoJogador aux = inicio;
            //O(n)
            for (int i = 0; i < Quantidade; i++)
                if (aux.Jogador.NomeJogador != nomeJogador) //Pesquisa qual é o nodo que tem o valor
                    aux = aux.Proximo;
                else
                    return aux.Jogador;

            throw new Exception("Jogador não encontrado");
        }

        public Jogador PesquisarNumeroCamisa(int numeroCamisa)
        {
            NodoJogador aux = inicio;
            //O(n)
            for (int i = 0; i < Quantidade; i++)
                if (aux.Jogador.NumeroCamisa != numeroCamisa) //Pesquisa qual é o nodo que tem o valor
                    aux = aux.Proximo;
                else
                    return aux.Jogador;

            throw new Exception("Jogador não encontrado");
        }

        public Jogador PesquisarJogadorPosicao(int posicao)
        {
            if (posicao >= Quantidade || posicao < 0 || Quantidade == 0)
                throw new Exception("Não foi possível Pesquisar");

            NodoJogador aux = inicio;

            for (int i = 0; i < posicao; i++)
                aux = aux.Proximo;

            return aux.Jogador;
        }

        public Jogador PesquisarValorFim()
        {
            if (Quantidade == 0)
                throw new Exception("Não foi possível pesquisar");
            return fim.Jogador;
        }

        public Jogador PesquisarValorInicio()
        {
            if (Quantidade == 0)
                throw new Exception("Não foi possível pesquisar");
            return inicio.Jogador;
        }
    }
}
