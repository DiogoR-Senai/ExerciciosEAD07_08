Console.Write("Digite um número inteiro: ");
int numero;
while (!int.TryParse(Console.ReadLine(), out numero))
    Console.Write("Entrada inválida. Digite um número inteiro: ");

Console.WriteLine(numero % 2 == 0 ? "O número é par." : "O número é ímpar.");
