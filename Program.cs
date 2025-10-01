// 1

void OperacaoBasica()
{
    int a = 20;
    int b = 10;
    Console.WriteLine("Ola Bem vindo as Operacoes Basicas de A e B");
    Console.WriteLine($"O valor inicial de A:{a} e b:{b} ");
    int ResultadoSoma = a + b; 
    Console.WriteLine($"A soma de {a} + {b} = {ResultadoSoma}");

    int ResultadoSubtracao = a - b;
    Console.WriteLine($"A subtracao de {a} + {b} = {ResultadoSubtracao}");

    int ResultadoMulti = a * b;
    Console.WriteLine($"A subtracao de {a} + {b} = {ResultadoMulti}");

    int ResultadoDivisao = a / b;
    Console.WriteLine($"A subtracao de {a} + {b} = {ResultadoDivisao}");
}

OperacaoBasica();