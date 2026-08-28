int[] numeros = new int[5];
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write($"Digite o {i + 1}º número inteiro: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i]))
        Console.Write("Entrada inválida. Digite um número inteiro: ");
}

Array.Sort(numeros);
Console.WriteLine("\nNúmeros em ordem crescente:");
foreach (int numero in numeros) Console.WriteLine(numero);
