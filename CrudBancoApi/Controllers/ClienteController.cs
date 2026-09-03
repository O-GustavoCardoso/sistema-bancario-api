using CrudBancoApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudBancoApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClienteController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }
        [HttpPost]
        public IActionResult CriarCliente([FromBody] Cliente cliente)
        {
            _clienteService.CriarCliente(cliente);

            return Ok("Cliente cadastrado!");
        }

        [HttpGet("BuscarCliente")]
        public IActionResult BuscarCliente([FromQuery] string cpf)
        {
            Cliente cliente = _clienteService.BuscarCliente(cpf);

            return Ok(cliente);
        }


        [HttpGet("ListarTodosClientes")]
        public IActionResult ListarTodosClientes()
        {
            List<Cliente> clientes = _clienteService.ListarTodosClientes();

            return Ok(clientes);
        }


        [HttpPatch]
        public IActionResult AlterarNome([FromBody] Cliente cliente)
        {
            _clienteService.AlterarNome(cliente);

            return Ok("Nome alterado");
        }
    }
}