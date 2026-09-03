using CrudBancoApi.Models.Exceptions;

namespace CrudBancoApi.Services
{
    public class ClienteService
    {
        private readonly Banco _banco;

        public ClienteService(Banco banco)
        {
            _banco = banco;
        }

        public void CriarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentException("Cliente não informado");

            Cliente clienteExistente = _banco.BuscarCliente(cliente.Cpf);

            if (clienteExistente != null)
                throw new ArgumentException("Cliente já possui cadastro");

            _banco.CadastrarCliente(cliente);
        }

        public Cliente BuscarCliente(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF não informado");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            return cliente;
        }

        public List<Cliente> ListarTodosClientes()
        {
            List<Cliente> clientes = _banco.ListarClientes();

            if (clientes.Count == 0)
                throw new RecursoNaoEncontradoException("Sem clientes cadastrados no sistema");

            return clientes;
        }

        public void AlterarNome(Cliente cliente)
        {
            if (cliente == null || string.IsNullOrWhiteSpace(cliente.Nome))
                throw new ArgumentException("Cliente ou nome inválido");

            Cliente clienteVerificado = _banco.BuscarCliente(cliente.Cpf);

            if (clienteVerificado == null)
                throw new RecursoNaoEncontradoException("Pessoa não encontrada");

            clienteVerificado.AlterarNome(cliente.Nome);
        }
    }
}
