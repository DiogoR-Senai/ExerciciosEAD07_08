using System.Globalization;

decimal[] notas = new decimal[10];
for (int i = 0; i < notas.Length; i++)
{
    Console.Write($"Digite a nota do aluno {i + 1}: ");
    notas[i] = LerNota();
}

Console.WriteLine($"\nMédia da turma: {notas.Average():0.00}");
Console.WriteLine($"Maior nota: {notas.Max():0.00}");
Console.WriteLine($"Menor nota: {notas.Min():0.00}");

static decimal LerNota()
{
    while (true)
    {
        string texto = Console.ReadLine() ?? "";
        bool ok = decimal.TryParse(texto.Replace(',', '.'), NumberStyles.Number,
                                   CultureInfo.InvariantCulture, out decimal nota);
        if (ok && nota >= 0 && nota <= 10) return nota;
        Console.Write("Nota inválida. Digite um valor entre 0 e 10: ");
    }
}
