using App.Dados;
using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace App.Controllers
{
    public class DashboardController : Controller
    {
        private const int LimiteClientes = 50;

        private readonly IRepositorioTinta _repositorio;
        private readonly IAntiforgery _antiforgery;
        private readonly ILogger<DashboardController> _log;
        private readonly bool _exemplo;

        public DashboardController(IRepositorioTinta repositorio, IAntiforgery antiforgery, ILogger<DashboardController> log)
        {
            _repositorio = repositorio;
            _antiforgery = antiforgery;
            _log = log;
            _exemplo = repositorio is RepositorioTintaExemplo;
        }

        public IActionResult Index(CalculoTinta calculo, bool guardado = false)
        {
            string? aviso = guardado ? "Guardado." : null;

            if (!string.IsNullOrEmpty(calculo.Abrir))
            {
                CalculoSalvo? salvo = null;
                NoBanco(() => salvo = _repositorio.Obter(calculo.Abrir));

                if (salvo == null)
                {
                    aviso = "Não consegui abrir esse cálculo.";
                }
                else
                {
                    calculo = CalculoTinta.De(salvo);
                    ModelState.Clear();
                }
            }

            return Tela(calculo, aviso);
        }

        // A conferência do token é manual porque o modo de exemplo roda sem cookie
        [HttpPost("/guardar")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Guardar(CalculoTinta calculo)
        {
            if (!_exemplo && !await _antiforgery.IsRequestValidAsync(HttpContext))
                return Tela(calculo, "Não foi possível guardar. Recarregue a página e tente de novo.");

            if (!ModelState.IsValid || calculo.TotalLatas == 0)
                return Tela(calculo, "Confira as medidas antes de guardar.");

            if (string.IsNullOrWhiteSpace(calculo.ClienteId) || string.IsNullOrWhiteSpace(calculo.Ambiente))
                return Tela(calculo, "Escolha o cliente e dê um nome ao ambiente.");

            CalculoSalvo? salvo = null;
            var ok = NoBanco(() =>
            {
                // o nome vem do cadastro, não do que o navegador mandou
                var cliente = _repositorio.ObterCliente(calculo.ClienteId);
                if (cliente == null) return;

                salvo = CalculoSalvo.De(calculo, cliente, DateTime.UtcNow);
                _repositorio.Guardar(salvo);
            });

            if (!ok) return Tela(calculo, "Banco do ERP indisponível. O cálculo não foi guardado.");
            if (salvo == null) return Tela(calculo, "Cliente não encontrado no cadastro.");

            return RedirectToAction(nameof(Index), new { Abrir = salvo.Id, guardado = true });
        }

        private IActionResult Tela(CalculoTinta calculo, string? aviso)
        {
            var clientes = new List<ClienteErp>();
            var ultimos = new List<CalculoSalvo>();

            var ok = NoBanco(() =>
            {
                clientes = _repositorio.BuscarClientes(calculo.Busca, LimiteClientes);

                // o cliente já escolhido continua na lista, mesmo fora da busca
                if (clientes.All(c => c.Id != calculo.ClienteId) && _repositorio.ObterCliente(calculo.ClienteId) is { } escolhido)
                    clientes.Insert(0, escolhido);
            }) && NoBanco(() => ultimos = _repositorio.Ultimos(10));

            ViewData["Clientes"] = clientes;
            ViewData["MaisClientes"] = clientes.Count >= LimiteClientes;
            ViewData["Ultimos"] = ultimos;
            ViewData["Exemplo"] = _exemplo;
            ViewData["Aviso"] = aviso ?? (ok ? null : "Banco do ERP indisponível: a conta funciona, mas não dá para guardar.");

            return View("Index", calculo);
        }

        private bool NoBanco(Action acao)
        {
            try
            {
                acao();
                return true;
            }
            catch (Exception e)
            {
                _log.LogError(e, "Falha ao acessar o banco do ERP");
                return false;
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
