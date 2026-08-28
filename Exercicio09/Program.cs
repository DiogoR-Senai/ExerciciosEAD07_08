using System.Globalization;

var produtos = new List<Produto>();
for (int i = 1; i <= 5; i++)
{
    Console.Write($"Nome do produto {i}: ");
    string nome;
    do { nome = (Console.ReadLine() ?? "").Trim(); } while (nome.Length == 0);
    Console.Write($"Preço de {nome}: R$ ");
    produtos.Add(new Produto(nome, LerPreco()));
}

Produto maisCaro = produtos.MaxBy(p => p.Preco)!;
Produto maisBarato = produtos.MinBy(p => p.Preco)!;
Console.WriteLine($"\nProduto mais caro: {maisCaro.Nome} - R$ {maisCaro.Preco:N2}");
Console.WriteLine($"Produto mais barato: {maisBarato.Nome} - R$ {maisBarato.Preco:N2}");
Console.WriteLine($"Média dos preços: R$ {produtos.Average(p => p.Preco):N2}");

static decimal LerPreco()
{
    while (true)
    {
        string texto = Console.ReadLine() ?? "";
        bool ok = decimal.TryParse(texto.Replace(',', '.'), NumberStyles.Number,
                                   CultureInfo.InvariantCulture, out decimal preco);
        if (ok && preco >= 0) return preco;
        Console.Write("Preço inválido. Digite um valor não negativo: R$ ");
    }
}

record Produto(string Nome, decimal Preco);
