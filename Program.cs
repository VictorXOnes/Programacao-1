//Declare variáveis de todos os tipos primitivos com uma inicialização constante:

using AulaPratica1;
using System;
internal class Program
{
    private static void Main(string[] args)
    {
        //Tipo Int
        int int1 = 10;
        Console.WriteLine($"{int1}");

        //Tipo Bool
        bool bool1 = true;
        bool bool2 = false;
        Console.WriteLine($"{bool1} + {bool2}");

        //Tipo Char
        char c1 = 'a';
        Console.WriteLine(c1);

        //Tipo Long
        long long1 = 1000000000;
        Console.WriteLine($"Long: {long1}");

        //Tipo Decimal
        decimal decimal1 = 1.12m;
        Console.WriteLine($"Decimal: {decimal1}");

        //Tipo Float
        float float1 = 12.45f;
        Console.WriteLine($"Float: {float1}");

        Console.WriteLine("#######################################################################\r\n");
        Console.WriteLine("Tipos references types");

        object obj1 = new object();
        var obj2 = new object();

        var obj3 = obj2;
        Console.WriteLine("Comparando objs");
        Console.WriteLine($"{obj1.GetType().Name} | {obj2.GetType().Name} | {obj3.GetType().Name}");
        Console.WriteLine($"{obj2 == obj3}");

        Console.WriteLine("#######################################################################\r\n");

        var s1 = new string('a', 5);
        string s2 = new string(new char[5] { 'a', 'a', 'a', 'a', 'a' });

        Console.WriteLine($"{s1 == s2}");

        string s3 = string.Concat((new char[5] { 'a', 'a', 'a', 'a', 'a' }).AsEnumerable());

        var s4 = $"{s3} string 3";
        Console.WriteLine(s4);

        Console.WriteLine("#######################################################################\r\n");

        ClasseCompareString compare1 = new ClasseCompareString()
        {
            testeComparacao = "123"
        };
        var compare2 = new ClasseCompareString()
        {
            testeComparacao = "123"
        };

        Console.WriteLine("Comparando com == e com equals");
        Console.WriteLine($"{compare1 == compare2}");
        Console.WriteLine($"{compare1.testeComparacao == compare2.testeComparacao}");
        Console.WriteLine($"{compare1.testeComparacao.Equals(compare2.testeComparacao)}");

        Console.WriteLine("#######################################################################\r\n");

        ClasseComplexa classeComplexa = new ClasseComplexa();
        classeComplexa.PropInterface = "123";

        IImprimirValores interfaceX = classeComplexa;

        Console.WriteLine($"{interfaceX.PropInterface}");

        Console.WriteLine("#######################################################################\r\n");

        IDivisor divisorCalculadora = new DivisorCalc();

        Console.WriteLine("Digite 'S' para SAIR a qualquer momento");
        string valorLido = string.Empty;
        int a;
        int b;
        string valorSaida = "S";

        do
        {
            //A
            Console.WriteLine("Digite o valor A: ");

            valorLido = Console.ReadLine();
            if (valorSaida.Equals(valorLido))
                break;

            try
            {
                a = int.Parse(valorLido);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao converter o valor lido para int. Valor: {valorLido}. Erro: {ex.Message}");
                continue;
            }

            //B
            Console.WriteLine("Digite o valor B: ");

            valorLido = Console.ReadLine();
            if (valorSaida.Equals(valorLido))
                break;

            try
            {
                b = int.Parse(valorLido);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao converter o valor lido para int. Valor: {valorLido}. Erro: {ex.Message}");
                continue;
            }

            //Resultado

            try
            {
                var resultado = divisorCalculadora.Dividir(a, b);
                Console.WriteLine("Resultado");
                Console.WriteLine(resultado);
            }

            catch (DivideByZeroException)
            {
                Console.WriteLine("Divisão por zero detectada. Reiniciando processo");
            }

        } while (valorSaida.Equals(valorLido) == false);
    }
}