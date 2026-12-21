using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using App.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Dados
{
    public interface IRepositorioTinta
    {
        List<ClienteErp> BuscarClientes(string? busca, int limite);
        ClienteErp? ObterCliente(string? id);
        void Guardar(CalculoSalvo calculo);
        List<CalculoSalvo> Ultimos(int limite);
        CalculoSalvo? Obter(string? id);
    }

    // Banco do ERP. O cadastro de pessoas é só lido; a gravação vai na coleção do app.
    public class RepositorioTintaErp : IRepositorioTinta
    {
        private const string Colecao = "TintaNaMedidaCalculo";
        private readonly IServiceProvider _servicos;

        public RepositorioTintaErp(IServiceProvider servicos) => _servicos = servicos;

        // Só conecta quando precisa: com o banco fora, a conta continua funcionando
        private DBAccess Db => _servicos.GetRequiredService<DBAccess>();
        private IMongoCollection<CalculoSalvo> Calculos => Db.GetCollection<CalculoSalvo>(Colecao);

        private static CancellationToken Prazo() => new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

        public List<ClienteErp> BuscarClientes(string? busca, int limite)
        {
            var f = Builders<DtoPessoa>.Filter;
            var filtro = f.Eq(p => p.Cliente, true);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var texto = new BsonRegularExpression(Regex.Escape(busca.Trim()), "i");
                filtro &= f.Regex(p => p.NomeFantasia, texto) | f.Regex(p => p.RazaoSocial, texto);
            }

            return Clientes(filtro, limite);
        }

        public ClienteErp? ObterCliente(string? id)
        {
            if (!ObjectId.TryParse(id, out _)) return null;

            var f = Builders<DtoPessoa>.Filter;
            return Clientes(f.Eq(p => p.Id, id) & f.Eq(p => p.Cliente, true), 1).FirstOrDefault();
        }

        private List<ClienteErp> Clientes(FilterDefinition<DtoPessoa> filtro, int limite) =>
            Db._repositoryPessoa.Collection.Find(filtro)
                .SortBy(p => p.NomeFantasia)
                .Limit(limite)
                .Project(p => new { p.Id, p.NomeFantasia, p.RazaoSocial })
                .ToList(Prazo())
                .Select(p => new ClienteErp(p.Id, string.IsNullOrWhiteSpace(p.NomeFantasia) ? p.RazaoSocial : p.NomeFantasia))
                .ToList();

        public void Guardar(CalculoSalvo calculo)
        {
            try
            {
                Calculos.InsertOne(calculo, cancellationToken: Prazo());
            }
            catch (MongoWriteException e) when (e.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                // já estava guardado
            }
        }

        public List<CalculoSalvo> Ultimos(int limite) =>
            Calculos.Find(Builders<CalculoSalvo>.Filter.Empty)
                .SortByDescending(c => c.Data)
                .Limit(limite)
                .ToList(Prazo());

        public CalculoSalvo? Obter(string? id) =>
            ObjectId.TryParse(id, out _) ? Calculos.Find(c => c.Id == id).FirstOrDefault(Prazo()) : null;
    }

    // DADOS_DE_EXEMPLO=1: tudo na memória, some ao reiniciar
    public class RepositorioTintaExemplo : IRepositorioTinta
    {
        private static readonly ClienteErp[] Clientes =
        {
            new("000000000000000000000001", "Cliente Exemplo Ana"),
            new("000000000000000000000002", "Cliente Exemplo Bruno"),
            new("000000000000000000000003", "Construtora Exemplo"),
        };

        private readonly ConcurrentDictionary<string, CalculoSalvo> _calculos = new();

        public List<ClienteErp> BuscarClientes(string? busca, int limite) =>
            Clientes.Where(c => c.Nome.Contains(busca?.Trim() ?? "", StringComparison.OrdinalIgnoreCase))
                .Take(limite).ToList();

        public ClienteErp? ObterCliente(string? id) => Clientes.FirstOrDefault(c => c.Id == id);

        public void Guardar(CalculoSalvo calculo) => _calculos.TryAdd(calculo.Id, calculo);

        public List<CalculoSalvo> Ultimos(int limite) =>
            _calculos.Values.OrderByDescending(c => c.Data).Take(limite).ToList();

        public CalculoSalvo? Obter(string? id) =>
            id != null && _calculos.TryGetValue(id, out var c) ? c : null;
    }
}
