using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    public class ListaTimes
    {
        private NodoTime inicio = null;
        private NodoTime fim = null;
        private int quantidade = 0;

        public int Quantidade
        {
            get { return quantidade; }
            private set { quantidade = value; }
        }

        private void InserirNaPosicao(NodoTime anterior, Time time)
        {
            try
            {
                PesquisarNomeTime(time.NomeTime);
                throw new Exception("Já existe um time com esse nome");
            }
            catch (Exception erro)
            {
                if (erro.Message == "Já existe um time com esse nome")
                    throw new Exception("Já existe um time com esse nome");
            }

            NodoTime novoNodo = new NodoTime();
            novoNodo.Time = time;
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

            Quantidade++;
        }

        public void InserirNoInicio(Time time)
        {
            InserirNaPosicao(null, time);
        }

        public void InserirNoFim(Time time)
        {
            if (Quantidade == 0)
                InserirNoInicio(time);
            else
                InserirNaPosicao(fim, time);
        }

        public void InserirNaPosicao(Time time, int posicao)
        {
            if (posicao > Quantidade || posicao < 0)
                throw new Exception("Não foi possível inserir");


            if (posicao == 0) //Verificará se a lista está vazia
                InserirNoInicio(time); //Insere o primeiro elemento da lista
            else
            {
                NodoTime nodoAux = inicio; //Posição zero é o inicio e é por isso que o for começa do 1
                for (int i = 1; i < posicao; i++) //Pesquisa qual é o elemento anterior a posição que quer inserir o novo elemento
                    nodoAux = nodoAux.Proximo;
                InserirNaPosicao(nodoAux, time);
            }
        }

        public Time RemoverInicio()
        {
            return RemoverDaPosicao(0);
        }

        public Time RemoverFim()
        {
            if (Quantidade == 0)
                throw new Exception("Não é possível remover");

            int posicao = 0;
            NodoTime aux = inicio;
            while (aux.Proximo != null)
            {
                aux = aux.Proximo;
                posicao++;
            }
            return RemoverDaPosicao(posicao);
        }

        public Time RemoverDaPosicao(int posicao)
        {
            if (posicao >= Quantidade || posicao < 0 || Quantidade == 0)
                throw new Exception("Não é possível remover");

            Time removido = inicio.Time;

            if (posicao == 0)
                inicio = inicio.Proximo;
            else
            {   //descobre qual é o nodo anterior que será excluido
                NodoTime aux = inicio;
                for (int i = 1; i < posicao; i++)
                    aux = aux.Proximo;

                removido = aux.Proximo.Time;
                aux.Proximo = aux.Proximo.Proximo;

                if (posicao == Quantidade - 1)
                    fim = aux;
            }

            Quantidade--;
            return removido;
        }

        public string Listar()
        {
            string conteudo = "";
            if (Quantidade == 0)
                return conteudo;

            NodoTime aux = inicio;
            while (aux != null)
            {
                conteudo += aux.Time.NomeTime + "|" +
                    aux.Time.Treinador + "&" +
                    aux.Time.ListaJogadores.ListarJogadores() +
                    Environment.NewLine;
                aux = aux.Proximo;
            }

            return conteudo.Trim();
        }

        public Time PesquisarNomeTime(string nomeTime)
        {
            NodoTime aux = inicio;
            //O(n)
            for (int i = 0; i < Quantidade; i++)
                if (aux.Time.NomeTime.ToUpper() != nomeTime.ToUpper()) //Pesquisa qual é o nodo que tem o valor
                    aux = aux.Proximo;
                else
                    return aux.Time;

            throw new Exception("Time não encontrado");
        }

        public Time PesquisarTreinadorTime(string treinador)
        {
            NodoTime aux = inicio;
            //O(n)
            for (int i = 0; i < Quantidade; i++)
                if (aux.Time.Treinador.ToUpper() != treinador.ToUpper()) //Pesquisa qual é o nodo que tem o valor
                    aux = aux.Proximo;
                else
                    return aux.Time;

            throw new Exception("Time não encontrado");
        }

        public Time PesquisarValor(int posicao)
        {
            if (posicao >= Quantidade || posicao < 0 || Quantidade == 0)
                throw new Exception("Não foi possível Pesquisar");

            NodoTime aux = inicio;

            for (int i = 0; i < posicao; i++)
                aux = aux.Proximo;

            return aux.Time;
        }

        public int PesquisarPosicaoValor(string valor)
        {
            if (string.IsNullOrEmpty(valor) || Quantidade == 0)
                throw new Exception("Não foi possível Pesquisar");

            NodoTime aux = inicio;

            for (int i = 0; i < Quantidade; i++)
                if (aux.Time.NomeTime.ToUpper() != valor.ToUpper()) //Pesquisa qual é o nodo que tem o valor
                    aux = aux.Proximo;
                else
                    return i;

            throw new Exception("Time não encontrado");
        }

        public Time PesquisarValorFim()
        {
            if (Quantidade == 0)
                throw new Exception("Não foi possível pesquisar");
            return fim.Time;
        }

        public Time PesquisarValorInicio()
        {
            if (Quantidade == 0)
                throw new Exception("Não foi possível pesquisar");
            return inicio.Time;
        }
    }
}
