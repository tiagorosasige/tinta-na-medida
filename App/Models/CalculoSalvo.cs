using System.Security.Cryptography;
using System.Text;
using VendaERP.Core;

namespace App.Models
{
    public record ClienteErp(string Id, string Nome);

    // Documento da coleção própria do app no banco do ERP
    public class CalculoSalvo : Entity
    {
        public DateTime Data { get; set; } // gravada em UTC, mostrada no horário de Brasília
        public string ClienteId { get; set; } = "";
        public string Cliente { get; set; } = "";
        public string Ambiente { get; set; } = "";
        public double Largura { get; set; }
        public double Comprimento { get; set; }
        public double Altura { get; set; }
        public int Portas { get; set; }
        public int Janelas { get; set; }
        public int Demaos { get; set; }
        public string Cor { get; set; } = "";
        public string CorNome { get; set; } = "";
        public string CorHex { get; set; } = "";
        public int Latas18 { get; set; }
        public int Latas36 { get; set; }
        public int Latas09 { get; set; }

        private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static DateTime EmBrasilia(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.ToUniversalTime(), DateTimeKind.Utc), Brasilia);

        public static CalculoSalvo De(CalculoTinta c, ClienteErp cliente, DateTime agoraUtc)
        {
            var cor = c.CorEscolhida;
            var salvo = new CalculoSalvo
            {
                Data = agoraUtc,
                ClienteId = cliente.Id,
                Cliente = cliente.Nome,
                Ambiente = c.Ambiente!.Trim(),
                Largura = c.Largura,
                Comprimento = c.Comprimento,
                Altura = c.Altura,
                Portas = c.Portas,
                Janelas = c.Janelas,
                Demaos = c.Demaos,
                Cor = cor.Codigo,
                CorNome = cor.Nome,
                CorHex = cor.Hex,
                Latas18 = c.Latas18,
                Latas36 = c.Latas36,
                Latas09 = c.Latas09,
            };

            // O Id sai do conteúdo e do dia: o mesmo cálculo guardado de novo cai no mesmo
            // documento, e o índice único do _id garante que ele conte uma vez só.
            var chave = FormattableString.Invariant(
                $"{EmBrasilia(agoraUtc):yyyy-MM-dd}|{salvo.ClienteId}|{salvo.Ambiente.ToUpperInvariant()}|{salvo.Largura}|{salvo.Comprimento}|{salvo.Altura}|{salvo.Portas}|{salvo.Janelas}|{salvo.Demaos}|{salvo.Cor}");
            salvo.Id = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(chave)), 0, 12).ToLowerInvariant();

            return salvo;
        }
    }
}
