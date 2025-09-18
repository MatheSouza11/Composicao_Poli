using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Overload
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operacoes operacoes = new Operacoes();
            operacoes.Multiplica(10, 5);
            operacoes.Multiplica(10, 5, 2);
            operacoes.Multiplica(10, 5, 2, 30);


        }
        public class Operacoes
        {  
            public void Multiplica(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Multiplica(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Multiplica(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }

    }
}
