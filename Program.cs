using System;

class Program
{
    static void Main()
    {
        bool sair = false;

        while (!sair)
        {
            Console.Clear();

            Console.WriteLine("===== CALCULADORA =====");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Média");
            Console.WriteLine("6 - Dobro");
            Console.WriteLine("7 - Resto da divisão");
            Console.WriteLine("8 - Potência");
            Console.WriteLine("9 - Par ou Ímpar");
            Console.WriteLine("10 - Raiz quadrada");
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha uma opção: ");
            int opcao = int.Parse(Console.ReadLine());

            if (opcao == 0)
            {
                sair = true;
                break;
            }

            double n1, n2, resultado;

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = Soma(n1, n2);

                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case 2:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = Subtracao(n1, n2);

                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case 3:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = Multiplicacao(n1, n2);

                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case 4:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = Divisao(n1, n2);

                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case 5:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = CalcularMedia(n1, n2);

                    Console.WriteLine($"Média: {resultado}");
                    break;

                case 6:
                    Console.Write("Digite um número: ");
                    n1 = double.Parse(Console.ReadLine());

                    resultado = Dobro(n1);

                    Console.WriteLine($"Dobro: {resultado}");
                    break;

                case 7:
                    Console.Write("Digite o primeiro número: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = RestoDivisao(n1, n2);

                    Console.WriteLine($"Resto da divisão: {resultado}");
                    break;

                case 8:
                    Console.Write("Digite a base: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o expoente: ");
                    n2 = double.Parse(Console.ReadLine());

                    resultado = Potencia(n1, n2);

                    Console.WriteLine($"Potência: {resultado}");
                    break;

                case 9:
                    Console.Write("Digite um número inteiro: ");
                    int numero = int.Parse(Console.ReadLine());

                    if (ParOuImpar(numero))
                        Console.WriteLine("Número PAR");
                    else
                        Console.WriteLine("Número ÍMPAR");

                    break;

                case 10:
                    Console.Write("Digite um número: ");
                    n1 = double.Parse(Console.ReadLine());

                    resultado = RaizQuadrada(n1);

                    Console.WriteLine($"Raiz quadrada: {resultado}");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }

    // Métodos básicos
    static double Soma(double n1, double n2)
    {
        return n1 + n2;
    }

    static double Subtracao(double n1, double n2)
    {
        return n1 - n2;
    }

    static double Multiplicacao(double n1, double n2)
    {
        return n1 * n2;
    }

    static double Divisao(double n1, double n2)
    {
        return n1 / n2;
    }

    // Novos métodos
    static double CalcularMedia(double n1, double n2)
    {
        return (n1 + n2) / 2;
    }

    static double Dobro(double n1)
    {
        return n1 * 2;
    }

    static double RestoDivisao(double n1, double n2)
    {
        return n1 % n2;
    }

    // Desafio extra
    static double Potencia(double n1, double n2)
    {
        return Math.Pow(n1, n2);
    }

    static bool ParOuImpar(int numero)
    {
        return numero % 2 == 0;
    }

    static double RaizQuadrada(double numero)
    {
        return Math.Sqrt(numero);
    }
} 
// olá mundo