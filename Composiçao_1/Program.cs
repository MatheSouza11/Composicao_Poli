using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composiçao_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.LigarComputador();
        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador iniciado");
            }

        }
            public class Computador
            {
                public Processador Processador;

                public Computador ()
                {
                    Processador = new Processador ();
                }

                public void LigarComputador()
                {
                    Processador.Iniciar();

                }
                
            }

        

    }
}
