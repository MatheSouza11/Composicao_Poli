using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Engenheiro engenheiro = new Engenheiro();
            professor.Trabalhar();
            engenheiro.Trabalhar();



        }

        public class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine("Exerce uma funçao");
            }
        }
        public class Professor : Funcionario
        {       
            public override void Trabalhar()
            {
                Console.WriteLine("O professor ensina ");
            }
        }
        public class Engenheiro : Funcionario
        {         
            public override void Trabalhar()
            {
                Console.WriteLine("Projeta a casa");
            }
        }







    }
}
