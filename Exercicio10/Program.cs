using System.Globalization;

decimal saldo = 1000m;
var operacoes = new List<Operacao>();
int saquesInvalidosConsecutivos = 0;
bool executando = true;

while (executando)
{
    MostrarMenu();
    string? opcao = Console.ReadLine();
    Console.WriteLine();
    switch (opcao)
    {
        case "1": ConsultarSaldo(); break;
        case "2": Depositar(); break;
        case "3": Sacar(); break;
        case "4": MostrarExtrato(); break;
        case "5": executando = false; Console.WriteLine("Obrigado por utilizar o caixa eletrônico!"); break;
        case "6": DesfazerUltimaOperacao(); break;
        default: Console.WriteLine("Opção inválida."); break;
    }
    Console.WriteLine();
}

void MostrarMenu()
{
    Console.WriteLine("=== CAIXA ELETRÔNICO ===");
    Console.WriteLine("1 - Consultar saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Extrato");
    Console.WriteLine("5 - Sair");
    Console.WriteLine("6 - Desfazer última operação");
    Console.Write("Escolha uma opção: ");
}

void ConsultarSaldo() => Console.WriteLine($"Saldo disponível: {saldo:C}");

void Depositar()
{
    Console.Write("Valor do depósito: R$ ");
    if (!TentarLerValor(out decimal valor) || valor <= 0)
    {
        Console.WriteLine("Depósito inválido. O valor deve ser positivo.");
        return;
    }
    saldo += valor;
    operacoes.Add(new Operacao("Depósito", valor, DateTime.Now));
    Console.WriteLine($"Depósito de {valor:C} realizado com sucesso.");
}

void Sacar()
{
    if (saquesInvalidosConsecutivos >= 3)
    {
        Console.WriteLine("Saque bloqueado após três tentativas inválidas consecutivas.");
        return;
    }
    Console.Write("Valor do saque: R$ ");
    if (!TentarLerValor(out decimal valor) || valor <= 0 || valor > saldo)
    {
        saquesInvalidosConsecutivos++;
        Console.WriteLine($"Saque inválido. Verifique o valor e o saldo. Tentativa {saquesInvalidosConsecutivos}/3.");
        return;
    }
    saldo -= valor;
    operacoes.Add(new Operacao("Saque", valor, DateTime.Now));
    saquesInvalidosConsecutivos = 0;
    Console.WriteLine($"Saque de {valor:C} realizado com sucesso.");
}

void MostrarExtrato()
{
    Console.WriteLine("=== EXTRATO ===");
    if (operacoes.Count == 0) Console.WriteLine("Nenhuma movimentação realizada.");
    foreach (Operacao op in operacoes)
    {
        string sinal = op.Tipo == "Depósito" ? "+" : "-";
        Console.WriteLine($"{op.Data:dd/MM/yyyy HH:mm:ss} | {op.Tipo,-8} | {sinal} {op.Valor:C}");
    }
    decimal totalHoje = operacoes.Where(o => o.Data.Date == DateTime.Today).Sum(o => o.Valor);
    Console.WriteLine($"Total movimentado no dia: {totalHoje:C}");
    Console.WriteLine($"Saldo final: {saldo:C}");
}

void DesfazerUltimaOperacao()
{
    if (operacoes.Count == 0)
    {
        Console.WriteLine("Não há operação para desfazer.");
        return;
    }
    Operacao ultima = operacoes[^1];
    if (ultima.Tipo == "Depósito") saldo -= ultima.Valor;
    else saldo += ultima.Valor;
    operacoes.RemoveAt(operacoes.Count - 1);
    Console.WriteLine($"Última operação desfeita: {ultima.Tipo} de {ultima.Valor:C}.");
}

static bool TentarLerValor(out decimal valor)
{
    string texto = Console.ReadLine() ?? "";
    return decimal.TryParse(texto.Replace(',', '.'), NumberStyles.Number,
                            CultureInfo.InvariantCulture, out valor);
}

record Operacao(string Tipo, decimal Valor, DateTime Data);
