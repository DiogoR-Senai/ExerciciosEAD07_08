Console.Write("Digite um número inteiro: ");
int numero;
while (!int.TryParse(Console.ReadLine(), out numero))
    Console.Write("Entrada inválida. Digite um número inteiro: ");

Console.WriteLine($"\nTabuada do {numero}:");
for (int i = 1; i <= 10; i++)
    Console.WriteLine($"{numero} x {i} = {numero * i}");
