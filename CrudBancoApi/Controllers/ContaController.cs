using CrudBancoApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudBancoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContaController : ControllerBase
    {
        private readonly ContaService _contaService;

        public ContaController(ContaService contaService)
        {
            _contaService = contaService;
        }

        [HttpPost("CriarContaCorrente")]
        public IActionResult AbrirContaCorrente([FromHeader] string cpf, [FromBody] ContaCorrente conta)
        {

            _contaService.AbrirContaCorrente(cpf, conta);
            return Ok("Cadastro realizado");

        }
        [HttpPost("CriarContaPoupanca")]
        public IActionResult AbrirContaPoupanca([FromHeader] string cpf, [FromBody] ContaPoupanca conta)
        {
            _contaService.AbrirContaPoupanca(cpf, conta);
            return Ok("Cadastro realizado");
        }

        [HttpPatch("Depositar")]
        public IActionResult Depositar([FromHeader] int numero ,[FromBody] decimal valor)
        {
             _contaService.Depositar(numero, valor);

              return Ok("Deposito realizado");
        }

        [HttpPatch("Sacar")]
        public IActionResult Sacar([FromHeader] int numero, [FromBody] decimal valor)
        {
            _contaService.Sacar(numero, valor);

            return Ok("Saque realizado");
        }

        [HttpGet("ConsultarSaldo")]
        public IActionResult ConsultarSaldo([FromQuery] int numero)
        {
            Conta conta = _contaService.ConsultarSaldo(numero);

            return Ok(conta.Saldo);
        }
            
        [HttpGet("ListarContas")]
        public IActionResult ListarContas([FromHeader] string cpf)
        {
            List<Conta> contas = _contaService.ListarContas(cpf);

            return Ok(contas);
        }
    }
}
