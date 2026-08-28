using System.Globalization;
using System.Text;

Console.Write("Digite uma frase: ");
string frase = Console.ReadLine() ?? "";
string normalizada = frase.Normalize(NormalizationForm.FormD);
int quantidade = normalizada.Count(c => "aeiouAEIOU".Contains(c) &&
    CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

Console.WriteLine($"Quantidade de vogais: {quantidade}");
