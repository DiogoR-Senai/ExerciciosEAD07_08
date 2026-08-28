Console.Write("Digite o primeiro número inteiro: ");
int primeiro = LerInteiro();
Console.Write("Digite o segundo número inteiro: ");
int segundo = LerInteiro();

if (primeiro > segundo)
    Console.WriteLine($"O maior número é {primeiro}.");
else if (segundo > primeiro)
    Console.WriteLine($"O maior número é {segundo}.");
else
    Console.WriteLine("Os números são iguais.");

static int LerInteiro()
{
    int valor;
    while (!int.TryParse(Console.ReadLine(), out valor))
        Console.Write("Entrada inválida. Digite um número inteiro: ");
    return valor;
}
