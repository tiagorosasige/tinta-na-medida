using System.ComponentModel.DataAnnotations;
using App.Models;

var falhas = 0;
var total = 0;

void Igual<T>(string nome, T esperado, T obtido)
{
    total++;
    var ok = EqualityComparer<T>.Default.Equals(esperado, obtido);
    if (!ok) falhas++;
    Console.WriteLine($"{(ok ? "ok   " : "FALHA")} {nome}" + (ok ? "" : $" (esperado {esperado}, veio {obtido})"));
}

CalculoTinta Ambiente(double largura, double comprimento, double altura, int portas, int janelas, int demaos) => new()
{
    Largura = largura,
    Comprimento = comprimento,
    Altura = altura,
    Portas = portas,
    Janelas = janelas,
    Demaos = demaos,
};

void Latas(string nome, CalculoTinta c, int de18, int de36, int de09, decimal sobra)
{
    Igual($"{nome}: latas de 18 L", de18, c.Latas18);
    Igual($"{nome}: latas de 3,6 L", de36, c.Latas36);
    Igual($"{nome}: latas de 900 ml", de09, c.Latas09);
    Igual($"{nome}: sobra", sobra, c.Sobra);
}

bool Valido(CalculoTinta c) =>
    Validator.TryValidateObject(c, new ValidationContext(c), new List<ValidationResult>(), validateAllProperties: true);

// Área com porta e janela: 2 x (3 + 4) x 2,7 - 1,6 - 1,5
var quarto = Ambiente(3, 4, 2.7, portas: 1, janelas: 1, demaos: 2);
Igual("área sem vãos", 37.8m, Ambiente(3, 4, 2.7, 0, 0, 2).Area);
Igual("área com porta e janela", 34.7m, quarto.Area);

// Duas demãos
Igual("uma demão", 3.47m, Ambiente(3, 4, 2.7, 1, 1, 1).Litros);
Igual("duas demãos", 6.94m, quarto.Litros);

// Escolha das latas
Latas("quarto", quarto, 0, 2, 0, 0.26m);
Latas("conta exata", Ambiente(3, 3, 3, 0, 0, 1), 0, 1, 0, 0m);
Latas("três tamanhos", Ambiente(10, 8, 3, 2, 3, 3), 1, 3, 2, 0.51m);

// Medida inválida
Igual("medidas normais são aceitas", true, Valido(quarto));
Igual("altura zero", false, Valido(Ambiente(3, 4, 0, 1, 1, 2)));
Igual("largura negativa", false, Valido(Ambiente(-3, 4, 2.7, 1, 1, 2)));
Igual("portas negativas", false, Valido(Ambiente(3, 4, 2.7, -1, 1, 2)));
Igual("zero demãos", false, Valido(Ambiente(3, 4, 2.7, 1, 1, 0)));

var soVaos = Ambiente(1, 1, 1, portas: 5, janelas: 5, demaos: 2);
Igual("vãos maiores que as paredes: área zero", 0m, soVaos.Area);
Igual("vãos maiores que as paredes: nenhuma lata", 0, soVaos.TotalLatas);

Console.WriteLine($"\n{total - falhas} de {total} verificações passaram.");
return falhas == 0 ? 0 : 1;
