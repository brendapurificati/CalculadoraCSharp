using System;

namespace Calculadora {
    class Calculadora {
        static void Main() {
            int r1, r2, r3;
            double v1, v2, v3;

            do {
            Console.WriteLine("---------------- Calculadora ----------------");
            Console.WriteLine("| Qual operação deseja realizar? \n| [1] Soma\n| [2] Subtracao\n| [3] Multiplicacao\n| [4] Divisao");
            r1 = int.Parse(Console.ReadLine());
            Console.WriteLine("| A operação será realizada com 2 ou 3 valores? \n| [1] 2 valores\n| [2] 3 valores");
            r2 = int.Parse(Console.ReadLine());

            Console.WriteLine("| Digite o primeiro valor: ");
            v1 = double.Parse(Console.ReadLine());
            Console.WriteLine("| Digite o segundo valor: ");
            v2 = double.Parse(Console.ReadLine());
            if (r2 == 2)
            {
                Console.WriteLine("| Digite o terceiro valor: ");
                v3 = double.Parse(Console.ReadLine());
            }
            else
            {
                v3 = 0;
            }
            
            switch (r1)
            {
                case 1:
                    Console.WriteLine($"| Seu resultado é: {Soma(r2, v1, v2, v3)}");
                break;

                case 2:
                    Console.WriteLine($"| Seu resultado é: {Subt(r2, v1, v2, v3)}");
                break;

                case 3:
                    Console.WriteLine($"| Seu resultado é: {Mult(r2, v1, v2, v3)}");
                break;

                case 4:
                    Console.WriteLine($"| Seu resultado é: {Divi(r2, v1, v2, v3)}");
                break;
                default:
                    Console.WriteLine("Calculo não será executado por valor inválido.");
                break;
            }

            Console.WriteLine("| [1] Calcular outro número \n| [Qualquer outro valor] Sair da Calculadora");
            r3 = int.Parse(Console.ReadLine());

            } while (r3 == 1);

        }

        static double Soma(int opcao, double a, double b, double c)
        {
            if (opcao == 1) {
                return a+b;
            }
            else if (opcao == 2)
            {
                return a+b+c;
            }
            else
            {
                return 0;
            }
        }

        static double Subt(int opcao, double a, double b, double c)
        {
            if (opcao == 1) {
                return a-b;
            }
            else if (opcao == 2)
            {
                return a-b-c;
            }
            else
            {
                return 0;
            }
        }

        static double Mult(int opcao, double a, double b, double c)
        {
            if (opcao == 1) {
                return a*b;
            }
            else if (opcao == 2)
            {
                return a*b*c;
            }
            else
            {
                return 0;
            }
        }

        static double Divi(int opcao, double a, double b, double c)
        {
            if (opcao == 1) {
                return a/b;
            }
            else if (opcao == 2)
            {
                return a/b/c;
            }
            else
            {
                return 0;
            }
        }
    }
}