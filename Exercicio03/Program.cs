using System.Globalization;

Console.Write("Digite o primeiro número: ");
decimal primeiro = LerDecimal();
Console.Write("Digite o segundo número: ");
decimal segundo = LerDecimal();
Console.Write("Digite a operação (+, -, * ou /): ");
string? operacao = Console.ReadLine();

decimal resultado;
switch (operacao)
{
    case "+": resultado = primeiro + segundo; break;
    case "-": resultado = primeiro - segundo; break;
    case "*": resultado = primeiro * segundo; break;
    case "/" when segundo != 0: resultado = primeiro / segundo; break;
    case "/": Console.WriteLine("Não é possível dividir por zero."); return;
    default: Console.WriteLine("Operação inválida."); return;
}
Console.WriteLine($"Resultado: {resultado:0.##}");

static decimal LerDecimal()
{
    while (true)
    {
        string texto = Console.ReadLine() ?? "";
        if (decimal.TryParse(texto.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
            return valor;
        Console.Write("Entrada inválida. Digite um número: ");
    }
}
