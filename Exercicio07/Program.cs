int numeroSecreto = args.Length == 2 && args[0] == "--numero-secreto" &&
                   int.TryParse(args[1], out int informado) && informado is >= 1 and <= 100
    ? informado
    : Random.Shared.Next(1, 101);
int tentativas = 0;

Console.WriteLine("Adivinhe o número entre 1 e 100!");
while (true)
{
    Console.Write("Digite sua tentativa: ");
    if (!int.TryParse(Console.ReadLine(), out int tentativa) || tentativa is < 1 or > 100)
    {
        Console.WriteLine("Digite um número inteiro entre 1 e 100.");
        continue;
    }

    tentativas++;
    if (tentativa < numeroSecreto) Console.WriteLine("Maior");
    else if (tentativa > numeroSecreto) Console.WriteLine("Menor");
    else
    {
        Console.WriteLine($"Você acertou em {tentativas} tentativa(s)!");
        break;
    }
}
