using CrudBancoApi.Models.Exceptions;
namespace CrudBancoApi.Services
{
    public class InvestimentoService
    {
        private readonly Banco _banco;

        public InvestimentoService(Banco banco)
        {
            _banco = banco;
        }

        public void CriarCdb(string cpf, Cdb cdb)
        {
            if (cdb == null || string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF ou investimento inválido");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            Investimento investimentoExistente = cliente.BuscarInvestimento(cdb.Codigo);

            if (investimentoExistente != null)
                throw new ArgumentException("Investimento já existe");

            cliente.AdicionarInvestimento(cdb);
        }

        public void CriarTesouroDireto(string cpf, TesouroDireto tesouroDireto)
        {
            if (tesouroDireto == null || string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF ou investimento inválido");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            Investimento investimentoExistente = cliente.BuscarInvestimento(tesouroDireto.Codigo);

            if (investimentoExistente != null)
                throw new ArgumentException("Investimento já existe");

            cliente.AdicionarInvestimento(tesouroDireto);
        }

        public void AplicarRendimento(string cpf, int numeroConta, int codigoInvestimento)
        {
            if (string.IsNullOrWhiteSpace(cpf) || numeroConta <= 0 || codigoInvestimento <= 0)
                throw new ArgumentException("Dados inválidos");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            Conta conta = cliente.BuscarConta(numeroConta);

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            Investimento investimento = cliente.BuscarInvestimento(codigoInvestimento);

            if (investimento == null)
                throw new RecursoNaoEncontradoException("Investimento não encontrado");

            investimento.AplicarRendimento();
        }

        public void ResgatarInvestimento(string cpf, int codigoInvestimento, int numeroConta, decimal valor)
        {
            if (string.IsNullOrWhiteSpace(cpf) || codigoInvestimento <= 0 || numeroConta <= 0 || valor <= 0)
                throw new ArgumentException("Dados inválidos");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            Investimento investimento = cliente.BuscarInvestimento(codigoInvestimento);

            if (investimento == null)
                throw new RecursoNaoEncontradoException("Investimento não encontrado");

            Conta conta = cliente.BuscarConta(numeroConta);

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            if (investimento is not IResgatavel resgatavel)
                throw new ArgumentException("Esse investimento não pode ser resgatado");

            bool resgatado = resgatavel.Resgatar(valor);

            if (!resgatado)
                throw new ArgumentException("Valor a ser resgatado é maior que o valor aplicado no investimento");

            conta.Depositar(valor);
        }

        public List<Investimento> ListarInvestimentos(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF não informado");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            return cliente.Investimentos;
        }

        public void RemoverInvestimento(string cpf, int codigoInvestimento)
        {
            if (string.IsNullOrWhiteSpace(cpf) || codigoInvestimento <= 0)
                throw new ArgumentException("Dados inválidos");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            bool removido = cliente.RemoverInvestimento(codigoInvestimento);

            if (!removido)
                throw new ArgumentException("Você precisa resgatar o seu investimento antes de remover!");
        }
    }
}