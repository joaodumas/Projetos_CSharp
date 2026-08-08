namespace Calculadora2;

class Program
{
    static void Main(string[] args)
    {
        int opcao;
        double op1, op2, result;

        opcao = EntrarOpcao();

        op1 = EntrarOperando("Digite o primeiro número: ");
        op2 = EntrarOperando("Digite o segundo número: ");

        switch (opcao)
        {
            case 1:
                Somar(op1, op2);
                break;
            case 2:
                Subtrair(op1, op2);
                break;
            case 3:
                Multiplicar(op1, op2);
                break;
            case 4:
                if (op2 > 0)
                {
                    Dividir(op1, op2);
                }
                else if (op2 == 0)
                {
                    Console.WriteLine("Operação inválida. Divisão por zero");
                }

                break;
            default:
                Console.WriteLine("Erro: opção inválida");
                break;
        }
    }
    public static int EntrarOpcao()
    {
        int opcao;
    
        Console.WriteLine("--- Calculadora ---");
        Console.WriteLine("[1] - Soma");
        Console.WriteLine("[2] - Subtração");
        Console.WriteLine("[3] - Multiplicação");
        Console.WriteLine("[4] - Divisão");
        Console.Write("Entre com uma opção: ");
    
        opcao = int.Parse(Console.ReadLine());
        return opcao;
                
    }

    public static double EntrarOperando(string msg)
    {
        double operando;

        Console.WriteLine(msg);
        operando = double.Parse(Console.ReadLine());
        return operando;
    }

    public static void Somar(double op1, double op2)
    {
        double result = op1 + op2;
        Console.WriteLine($"Soma de {op1 } + {op2} = {result}");
    }

    public static void Subtrair(double op1, double op2)
    {
        double result = op1 - op2;
        Console.WriteLine($"Subtracão de {op1 } - {op2} = {result}");
    }
    public static void Multiplicar(double op1, double op2)
    {
        double result = op1 * op2;
        Console.WriteLine($"Multiplicação de {op1 } x {op2} = {result}");
    }
    public static void Dividir(double op1, double op2)
    {
        double result = op1 / op2;
        Console.WriteLine($"Divisão de {op1} / {op2} = {result}");
    }
}

    