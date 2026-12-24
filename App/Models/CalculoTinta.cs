using System.ComponentModel.DataAnnotations;

namespace App.Models
{
    public record Cor(string Codigo, string Nome, string Hex);

    public class CalculoTinta : IValidatableObject
    {
        // Id do MongoDB: 24 letras ou números em hexadecimal
        private const string FormatoDoId = "^[0-9a-fA-F]{24}$";

        // Quanto cada vão desconta da área (m²)
        public const decimal AreaPorta = 1.6m;
        public const decimal AreaJanela = 1.5m;
        // m² por litro, por demão
        public const decimal Rendimento = 10m;

        // Na ordem em que aparecem no leque
        public static readonly IReadOnlyList<Cor> Cores = new[]
        {
            new Cor("branco", "Branco neve", "#f4f3ee"),
            new Cor("areia", "Areia", "#d9c7a3"),
            new Cor("amarelo", "Amarelo sol", "#f2c14e"),
            new Cor("laranja", "Laranja", "#e07a2f"),
            new Cor("terracota", "Terracota", "#c4643f"),
            new Cor("vermelho", "Vermelho telha", "#a63a32"),
            new Cor("rosa", "Rosa antigo", "#c98b8b"),
            new Cor("lilas", "Lilás", "#9c8bb4"),
            new Cor("marinho", "Azul marinho", "#2c4a6e"),
            new Cor("azul", "Azul sereno", "#7ba7c9"),
            new Cor("verde", "Verde sálvia", "#8fa98a"),
            new Cor("cinza", "Cinza urbano", "#9a9da1"),
        };

        // double (e não decimal) para o [Range] não depender da cultura do servidor
        [Range(0.5, 100)] public double Largura { get; set; } = 3;
        [Range(0.5, 100)] public double Comprimento { get; set; } = 4;
        [Range(0.5, 20)] public double Altura { get; set; } = 2.7;
        [Range(0, 20)] public int Portas { get; set; } = 1;
        [Range(0, 20)] public int Janelas { get; set; } = 1;
        [Range(1, 6)] public int Demaos { get; set; } = 2;
        [Required, StringLength(20)] public string Cor { get; set; } = "azul";

        // Só para guardar e reabrir; não entram na conta
        [RegularExpression(FormatoDoId)] public string? ClienteId { get; set; }
        [StringLength(80)] public string? Ambiente { get; set; }
        [StringLength(60)] public string? Busca { get; set; }
        [RegularExpression(FormatoDoId)] public string? Abrir { get; set; }

        // A cor precisa ser uma das do leque
        public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
        {
            if (Cores.All(c => c.Codigo != Cor))
                yield return new ValidationResult("Escolha uma cor do leque.", new[] { nameof(Cor) });
        }

        public static CalculoTinta De(CalculoSalvo s) => new()
        {
            Largura = s.Largura,
            Comprimento = s.Comprimento,
            Altura = s.Altura,
            Portas = s.Portas,
            Janelas = s.Janelas,
            Demaos = s.Demaos,
            Cor = s.Cor,
            ClienteId = s.ClienteId,
            Ambiente = s.Ambiente,
        };

        public Cor CorEscolhida => Cores.FirstOrDefault(c => c.Codigo == Cor) ?? Cores[0];

        public decimal Area => Math.Max(0,
            2 * ((decimal)Largura + (decimal)Comprimento) * (decimal)Altura
            - Portas * AreaPorta - Janelas * AreaJanela);

        public decimal Litros => Area * Demaos / Rendimento;

        // As latas maiores são múltiplas da menor (900 ml; 3,6 L = 4; 18 L = 20),
        // então encher da maior para a menor dá a menor sobra com menos latas.
        private int Quartos => (int)Math.Ceiling(Litros / 0.9m);

        public int Latas18 => Quartos / 20;
        public int Latas36 => Quartos % 20 / 4;
        public int Latas09 => Quartos % 4;
        public int TotalLatas => Latas18 + Latas36 + Latas09;
        public decimal Sobra => Quartos * 0.9m - Litros;
    }
}
