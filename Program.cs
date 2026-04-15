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
            bool sucesso = false;
            int operacao = 0;
            do
            {
                Console.WriteLine("======================Calculadora======================");
                Console.WriteLine("Qual operação deseja realizar?");
                Console.WriteLine("1 - Adição");
                Console.WriteLine("2 - Subtração");
                Console.WriteLine("3 - Multiplicação");
                Console.WriteLine("4 - Divisão");
                Console.WriteLine("=======================================================");
                Console.WriteLine("Digite a operação desejada: ");
                sucesso = int.TryParse(Console.ReadLine(), out operacao);
                if (!sucesso)
                {
                    Console.WriteLine("Operação inválida");
                }
            } while (!sucesso);

            switch (operacao)
            {
                case 1:
                    Console.WriteLine("Adição");
                    break;
                case 2:
                    Console.WriteLine("Subtração");
                    break;
                case 3:
                    Console.WriteLine("Multiplicação");
                    break;
                case 4:
                    Console.WriteLine("Divisão");
                    break;
                default:
                    Console.WriteLine("Operação inválida");
                    break;
            }
            Console.WriteLine("Digite o primeiro número: ");
            sucesso = double.TryParse(Console.ReadLine(), out double PrimeiroNumero);  
            if(!sucesso)
            {
                Console.WriteLine("Número inválido");
            }
            Console.WriteLine("Digite o segundo número: ");
            sucesso = double.TryParse(Console.ReadLine(), out double SegundoNumero);
            if(!sucesso)
            {
                Console.WriteLine("Número inválido");
            }
            if(operacao == 1)
            {
                Console.WriteLine("A soma de {0} e {1} é {2}", PrimeiroNumero, SegundoNumero, PrimeiroNumero + SegundoNumero);
            }
            else if(operacao == 2)
            {
                Console.WriteLine("A subtração de {0} e {1} é {2}", PrimeiroNumero, SegundoNumero, PrimeiroNumero - SegundoNumero);
            }
            else if(operacao == 3)
            {
                Console.WriteLine("A multiplicação de {0} e {1} é {2}", PrimeiroNumero, SegundoNumero, PrimeiroNumero * SegundoNumero);
            }
            else if(operacao == 4)
            {
                Console.WriteLine("A divisão de {0} e {1} é {2}", PrimeiroNumero, SegundoNumero, PrimeiroNumero / SegundoNumero);
            }
            else
            {
                Console.WriteLine("Operação inválida");
            }
        }
    }
}