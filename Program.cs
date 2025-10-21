Console.Clear();
double n1, n2, operacao;
do
{
    Console.WriteLine("-------------");
    Console.WriteLine("");
    Console.WriteLine("Calculadora");
    Console.WriteLine("");
    Console.WriteLine("-------------");

    Console.WriteLine("Escolha uma operação");
    Console.WriteLine();
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtracao");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("0 - Sair");

    Console.WriteLine("");
    operacao = double.Parse(Console.ReadLine());

    Console.WriteLine("Digite o Primeiro numero");
    n1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o Segundo numero");
    n2 = double.Parse(Console.ReadLine());

    switch (operacao)
    {
        case 1:
            soma();
            break;
        case 2:
            subtração();
            break;
        case 3:
            multiplicação();
            break;
        case 4:
            divisão();
            break;
        case 0:
        default:
            sair();
            break;

    }
    Thread.Sleep(1000);

    while (operacao != 0) ;



    void sair()
    {
        Console.WriteLine("");
        Console.WriteLine("-------------------------");
        Console.WriteLine("  Obrigado por usar ");
        Console.WriteLine("-------------------------");
        Console.WriteLine("");
    }

    void soma()
    {
        double resultado = n1 + n2;
        Console.WriteLine((n1) + " + " + (n2) + " = " + (resultado));
    }

    void subtração()
    {
        double resultado = n1 - n2;
        Console.WriteLine((n1) + " - " + (n2) + " = " + (resultado));
    }

    void multiplicação()
    {
        double resultado = n1 * n2;
        Console.WriteLine((n1) + " * " + (n2) + " = " + (resultado));
    }

    void divisão()
    {
        if (n2 == 0 || n1 == 0)
        {
            Console.WriteLine("ERRO: IMPOSSÍVEL DIVIDIR POR 0");
        }
        else
        {
            double resultado = n1 / n2;
            Console.WriteLine((n1) + " / " + (n2) + " = " + (resultado));
        }
    }


} while (operacao != 0);