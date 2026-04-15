using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            do
            {
                
            } while (true);
            Console.WriteLine("======================Calculadora======================");
            Console.WriteLine("Qual operação deseja realizar?");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("=======================================================");
            Console.WriteLine("Digite a operação desejada: ");
            bool sucesso = int.TryParse(Console.ReadLine(), out int operacao);
            if (!sucesso)
            {
                Console.WriteLine("Operação inválida");
            }

        }
    }
}