using Microsoft.AspNetCore.Mvc;
using CrudBancoApi.Services;
namespace CrudBancoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestimentoController : ControllerBase
    {
        private readonly InvestimentoService _investimentoService;

        public InvestimentoController(InvestimentoService investimentoService)
        {
            _investimentoService = investimentoService;
        }

        [HttpPost("criarCdb")]
        public IActionResult CriarCdb([FromHeader] string cpf, [FromBody] Cdb cdb)
        {
            _investimentoService.CriarCdb(cpf, cdb);

            return Ok("Investimento Cadastrado");
        }

        [HttpPost("criarTesouroDireto")]
        public IActionResult CriarTesouroDireto([FromHeader] string cpf, [FromBody] TesouroDireto tesouroDireto)
        {
            _investimentoService.CriarTesouroDireto(cpf, tesouroDireto);

            return Ok("Investimento Cadastrado");
        }

        [HttpPost("aplicarRendimento")]
        public IActionResult AplicarRendimento([FromHeader] string cpf, [FromHeader] int numeroConta, [FromHeader] int codigoInvestimento)
        {
            _investimentoService.AplicarRendimento(cpf, numeroConta, codigoInvestimento);

            return Ok("Investimento aplicado");
        }

        [HttpPost("resgatarInvestimento")]
        public IActionResult ResgatarInvestimento([FromHeader] string cpf, [FromHeader] int codigoInvestimento, [FromHeader] int numeroConta, [FromBody] decimal valor)
        {
            _investimentoService.ResgatarInvestimento(cpf, codigoInvestimento, numeroConta, valor);

            return Ok("Resgate realizado");
        }

        [HttpGet("listarInvestimento")]
        public IActionResult ListarInvestimento([FromHeader] string cpf)
        {
            List<Investimento> investimentos = _investimentoService.ListarInvestimentos(cpf);

            return Ok(investimentos);
        }

        [HttpDelete("removerInvestimento")]
        public IActionResult RemoverInvestimento([FromHeader] string cpf, [FromHeader] int codigoInvestimento)
        {
            _investimentoService.RemoverInvestimento(cpf, codigoInvestimento);

            return Ok();
        }
    }
}