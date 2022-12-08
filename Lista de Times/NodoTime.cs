using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_Times
{
    class NodoTime
    {
        private Time time;
        private NodoTime proximo;

        internal Time Time
        {
            get { return time; }
            set { time = value; }
        }

        internal NodoTime Proximo
        {
            get { return proximo; }
            set { proximo = value; }
        }
    }
}
